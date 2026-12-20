using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using WpfApplication = System.Windows.Application;
using System.Windows.Threading;
using Ptc.Core.Mcp;

namespace Ptc.Core;

/// <summary>
/// Periodic autosave of every open worksheet plus crash recovery.
///
/// Starts from a module initializer (like <see cref="DiscordPresence"/>) when
/// [autosave] enabled = true (the default).  Every interval_seconds each open
/// worksheet is written to &lt;dir&gt;\ws-N.mcdx through Mathcad's own detached-copy
/// save (<c>IEngineeringDocument.SaveFileAndUpdateCWDState</c> with
/// <c>Ptc.Controls.DetachedCopyOptions.Empty</c>), which leaves the user's
/// document, path and dirty state alone.  &lt;dir&gt;\manifest.json lists the
/// snapshots and &lt;dir&gt;\session.json marks a running session.
///
/// A normal exit deletes all of it.  When session.json is still there at the
/// next start the previous run crashed or was killed: the snapshots are moved
/// to a sibling &lt;dir&gt;-recovered-&lt;timestamp&gt; folder and opened again.
/// Everything goes through reflection; MathcadPrime / Ptc.Controls are not
/// compile-time references.
/// </summary>
internal static class AutosaveService
{
	private const string DefaultDir = "Z:\\tmp\\mathcad-autosave";

	private const int DefaultIntervalSeconds = 60;

	private const string SessionFile = "session.json";

	private const string ManifestFile = "manifest.json";

	private const string SnapshotPattern = "ws-*.mcdx";

	private const string TempSuffix = ".tmp";

	private const string SavingInfix = ".saving";

	private static readonly object Sync = new object();

	private static readonly Dictionary<Type, MethodInfo> SaveMethods = new Dictionary<Type, MethodInfo>();

	private static Thread _thread;

	private static int _started;

	private static string _dir;

	private static string _startedAt;

	private static bool _active;

	private static bool _cleanedUp;

	private static volatile bool _crashed;

	private static object _detachedOptions;

	private sealed class Entry
	{
		public string Name;

		public string OriginalPath;

		public string Snapshot;

		public string SavedAt;

		public string TempPath;
	}

	[ModuleInitializer]
	internal static void ModuleInit()
	{
		try
		{
			if (!CoreIni.GetBool("autosave", "enabled", fallback: true))
			{
				return;
			}
			if (Interlocked.Exchange(ref _started, 1) == 0)
			{
				_thread = new Thread(Run)
				{
					IsBackground = true,
					Name = "AutosaveService"
				};
				_thread.Start();
				CoreLogger.Write("autosave", "module init: worker started");
			}
		}
		catch (Exception ex)
		{
			CoreLogger.Write("autosave", "module init failed: " + ex.Message);
		}
	}

	// ------------------------------------------------------------------ worker

	private static void Run()
	{
		try
		{
			_dir = ResolveDir();
			_startedAt = Now();

			// 1. wait for the WPF application and the Mathcad shell
			while (WpfApplication.Current == null || !McpHost.IsShellReady())
			{
				Thread.Sleep(1000);
			}

			Directory.CreateDirectory(_dir);

			// Another live Mathcad already owns this directory: stay out of its way
			// (neither recover nor clean up its files).
			if (OwnedByOtherInstance(out int otherPid))
			{
				CoreLogger.Write("autosave", "autosave dir " + _dir + " is in use by running Mathcad pid " + otherPid + "; autosave disabled for this process");
				return;
			}

			// 2. normal-exit cleanup
			HookExit();

			// 3. crash detection / recovery, before the new session marker exists
			RecoverOrClean();

			// 4. fresh session marker, then the loop
			lock (Sync)
			{
				_active = true;
				WriteSession();
			}
			CoreLogger.Write("autosave", "active: dir=" + _dir + ", interval=" + IntervalSeconds() + "s");
		}
		catch (Exception ex)
		{
			CoreLogger.Write("autosave", "startup failed: " + ex.GetType().Name + ": " + ex.Message);
			return;
		}

		while (true)
		{
			Thread.Sleep(IntervalSeconds() * 1000);
			lock (Sync)
			{
				if (_cleanedUp)
				{
					return;
				}
			}
			try
			{
				Tick();
			}
			catch (Exception ex)
			{
				CoreLogger.Write("autosave", "tick failed: " + ex.GetType().Name + ": " + ex.Message);
			}
		}
	}

