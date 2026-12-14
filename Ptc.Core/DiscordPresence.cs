using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Ptc.Core;

/// <summary>
/// Discord Rich Presence over the local Discord IPC socket.
///
/// Starts as soon as this assembly is loaded (module initializer) and reconnects
/// on its own. Configured from the [discord] section of Ptc.Core.ini; with no
/// file at all it uses the built-in application id below.
///
/// The IPC endpoint is a Unix domain socket on Linux (/run/user/&lt;uid&gt;/discord-ipc-N
/// or /tmp/discord-ipc-N — reachable from inside Wine, which forwards AF_UNIX)
/// and a named pipe on Windows (\\.\pipe\discord-ipc-N).
/// </summary>
internal static class DiscordPresence
{
	private const string DefaultApplicationId = "1582098569463201885";

	private const int RefreshSeconds = 20;

	private const int ConnectTimeoutMs = 4000;

	private const int ReplyTimeoutMs = 8000;

	private static readonly long StartUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

	private static Thread _thread;

	private static int _started;

	[ModuleInitializer]
	internal static void ModuleInit()
	{
		try
		{
			if (!CoreIni.GetBool("discord", "enabled", fallback: true))
			{
				return;
			}
			if (Interlocked.Exchange(ref _started, 1) == 0)
			{
				_thread = new Thread(Loop)
				{
					IsBackground = true,
					Name = "DiscordPresence"
				};
				_thread.Start();
				CoreLogger.Write("discord", "module init: worker started, app id=" + ApplicationId());
			}
		}
		catch (Exception ex)
		{
			CoreLogger.Write("discord", "module init failed: " + ex.Message);
		}
	}

	private static void Loop()
	{
		// Reconnect quickly when Discord comes back, and keep the log to one
		// line per state change instead of one per failed probe.
		bool everConnected = false;
		bool offlineLogged = false;
		int retrySeconds = 3;

		while (true)
		{
			if (!CoreIni.GetBool("discord", "enabled", fallback: true))
			{
				Thread.Sleep(10000);
				continue;
			}

			Stream stream = Connect(out string where, out string lastError);
			if (stream == null)
			{
				if (!offlineLogged)
				{
					CoreLogger.Write("discord", "no IPC socket, waiting for Discord (" + lastError + ")");
					offlineLogged = true;
				}
				Thread.Sleep(retrySeconds * 1000);
				retrySeconds = Math.Min(retrySeconds + 2, 15);
				continue;
			}

			retrySeconds = 3;
			try
			{
				using (stream)
				{
					CoreLogger.Write("discord", everConnected ? "reconnected to " + where : "connected to " + where);
					offlineLogged = false;

					Send(stream, 0, "{\"v\":1,\"client_id\":\"" + ApplicationId() + "\"}");
					Frame ready = ReadFrame(stream, ReplyTimeoutMs);
					CoreLogger.Write("discord", "handshake reply op=" + ready.Opcode + ": " + Shorten(ready.Payload));
					if (ready.Opcode != 1)
					{
						throw new IOException("unexpected handshake reply (opcode " + ready.Opcode + ")");
					}
					everConnected = true;

					while (true)
					{
						Send(stream, 1, ActivityJson());
						Frame reply = ReadFrame(stream, ReplyTimeoutMs);
						CoreLogger.Write("discord", "activity reply op=" + reply.Opcode + ": " + Shorten(reply.Payload));
						if (reply.Payload != null && reply.Payload.IndexOf("\"evt\":\"ERROR\"", StringComparison.Ordinal) >= 0)
						{
							CoreLogger.Write("discord", "activity rejected: " + Shorten(reply.Payload));
						}
						Thread.Sleep(RefreshSeconds * 1000);
					}
				}
			}
			catch (Exception ex)
			{
				CoreLogger.Write("discord", "connection ended: " + ex.GetType().Name + ": " + ex.Message);
				Thread.Sleep(retrySeconds * 1000);
			}
		}
	}

	private static string ApplicationId()
	{
		string configured = CoreIni.Get("discord", "application_id");
		return string.IsNullOrEmpty(configured) ? DefaultApplicationId : configured.Trim();
	}

	private static string ActivityJson()
	{
		string details = CoreIni.Get("discord", "details");
		string largeImage = CoreIni.Get("discord", "large_image");
		string largeText = CoreIni.Get("discord", "large_text");
		string smallImage = CoreIni.Get("discord", "small_image");
		string smallText = CoreIni.Get("discord", "small_text");

		var activity = new Dictionary<string, object>
		{
			["details"] = string.IsNullOrEmpty(details) ? "PTC Mathcad Prime" : details,
			["timestamps"] = new Dictionary<string, object> { ["start"] = StartUnix },
			["instance"] = false
		};

		string state = ResolveState(CoreIni.Get("discord", "state"));
		if (state != null)
		{
			activity["state"] = state;
		}

		var assets = new Dictionary<string, object>();
		if (!string.IsNullOrEmpty(largeImage))
		{
			assets["large_image"] = largeImage;
			if (!string.IsNullOrEmpty(largeText))
			{
				assets["large_text"] = largeText;
			}
		}
		if (!string.IsNullOrEmpty(smallImage))
		{
			assets["small_image"] = smallImage;
			if (!string.IsNullOrEmpty(smallText))
			{
				assets["small_text"] = smallText;
			}
		}
		if (assets.Count > 0)
		{
			activity["assets"] = assets;
		}

		var payload = new Dictionary<string, object>
		{
			["cmd"] = "SET_ACTIVITY",
			["nonce"] = Guid.NewGuid().ToString("N"),
			["args"] = new Dictionary<string, object>
			{
				["pid"] = Environment.ProcessId,
				["activity"] = activity
			}
		};

		return JsonSerializer.Serialize(payload);
	}