	private static int IntervalSeconds()
	{
		int seconds = CoreIni.GetInt("autosave", "interval_seconds", DefaultIntervalSeconds);
		return Math.Clamp(seconds, 5, 3600);
	}

	/// <summary>[autosave] dir; "/x/y" is mapped to "Z:\x\y" for Wine.</summary>
	private static string ResolveDir()
	{
		string value = CoreIni.Get("autosave", "dir");
		value = string.IsNullOrWhiteSpace(value) ? DefaultDir : value.Trim();
		if (value.StartsWith("/", StringComparison.Ordinal))
		{
			value = "Z:" + value.Replace('/', '\\');
		}
		value = value.TrimEnd('\\', '/');
		if (value.Length == 0)
		{
			return DefaultDir;
		}
		if (value.EndsWith(":", StringComparison.Ordinal))
		{
			value += "\\";
		}
		return value;
	}

	private static void HookExit()
	{
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			Cleanup();
		};
		// A fatal unhandled exception is a crash, not a normal exit: keep the
		// autosaves even if some exit path still raises ProcessExit afterwards.
		AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
		{
			if (e.IsTerminating)
			{
				_crashed = true;
				CoreLogger.Write("autosave", "fatal unhandled exception; keeping autosaves for recovery");
			}
		};
		try
		{
			WpfApplication application = WpfApplication.Current;
			// Application events verify the calling thread; subscribe on the UI thread.
			application?.Dispatcher.Invoke(new Action(delegate
			{
				application.Exit += delegate
				{
					Cleanup();
				};
			}));
		}
		catch (Exception ex)
		{
			CoreLogger.Write("autosave", "could not hook Application.Exit (ProcessExit still hooked): " + ex.Message);
		}
	}

	private static bool OwnedByOtherInstance(out int pid)
	{
		pid = 0;
		try
		{
			JsonNode session = ReadJson(Path.Combine(_dir, SessionFile));
			if (session == null || !(session["pid"] is JsonValue value) || !value.TryGetValue(out pid))
			{
				return false;
			}
			if (pid == Environment.ProcessId)
			{
				return false;
			}
			using Process other = Process.GetProcessById(pid);
			return !other.HasExited && other.ProcessName.IndexOf("Mathcad", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	// ------------------------------------------------------------------ recovery

	private static void RecoverOrClean()
	{
		string sessionPath = Path.Combine(_dir, SessionFile);
		if (!File.Exists(sessionPath))
		{
			if (HasAutosaveFiles())
			{
				CoreLogger.Write("autosave", "removing stale autosave files from " + _dir);
				DeleteAutosaveFiles();
			}
			return;
		}

		CoreLogger.Write("autosave", "previous session did not exit cleanly; recovering from " + _dir);

		var sources = new List<KeyValuePair<string, string>>();
		var listed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		JsonNode manifest = ReadJson(Path.Combine(_dir, ManifestFile));
		if (manifest?["worksheets"] is JsonArray worksheets)
		{
			foreach (JsonNode item in worksheets)
			{
				string snapshot = JsonString(item?["snapshot"]);
				if (string.IsNullOrEmpty(snapshot))
				{
					continue;
				}
				snapshot = Path.GetFileName(snapshot);
				string path = Path.Combine(_dir, snapshot);
				if (File.Exists(path) && listed.Add(snapshot))
				{
					string name = JsonString(item["name"]);
					string original = JsonString(item["originalPath"]);
					sources.Add(new KeyValuePair<string, string>(path, string.IsNullOrEmpty(name) ? NameFromPath(original) : name));
				}
			}
		}
		else
		{
			// Crash before the first manifest was written: keep whatever finished snapshots exist.
			foreach (string path in SafeGetFiles(_dir, SnapshotPattern))
			{
				if (path.IndexOf(SavingInfix, StringComparison.OrdinalIgnoreCase) < 0)
				{
					sources.Add(new KeyValuePair<string, string>(path, "worksheet"));
				}
			}
		}

		var recovered = new List<string>();
		string target = null;
		if (sources.Count > 0)
		{
			string parent = Path.GetDirectoryName(_dir);
			string leaf = Path.GetFileName(_dir);
			if (string.IsNullOrEmpty(leaf))
			{
				leaf = "mathcad-autosave";
			}
			target = Path.Combine(string.IsNullOrEmpty(parent) ? _dir : parent, leaf + "-recovered-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture));
			Directory.CreateDirectory(target);

			var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<string, string> source in sources)
			{
				try
				{
					string destination = UniqueTarget(target, SafeFileName(source.Value), used);
					File.Move(source.Key, destination);
					recovered.Add(destination);
				}
				catch (Exception ex)
				{
					CoreLogger.Write("autosave", "could not move " + source.Key + ": " + ex.Message);
				}
			}

			// Keep the manifest next to the recovered files so the original paths are known.
			try
			{
				string manifestPath = Path.Combine(_dir, ManifestFile);
				if (File.Exists(manifestPath))
				{
					File.Copy(manifestPath, Path.Combine(target, ManifestFile), overwrite: true);
				}
			}
			catch (Exception)
			{
			}
		}

		DeleteAutosaveFiles();

		if (recovered.Count == 0)
		{
			CoreLogger.Write("autosave", "no snapshots to recover");
			return;
		}

		int opened = 0;
		object app = null;
		try
		{
			app = McpHost.App();
		}
		catch (Exception ex)
		{
			CoreLogger.Write("autosave", "cannot reach Mathcad application to reopen worksheets: " + ex.Message);
		}
		if (app != null)
		{
			foreach (string winPath in recovered)
			{
				try
				{
					McpReflect.Invoke(app, "Open", winPath);
					opened++;
				}
				catch (Exception ex)
				{
					CoreLogger.Write("autosave", "could not open recovered " + winPath + ": " + ex.GetType().Name + ": " + ex.Message);
				}
			}
		}
		CoreLogger.Write("autosave", "restored " + opened + " of " + recovered.Count + " workspace(s); recovered files moved to " + target);
	}

	private static string UniqueTarget(string directory, string baseName, HashSet<string> used)
	{
		string candidate = baseName;
		int n = 2;
		while (used.Contains(candidate) || File.Exists(Path.Combine(directory, candidate + ".mcdx")))
		{
			candidate = baseName + "-" + n;
			n++;
		}
		used.Add(candidate);
		return Path.Combine(directory, candidate + ".mcdx");
	}

	private static string SafeFileName(string name)
	{
		string value = (name ?? "").Trim().TrimEnd('*').Trim();
		if (value.EndsWith(".mcdx", StringComparison.OrdinalIgnoreCase))
		{
			value = value.Substring(0, value.Length - 5);
		}
		var invalid = new HashSet<char>(Path.GetInvalidFileNameChars());
		foreach (char c in "<>:\"/\\|?*")
		{
			invalid.Add(c);
		}
		var builder = new StringBuilder(value.Length);
		foreach (char c in value)
		{
			builder.Append(invalid.Contains(c) || char.IsControl(c) ? '_' : c);
		}
		value = builder.ToString().Trim().Trim('.').Trim();
		if (value.Length > 100)
		{
			value = value.Substring(0, 100).Trim();
		}
		return value.Length == 0 ? "worksheet" : value;
	}

	private static string NameFromPath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return "worksheet";
		}
		try
		{
			string name = Path.GetFileNameWithoutExtension(path);
			return string.IsNullOrEmpty(name) ? "worksheet" : name;
		}
		catch (Exception)
		{
			return "worksheet";
		}
	}

	// ------------------------------------------------------------------ autosave tick

	private static void Tick()
	{
		WpfApplication application = WpfApplication.Current;
		if (application == null)
		{
			return;
		}

		List<Entry> entries = null;
		try
		{
			application.Dispatcher.Invoke(new Action(delegate
			{
				entries = SnapshotOpenDocuments();
			}), DispatcherPriority.Background);
		}
		catch (Exception ex)
		{
			CoreLogger.Write("autosave", "dispatcher invoke failed, retrying next interval: " + ex.GetType().Name + ": " + ex.Message);
			return;
		}
		if (entries == null)
		{
			return;
		}

		lock (Sync)
		{
			if (_cleanedUp)
			{
				// Exit cleanup ran while the snapshots were being written.
				DeleteAutosaveFiles();
				return;
			}

			var kept = new List<Entry>();
			foreach (Entry entry in entries)
			{
				try
				{
					File.Move(entry.TempPath, Path.Combine(_dir, entry.Snapshot), overwrite: true);
					kept.Add(entry);
				}
				catch (Exception ex)
				{
					CoreLogger.Write("autosave", "could not finalize snapshot " + entry.Snapshot + ": " + ex.Message);
				}
			}

			var worksheets = new JsonArray();
			var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (Entry entry in kept)
			{
				worksheets.Add(new JsonObject
				{
					["name"] = entry.Name,
					["originalPath"] = entry.OriginalPath ?? "",
					["snapshot"] = entry.Snapshot,
					["savedAt"] = entry.SavedAt
				});
				names.Add(entry.Snapshot);
			}
			WriteJsonAtomic(Path.Combine(_dir, ManifestFile), new JsonObject
			{
				["worksheets"] = worksheets
			});
			WriteSession();

			// Closed documents and leftovers.
			foreach (string path in SafeGetFiles(_dir, SnapshotPattern))
			{
				if (!names.Contains(Path.GetFileName(path)))
				{
					TryDelete(path);
				}
			}
			foreach (string path in SafeGetFiles(_dir, "*" + TempSuffix))
			{
				TryDelete(path);
			}
		}
	}

	/// <summary>Runs on the WPF UI thread.</summary>
	private static List<Entry> SnapshotOpenDocuments()
	{
		var entries = new List<Entry>();
		if (_cleanedUp)
		{
			return null;
		}

		List<object> documents = OpenDocuments();
		if (documents == null)
		{
			return entries;
		}

		int index = 0;
		foreach (object document in documents)
		{
			if (document == null)
			{
				continue;
			}
			try
			{
				string filePath = ReadString(document, "FilePath");
				bool isNew = ReadBool(document, "IsNew", fallback: false);
				bool isDirty = ReadBool(document, "IsDirty", fallback: true);
				if (isNew && !isDirty && string.IsNullOrEmpty(filePath))
				{
					continue; // pristine blank worksheet
				}

				string name = FirstNonEmpty(
					ReadString(document, "DisplayDocumentName"),
					ReadString(document, "CustomizedDocumentName"),
					ReadString(document, "DocumentName"),
					string.IsNullOrEmpty(filePath) ? null : NameFromPath(filePath),
					"worksheet");
				name = name.Trim().TrimEnd('*').Trim();
				if (name.Length == 0)
				{
					name = "worksheet";
				}

				string snapshot = "ws-" + index.ToString(CultureInfo.InvariantCulture) + ".mcdx";
				string tempPath = Path.Combine(_dir, "ws-" + index.ToString(CultureInfo.InvariantCulture) + SavingInfix + ".mcdx");
				index++;

				TryDelete(tempPath);
				Exception error = SaveDetachedCopy(document, tempPath);
				if (error != null)
				{
					CoreLogger.Write("autosave", "snapshot of '" + name + "' failed: " + error.GetType().Name + ": " + error.Message);
					TryDelete(tempPath);
					continue;
				}
				if (!File.Exists(tempPath))
				{
					CoreLogger.Write("autosave", "snapshot of '" + name + "' produced no file");
					continue;
				}

				entries.Add(new Entry
				{
					Name = name,
					OriginalPath = filePath,
					Snapshot = snapshot,
					SavedAt = Now(),
					TempPath = tempPath
				});
			}
			catch (Exception ex)
			{
				CoreLogger.Write("autosave", "snapshot failed: " + ex.GetType().Name + ": " + ex.Message);
			}
		}
		return entries;
	}

	private static List<object> OpenDocuments()
	{
		Assembly mathcad = FindAssembly("MathcadPrime");
		Type managerType = mathcad?.GetType("Spirit.MathcadPrimeComServerManager", throwOnError: false);
		if (managerType == null)
		{
			CoreLogger.Write("autosave", "Spirit.MathcadPrimeComServerManager not found");
			return null;
		}
		object manager = managerType.GetProperty("Instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);
		object window = ReadProperty(manager, "PrimeWindow");
		if (!(ReadProperty(window, "OpenDocumentsList") is IEnumerable list))
		{
			return null;
		}
		var documents = new List<object>();
		foreach (object document in list)
		{
			documents.Add(document);
		}
		return documents;
	}

	/// <summary>
	/// doc.SaveFileAndUpdateCWDState(fileName, DetachedCopyOptions.Empty, out wasRenamed).
	/// Returns the Exception Mathcad reports (null on success).
	/// </summary>
	private static Exception SaveDetachedCopy(object document, string fileName)
	{
		object options = DetachedOptions();
		if (options == null)
		{
			return new InvalidOperationException("Ptc.Controls.DetachedCopyOptions.Empty not available");
		}
		MethodInfo save = FindSaveMethod(document.GetType());
		if (save == null)
		{
			return new MissingMethodException(document.GetType().FullName, "SaveFileAndUpdateCWDState");
		}
		object[] args = new object[3] { fileName, options, false };
		try
		{
			object result = save.Invoke(document, args);
			return result as Exception;
		}
		catch (TargetInvocationException ex) when (ex.InnerException != null)
		{
			return ex.InnerException;
		}
		catch (Exception ex)
		{
			return ex;
		}
	}

	private static MethodInfo FindSaveMethod(Type type)
	{
		lock (SaveMethods)
		{
			if (SaveMethods.TryGetValue(type, out MethodInfo cached))
			{
				return cached;
			}
			MethodInfo found = null;
			foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
			{
				if (IsSaveMethod(method))
				{
					found = method;
					break;
				}
			}
			if (found == null)
			{
				foreach (Type iface in type.GetInterfaces())
				{
					foreach (MethodInfo method in iface.GetMethods())
					{
						if (IsSaveMethod(method))
						{
							found = method;
							break;
						}
					}
					if (found != null)
					{
						break;
					}
				}
			}
			SaveMethods[type] = found;
			return found;
		}
	}

	private static bool IsSaveMethod(MethodInfo method)
	{
		if (!string.Equals(method.Name, "SaveFileAndUpdateCWDState", StringComparison.Ordinal))
		{
			return false;
		}
		ParameterInfo[] parameters = method.GetParameters();
		return parameters.Length == 3
			&& parameters[0].ParameterType == typeof(string)
			&& parameters[2].ParameterType.IsByRef;
	}

	private static object DetachedOptions()
	{
		if (_detachedOptions != null)
		{
			return _detachedOptions;
		}
		try
		{
			Assembly controls = FindAssembly("Ptc.Controls");
			Type type = controls?.GetType("Ptc.Controls.DetachedCopyOptions", throwOnError: false);
			if (type == null)
			{
				return null;
			}
			const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
			FieldInfo field = type.GetField("Empty", flags);
			_detachedOptions = field != null ? field.GetValue(null) : type.GetProperty("Empty", flags)?.GetValue(null);
			return _detachedOptions;
		}
		catch (Exception ex)
		{
			CoreLogger.Write("autosave", "DetachedCopyOptions lookup failed: " + ex.Message);
			return null;
		}
	}

	private static Assembly FindAssembly(string name)
	{
		foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
		{
			if (string.Equals(assembly.GetName().Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return assembly;
			}
		}
		try
		{
			return Assembly.Load(name);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static object ReadProperty(object target, string name)
	{
		if (target == null)
		{
			return null;
		}
		try
		{
			if (McpReflect.TryGetProperty(target, name, out object value))
			{
				return value;
			}
			PropertyInfo property = target.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			return property?.GetValue(target);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static string ReadString(object target, string name)
	{
		return ReadProperty(target, name)?.ToString();
	}

	private static bool ReadBool(object target, string name, bool fallback)
	{
		return ReadProperty(target, name) is bool value ? value : fallback;
	}

	private static string FirstNonEmpty(params string[] values)
	{
		foreach (string value in values)
		{
			if (!string.IsNullOrWhiteSpace(value))
			{
				return value;
			}
		}
		return "worksheet";
	}

	// ------------------------------------------------------------------ cleanup

	/// <summary>Normal exit: remove the session marker, manifest and snapshots. Runs once.</summary>
	internal static void Cleanup()
	{
		try
		{
			lock (Sync)
			{
				if (_cleanedUp || !_active || _crashed)
				{
					return;
				}
				_cleanedUp = true;
				DeleteAutosaveFiles();
				try
				{
					if (Directory.Exists(_dir) && Directory.GetFileSystemEntries(_dir).Length == 0)
					{
						Directory.Delete(_dir, recursive: false);
					}
				}
				catch (Exception)
				{
				}
			}
			CoreLogger.Write("autosave", "normal exit: autosave files removed from " + _dir);
		}
		catch (Exception)
		{
		}
	}

	/// <summary>Deletes only this service's own files inside the autosave dir (never recovered folders).</summary>
	private static void DeleteAutosaveFiles()
	{
		TryDelete(Path.Combine(_dir, SessionFile));
		TryDelete(Path.Combine(_dir, ManifestFile));
		foreach (string path in SafeGetFiles(_dir, SnapshotPattern))
		{
			TryDelete(path);
		}
		foreach (string path in SafeGetFiles(_dir, "*" + TempSuffix))
		{
			TryDelete(path);
		}
	}

	private static bool HasAutosaveFiles()
	{
		return File.Exists(Path.Combine(_dir, ManifestFile))
			|| SafeGetFiles(_dir, SnapshotPattern).Length > 0
			|| SafeGetFiles(_dir, "*" + TempSuffix).Length > 0;
	}

	// ------------------------------------------------------------------ files / json

	private static void WriteSession()
	{
		WriteJsonAtomic(Path.Combine(_dir, SessionFile), new JsonObject
		{
			["pid"] = Environment.ProcessId,
			["startedAt"] = _startedAt,
			["updatedAt"] = Now()
		});
	}

	private static void WriteJsonAtomic(string path, JsonNode node)
	{
		Directory.CreateDirectory(_dir);
		string temp = path + TempSuffix;
		File.WriteAllText(temp, node.ToJsonString(new JsonSerializerOptions { WriteIndented = true }), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		File.Move(temp, path, overwrite: true);
	}

	private static JsonNode ReadJson(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			return JsonNode.Parse(File.ReadAllText(path));
		}
		catch (Exception ex)
		{
			CoreLogger.Write("autosave", "could not read " + path + ": " + ex.Message);
			return null;
		}
	}

	private static string JsonString(JsonNode node)
	{
		try
		{
			return node is JsonValue value && value.TryGetValue(out string text) ? text : null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static string[] SafeGetFiles(string directory, string pattern)
	{
		try
		{
			return Directory.Exists(directory) ? Directory.GetFiles(directory, pattern) : Array.Empty<string>();
		}
		catch (Exception)
		{
			return Array.Empty<string>();
		}
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception ex)
		{
			CoreLogger.Write("autosave", "could not delete " + path + ": " + ex.Message);
		}
	}

	private static string Now()
	{
		return DateTimeOffset.Now.ToString("o", CultureInfo.InvariantCulture);
	}
}