	/// <summary>
	/// state = off      -> no state line
	/// state = file     -> the worksheet name from the main window title
	/// anything else    -> that text (default when unset)
	/// </summary>
	private static string ResolveState(string configured)
	{
		if (string.IsNullOrEmpty(configured))
		{
			return "Engineering calculations";
		}
		if (configured.Equals("off", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		if (configured.Equals("file", StringComparison.OrdinalIgnoreCase))
		{
			return CurrentWorksheetName();
		}
		return configured;
	}

	private static string CurrentWorksheetName()
	{
		try
		{
			Process self = Process.GetCurrentProcess();
			string title = null;
			try
			{
				self.Refresh();
				title = self.MainWindowTitle;
			}
			catch (Exception)
			{
			}

			if (string.IsNullOrEmpty(title))
			{
				foreach (Process other in Process.GetProcessesByName("MathcadPrime"))
				{
					try
					{
						other.Refresh();
						if (!string.IsNullOrEmpty(other.MainWindowTitle))
						{
							title = other.MainWindowTitle;
							break;
						}
					}
					catch (Exception)
					{
					}
				}
			}

			if (string.IsNullOrEmpty(title))
			{
				return "Untitled";
			}

			// "PTC Mathcad Prime 12.0.0.1 - [ACADEMIC] - worksheet.mcdx"
			int separator = title.LastIndexOf(" - ", StringComparison.Ordinal);
			string name = (separator >= 0 ? title.Substring(separator + 3) : title).Trim();
			// The title carries the full path for saved worksheets; show the file name only.
			int slash = name.LastIndexOfAny(new char[2] { '\\', '/' });
			if (slash >= 0)
			{
				name = name.Substring(slash + 1);
			}
			return name.Length == 0 ? "Untitled" : name;
		}
		catch (Exception)
		{
			return "Untitled";
		}
	}

	// ------------------------------------------------------------------ IPC

	private static Stream Connect(out string where, out string lastError)
	{
		where = null;
		lastError = null;
		string first = null;
		foreach (string candidate in Candidates())
		{
			first ??= candidate;
			try
			{
				if (candidate.StartsWith("\\\\.\\pipe\\", StringComparison.Ordinal))
				{
					var pipe = new NamedPipeClientStream(".", candidate.Substring("\\\\.\\pipe\\".Length), PipeDirection.InOut, PipeOptions.None);
					pipe.Connect(ConnectTimeoutMs);
					where = candidate;
					return pipe;
				}

				var socket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified)
				{
					SendTimeout = ConnectTimeoutMs,
					ReceiveTimeout = ReplyTimeoutMs
				};
				socket.Connect(new UnixDomainSocketEndPoint(candidate));
				where = candidate;
				return new NetworkStream(socket, ownsSocket: true);
			}
			catch (Exception ex)
			{
				lastError = ex.GetType().Name + ": " + ex.Message;
			}
		}
		if (lastError == null)
		{
			lastError = "no candidates (first " + first + ")";
		}
		return null;
	}

	private static IEnumerable<string> Candidates()
	{
		string configured = CoreIni.Get("discord", "socket");
		if (!string.IsNullOrEmpty(configured))
		{
			yield return configured.Trim();
		}

		foreach (string directory in RuntimeDirectories())
		{
			for (int i = 0; i < 10; i++)
			{
				string path = directory + "/discord-ipc-" + i;
				if (ExistsUnix(path))
				{
					yield return path;
				}
			}
		}

		// Named pipes only make sense on real Windows; under Wine the Discord
		// client on the host owns the Unix socket instead.
		if (!IsWine())
		{
			for (int i = 0; i < 10; i++)
			{
				yield return "\\\\.\\pipe\\discord-ipc-" + i;
			}
		}
	}

	private static IEnumerable<string> RuntimeDirectories()
	{
		var directories = new List<string>();
		var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		foreach (string variable in new string[2] { "XDG_RUNTIME_DIR", "WINE_HOST_XDG_RUNTIME_DIR" })
		{
			string value = null;
			try
			{
				value = Environment.GetEnvironmentVariable(variable);
			}
			catch (Exception)
			{
			}
			if (!string.IsNullOrEmpty(value) && seen.Add(value))
			{
				directories.Add(value.TrimEnd('/'));
			}
		}

		// Wine hides XDG_RUNTIME_DIR; the session directory is still reachable.
		try
		{
			foreach (string directory in Directory.GetDirectories("Z:\\run\\user"))
			{
				string unix = "/run/user/" + Path.GetFileName(directory);
				if (seen.Add(unix))
				{
					directories.Add(unix);
				}
			}
		}
		catch (Exception)
		{
		}

		if (seen.Add("/tmp"))
		{
			directories.Add("/tmp");
		}

		return directories;
	}

	private static bool ExistsUnix(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return true;
			}
			return File.Exists("Z:" + path.Replace('/', '\\'));
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static bool IsWine()
	{
		try
		{
			return Environment.GetEnvironmentVariable("WINEPREFIX") != null
				|| Environment.GetEnvironmentVariable("WINE_HOST_XDG_RUNTIME_DIR") != null;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static void Send(Stream stream, int opcode, string json)
	{
		byte[] payload = Encoding.UTF8.GetBytes(json);
		byte[] frame = new byte[8 + payload.Length];
		BitConverter.TryWriteBytes(new Span<byte>(frame, 0, 4), opcode);
		BitConverter.TryWriteBytes(new Span<byte>(frame, 4, 4), payload.Length);
		Buffer.BlockCopy(payload, 0, frame, 8, payload.Length);
		stream.Write(frame, 0, frame.Length);
		stream.Flush();
	}

	private sealed class Frame
	{
		public int Opcode;

		public string Payload;
	}

	private static Frame ReadFrame(Stream stream, int timeoutMs)
	{
		Task<Frame> task = ReadFrameAsync(stream, timeoutMs);
		if (!task.Wait(timeoutMs + 1000))
		{
			throw new TimeoutException("no reply from Discord within " + timeoutMs + " ms");
		}
		return task.Result;
	}

	private static async Task<Frame> ReadFrameAsync(Stream stream, int timeoutMs)
	{
		using var cts = new CancellationTokenSource(timeoutMs);
		byte[] header = new byte[8];
		await ReadExactlyAsync(stream, header, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
		int opcode = BitConverter.ToInt32(header, 0);
		int length = BitConverter.ToInt32(header, 4);
		if (length < 0 || length > 1 << 20)
		{
			throw new InvalidDataException("unreasonable frame length " + length);
		}
		byte[] payload = new byte[length];
		if (length > 0)
		{
			await ReadExactlyAsync(stream, payload, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
		}
		return new Frame
		{
			Opcode = opcode,
			Payload = Encoding.UTF8.GetString(payload)
		};
	}

	private static async Task ReadExactlyAsync(Stream stream, byte[] buffer, CancellationToken token)
	{
		int offset = 0;
		while (offset < buffer.Length)
		{
			int read = await stream.ReadAsync(buffer.AsMemory(offset, buffer.Length - offset), token).ConfigureAwait(continueOnCapturedContext: false);
			if (read <= 0)
			{
				throw new EndOfStreamException("Discord closed the connection");
			}
			offset += read;
		}
	}

	private static string Shorten(string text)
	{
		if (text == null)
		{
			return "(null)";
		}
		return text.Length <= 300 ? text : text.Substring(0, 300) + "…";
	}
}
