using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;

namespace Ptc.Core.Mcp;

/// <summary>
/// Embedded MCP endpoint.  Starts from a module initializer only when
/// [mcp] enabled = true, waits for Mathcad's shell to finish initializing, then
/// serves JSON-RPC over a minimal HTTP/1.1 server on 127.0.0.1.
///
/// HttpListener (http.sys) is avoided on purpose: it is unreliable under Wine,
/// and a TcpListener needs no URL ACL, no prefix registration and no admin.
/// </summary>
internal static class McpServer
{
	private const int DefaultPort = 8765;

	private const int MaxBodyBytes = 1048576;

	private const int MaxHeaderBytes = 65536;

	private const int RequestTimeoutMs = 15000;

	private const int RequestDeadlineMs = 8000;

	private const int MaxConcurrentConnections = 16;

	private const int MaxToolWorkers = 4;

	private const int BindRetryMs = 30000;

	private const int ShellPollMs = 1000;

	private static int _started;

	private static int _port;

	private static int _activeConnections;

	private static int _activeWorkers;

	private static Thread _thread;

	[ModuleInitializer]
	internal static void ModuleInit()
	{
		try
		{
			if (!CoreIni.GetBool("mcp", "enabled", false))
			{
				CoreLogger.Write("mcp", "mcp disabled in ini");
				return;
			}
			if (Interlocked.Exchange(ref _started, 1) != 0)
			{
				return;
			}
			int port = CoreIni.GetInt("mcp", "port", DefaultPort);
			if (port < 1 || port > 65535)
			{
				CoreLogger.Write("mcp", "invalid port " + port + ", using " + DefaultPort);
				port = DefaultPort;
			}
			_port = port;
			_thread = new Thread(Run)
			{
				IsBackground = true,
				Name = "EmbeddedMcp"
			};
			_thread.Start();
			CoreLogger.Write("mcp", "module init: worker started (port " + port + ")");
		}
		catch (Exception ex)
		{
			CoreLogger.Write("mcp", "module init failed: " + ex.Message);
		}
	}

	private static void Run()
	{
		while (true)
		{
			try
			{
				while (true)
				{
					try
					{
						if (McpHost.IsShellReady())
						{
							break;
						}
					}
					catch (Exception)
					{
					}
					Thread.Sleep(ShellPollMs);
				}
				CoreLogger.Write("mcp", "shell ready");
				BindAndServe();
			}
			catch (Exception ex)
			{
				CoreLogger.Write("mcp", "worker failed: " + ex.GetType().Name + ": " + ex.Message);
			}
			Thread.Sleep(5000);
		}
	}

	// ------------------------------------------------------------------ listener

	private static void BindAndServe()
	{
		bool bindFailureLogged = false;
		while (true)
		{
			TcpListener listener = null;
			try
			{
				listener = new TcpListener(IPAddress.Loopback, _port);
				try
				{
					listener.Server.ExclusiveAddressUse = true;
				}
				catch (Exception)
				{
				}
				listener.Start(64);
				bindFailureLogged = false;
				CoreLogger.Write("mcp", "listening on 127.0.0.1:" + _port);
				AcceptLoop(listener);
			}
			catch (SocketException ex)
			{
				try
				{
					listener?.Stop();
				}
				catch (Exception)
				{
				}
				if (!bindFailureLogged)
				{
					CoreLogger.Write("mcp", "bind failed on 127.0.0.1:" + _port + ": " + ex.Message + "; retrying every " + BindRetryMs / 1000 + "s");
					bindFailureLogged = true;
				}
				Thread.Sleep(BindRetryMs);
			}
			catch (Exception ex)
			{
				try
				{
					listener?.Stop();
				}
				catch (Exception)
				{
				}
				if (!bindFailureLogged)
				{
					CoreLogger.Write("mcp", "listener error: " + ex.GetType().Name + ": " + ex.Message + "; retrying every " + BindRetryMs / 1000 + "s");
					bindFailureLogged = true;
				}
				Thread.Sleep(BindRetryMs);
			}
		}
	}

	private static void AcceptLoop(TcpListener listener)
	{
		while (true)
		{
			TcpClient client;
			try
			{
				client = listener.AcceptTcpClient();
			}
			catch (SocketException ex)
			{
				CoreLogger.Write("mcp", "accept error: " + ex.SocketErrorCode + ": " + ex.Message);
				Thread.Sleep(100);
				continue;
			}
			catch (Exception ex)
			{
				CoreLogger.Write("mcp", "accept error: " + ex.GetType().Name + ": " + ex.Message);
				Thread.Sleep(100);
				continue;
			}
			try
			{
				ThreadPool.QueueUserWorkItem(_ => HandleClient(client));
			}
			catch (Exception)
			{
				client.Close();
			}
		}
	}

	// ------------------------------------------------------------------ HTTP

	private static void HandleClient(TcpClient client)
	{
		int active = Interlocked.Increment(ref _activeConnections);
		if (active > MaxConcurrentConnections)
		{
			Interlocked.Decrement(ref _activeConnections);
			try
			{
				client.Close();
			}
			catch (Exception)
			{
			}
			return;
		}
		try
		{
			using (client)
			{
				client.NoDelay = true;
				client.ReceiveTimeout = RequestTimeoutMs;
				client.SendTimeout = RequestTimeoutMs;
				using NetworkStream stream = client.GetStream();
				long deadline = Environment.TickCount64 + RequestDeadlineMs;
				if (!ReadRequestHead(stream, deadline, out string method, out string target, out Dictionary<string, string> headers))
				{
					return;
				}
				if (!IsAllowedHost(headers) || !IsAllowedOrigin(headers))
				{
					Reject(stream, headers, 403, "Forbidden", "request rejected: Host/Origin must be loopback on 127.0.0.1 or localhost\n");
					return;
				}
				string path = target;
				int query = path.IndexOf('?');
				if (query >= 0)
				{
					path = path.Substring(0, query);
				}
				if (!string.Equals(path, "/mcp", StringComparison.Ordinal))
				{
					Reject(stream, headers, 404, "Not Found", "not found\n");
					return;
				}
				if (string.Equals(method, "GET", StringComparison.OrdinalIgnoreCase))
				{
					Reject(stream, headers, 405, "Method Not Allowed", "GET /mcp is not supported; use POST /mcp\n");
					return;
				}
				if (!string.Equals(method, "POST", StringComparison.OrdinalIgnoreCase))
				{
					Reject(stream, headers, 405, "Method Not Allowed", "method not allowed; use POST /mcp\n");
					return;
				}
				if (!IsJsonContentType(headers))
				{
					Reject(stream, headers, 415, "Unsupported Media Type", "Content-Type must be application/json\n");
					return;
				}
				if (!headers.TryGetValue("content-length", out string lengthText) ||
					!int.TryParse(lengthText, NumberStyles.None, CultureInfo.InvariantCulture, out int length) ||
					length < 0)
				{
					Reject(stream, headers, 411, "Length Required", "Content-Length is required\n");
					return;
				}
				if (length > MaxBodyBytes)
				{
					Reject(stream, headers, 413, "Payload Too Large", "request body exceeds " + MaxBodyBytes + " bytes\n");
					return;
				}
				byte[] body = new byte[length];
				int read = 0;
				while (read < length)
				{
					if (Environment.TickCount64 > deadline)
					{
						return;
					}
					int n = stream.Read(body, read, length - read);
					if (n <= 0)
					{
						return;
					}
					read += n;
				}
				string json = Encoding.UTF8.GetString(body);
				if (json.Length > 0 && json[0] == '\uFEFF')
				{
					json = json.Substring(1);
				}
				ProcessJsonRpc(stream, json);
			}
		}
		catch (IOException)
		{
		}
		catch (SocketException)
		{
		}
		catch (Exception ex)
		{
			CoreLogger.Write("mcp", "request failed: " + ex.GetType().Name + ": " + ex.Message);
		}
		finally
		{
			Interlocked.Decrement(ref _activeConnections);
		}
	}

	private static bool IsAllowedHost(Dictionary<string, string> headers)
	{
		if (!headers.TryGetValue("host", out string host) || string.IsNullOrEmpty(host))
		{
			return false;
		}
		return string.Equals(host, "127.0.0.1:" + _port, StringComparison.OrdinalIgnoreCase) ||
			string.Equals(host, "localhost:" + _port, StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsAllowedOrigin(Dictionary<string, string> headers)
	{
		if (!headers.TryGetValue("origin", out string origin))
		{
			return true;
		}
		if (string.IsNullOrEmpty(origin) || !Uri.TryCreate(origin, UriKind.Absolute, out Uri uri))
		{
			return false;
		}
		if (!string.Equals(uri.Scheme, "http", StringComparison.OrdinalIgnoreCase) &&
			!string.Equals(uri.Scheme, "https", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return uri.IsLoopback;
	}

	private static bool IsJsonContentType(Dictionary<string, string> headers)
	{
		if (!headers.TryGetValue("content-type", out string contentType) || string.IsNullOrEmpty(contentType))
		{
			return false;
		}
		int semi = contentType.IndexOf(';');
		string media = (semi >= 0 ? contentType.Substring(0, semi) : contentType).Trim();
		return string.Equals(media, "application/json", StringComparison.OrdinalIgnoreCase);
	}

	private static void Reject(NetworkStream stream, Dictionary<string, string> headers, int status, string reason, string text)
	{
		DrainDeclaredBody(stream, headers);
		WriteText(stream, status, reason, text);
		ShutdownSendAndDrain(stream);
	}

	private static void DrainDeclaredBody(NetworkStream stream, Dictionary<string, string> headers)
	{
		try
		{
			if (!headers.TryGetValue("content-length", out string lengthText) ||
				!int.TryParse(lengthText, NumberStyles.None, CultureInfo.InvariantCulture, out int length) ||
				length <= 0)
			{
				return;
			}
			int remaining = Math.Min(length, 65536);
			byte[] scratch = new byte[4096];
			stream.ReadTimeout = 500;
			while (remaining > 0)
			{
				int n = stream.Read(scratch, 0, Math.Min(scratch.Length, remaining));
				if (n <= 0)
				{
					break;
				}
				remaining -= n;
			}
			stream.ReadTimeout = RequestTimeoutMs;
		}
		catch (Exception)
		{
		}
	}

	private static void ShutdownSendAndDrain(NetworkStream stream)
	{
		try
		{
			stream.Socket.Shutdown(SocketShutdown.Send);
			byte[] scratch = new byte[2048];
			stream.ReadTimeout = 200;
			for (int i = 0; i < 8; i++)
			{
				if (stream.Read(scratch, 0, scratch.Length) <= 0)
				{
					break;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static bool ReadRequestHead(NetworkStream stream, long deadline, out string method, out string target, out Dictionary<string, string> headers)
	{
		method = null;
		target = null;
		headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		MemoryStream buffer = new MemoryStream();
		bool complete = false;
		while (buffer.Length < MaxHeaderBytes)
		{
			if (Environment.TickCount64 > deadline)
			{
				return false;
			}
			int b = stream.ReadByte();
			if (b < 0)
			{
				return false;
			}
			buffer.WriteByte((byte)b);
			int len = (int)buffer.Length;
			if (len >= 4)
			{
				byte[] bytes = buffer.GetBuffer();
				if (bytes[len - 4] == 13 && bytes[len - 3] == 10 && bytes[len - 2] == 13 && bytes[len - 1] == 10)
				{
					complete = true;
					break;
				}
			}
		}
		if (!complete)
		{
			return false;
		}
		string text = Encoding.ASCII.GetString(buffer.ToArray());
		string[] lines = text.Split(new[] { "\r\n" }, StringSplitOptions.None);
		string[] requestLine = lines[0].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		if (requestLine.Length < 2)
		{
			return false;
		}
		method = requestLine[0];
		target = requestLine[1];
		for (int i = 1; i < lines.Length; i++)
		{
			string line = lines[i];
			if (line.Length == 0)
			{
				continue;
			}
			int colon = line.IndexOf(':');
			if (colon <= 0)
			{
				continue;
			}
			string name = line.Substring(0, colon).Trim().ToLowerInvariant();
			string value = line.Substring(colon + 1).Trim();
			headers[name] = value;
		}
		return true;
	}

	private static void WriteResponse(NetworkStream stream, int status, string reason, string contentType, byte[] body)
	{
		StringBuilder head = new StringBuilder();
		head.Append("HTTP/1.1 ").Append(status.ToString(CultureInfo.InvariantCulture)).Append(' ').Append(reason).Append("\r\n");
		if (contentType != null)
		{
			head.Append("Content-Type: ").Append(contentType).Append("\r\n");
		}
		head.Append("Content-Length: ").Append((body?.Length ?? 0).ToString(CultureInfo.InvariantCulture)).Append("\r\n");
		head.Append("Connection: close\r\n\r\n");
		byte[] headBytes = Encoding.ASCII.GetBytes(head.ToString());
		stream.Write(headBytes, 0, headBytes.Length);
		if (body != null && body.Length > 0)
		{
			stream.Write(body, 0, body.Length);
		}
		stream.Flush();
	}

	private static void WriteText(NetworkStream stream, int status, string reason, string text)
	{
		WriteResponse(stream, status, reason, "text/plain; charset=utf-8", Encoding.UTF8.GetBytes(text));
	}

	private static void WriteJson(NetworkStream stream, JsonNode node)
	{
		byte[] body = Encoding.UTF8.GetBytes(node.ToJsonString(new JsonSerializerOptions { WriteIndented = false }));
		WriteResponse(stream, 200, "OK", "application/json", body);
	}

	private static JsonObject BuildResult(JsonNode id, JsonNode result)
	{
		return new JsonObject
		{
			["jsonrpc"] = "2.0",
			["id"] = id?.DeepClone(),
			["result"] = result
		};
	}

	private static JsonObject BuildError(JsonNode id, int code, string message)
	{
		return new JsonObject
		{
			["jsonrpc"] = "2.0",
			["id"] = id?.DeepClone(),
			["error"] = new JsonObject
			{
				["code"] = code,
				["message"] = message
			}
		};
	}

	private static void SendError(NetworkStream stream, JsonNode id, int code, string message)
	{
		WriteJson(stream, BuildError(id, code, message));
	}

	// ------------------------------------------------------------------ JSON-RPC

	private static void ProcessJsonRpc(NetworkStream stream, string json)
	{
		JsonNode request;
		try
		{
			request = JsonNode.Parse(json);
		}
		catch (Exception ex)
		{
			SendError(stream, null, -32700, "parse error: " + ex.Message);
			return;
		}
		if (request is JsonArray batch)
		{
			if (batch.Count == 0)
			{
				SendError(stream, null, -32600, "invalid request: empty batch");
				return;
			}
			JsonArray responses = new JsonArray();
			foreach (JsonNode item in batch)
			{
				JsonNode response = ProcessMessage(item);
				if (response != null)
				{
					responses.Add(response);
				}
			}
			if (responses.Count == 0)
			{
				WriteResponse(stream, 202, "Accepted", null, Array.Empty<byte>());
			}
			else
			{
				WriteJson(stream, responses);
			}
			return;
		}
		JsonNode single = ProcessMessage(request);
		if (single == null)
		{
			// Notifications (notifications/initialized, cancelled, ...) have no reply.
			WriteResponse(stream, 202, "Accepted", null, Array.Empty<byte>());
		}
		else
		{
			WriteJson(stream, single);
		}
	}

	private static JsonNode ProcessMessage(JsonNode node)
	{
		if (node is not JsonObject obj)
		{
			return BuildError(null, -32600, "invalid request");
		}
		string method = null;
		if (obj["method"] is JsonValue methodValue)
		{
			methodValue.TryGetValue(out method);
		}
		if (string.IsNullOrEmpty(method))
		{
			if (obj.ContainsKey("result") || obj.ContainsKey("error"))
			{
				// A JSON-RPC response object from the client: acknowledge, no reply.
				return null;
			}
			JsonNode invalidId = obj.TryGetPropertyValue("id", out JsonNode idForInvalid) ? idForInvalid : null;
			return BuildError(invalidId, -32600, "invalid request: method is required");
		}
		if (!obj.TryGetPropertyValue("id", out JsonNode idNode) || idNode == null)
		{
			return null;
		}

		try
		{
			switch (method)
			{
			case "initialize":
				return BuildResult(idNode, InitializeResult(obj["params"]));
			case "ping":
				return BuildResult(idNode, new JsonObject());
			case "tools/list":
				return BuildResult(idNode, new JsonObject { ["tools"] = McpTools.ToolCatalog() });
			case "tools/call":
				return HandleToolCall(idNode, obj["params"]);
			case "resources/list":
				return BuildResult(idNode, new JsonObject { ["resources"] = new JsonArray() });
			case "prompts/list":
				return BuildResult(idNode, new JsonObject { ["prompts"] = new JsonArray() });
			default:
				return BuildError(idNode, -32601, "method not found: " + method);
			}
		}
		catch (Exception ex)
		{
			CoreLogger.Write("mcp", "handler failed: " + ex.GetType().Name + ": " + ex.Message);
			return BuildError(idNode, -32603, ex.Message);
		}
	}

	private static JsonObject InitializeResult(JsonNode param)
	{
		string requested = null;
		if (param is JsonObject p && p["protocolVersion"] is JsonValue versionValue)
		{
			versionValue.TryGetValue(out requested);
		}
		string version = "2024-11-05";
		if (!string.IsNullOrEmpty(requested))
		{
			if (requested == "2024-11-05" || requested == "2025-03-26" || requested == "2025-06-18")
			{
				version = requested;
			}
		}
		return new JsonObject
		{
			["protocolVersion"] = version,
			["capabilities"] = new JsonObject
			{
				["tools"] = new JsonObject
				{
					["listChanged"] = false
				}
			},
			["serverInfo"] = new JsonObject
			{
				["name"] = "mathcad-mcp-embedded",
				["version"] = "1.0.0"
			}
		};
	}

	private static JsonNode HandleToolCall(JsonNode idNode, JsonNode paramNode)
	{
		if (paramNode is not JsonObject param)
		{
			return BuildError(idNode, -32602, "params must be an object");
		}
		string name = "";
		if (param["name"] is JsonValue nameValue)
		{
			nameValue.TryGetValue(out name);
		}
		name ??= "";
		if (name.Length == 0)
		{
			return BuildError(idNode, -32602, "tool name is required");
		}
		JsonNode argsNode = null;
		param.TryGetPropertyValue("arguments", out argsNode);
		if (argsNode != null && argsNode is not JsonObject)
		{
			return BuildError(idNode, -32602, "arguments must be an object");
		}
		if (!McpTools.IsKnownTool(name))
		{
			return BuildError(idNode, -32602, "unknown tool: " + name);
		}
		JsonObject args = argsNode as JsonObject ?? new JsonObject();
		string text;
		bool isError = false;
		try
		{
			text = RunTool(name, args);
			if (PayloadIsError(text))
			{
				// Structured failure payload: a normal tool result (isError:false) so clients read
				// {ok:false, error, ...} directly instead of an "Error: {...}" exception string.
				// Non-JSON text is wrapped as {ok:false, error, tool} and is a real error.
				bool structured = IsJsonObject(text);
				text = McpTools.NormalizeErrorPayload(name, text);
				isError = !structured;
			}
		}
		catch (Exception ex)
		{
			if (McpTools.HasStructuredFailures(name))
			{
				// Timeout / worker rejection: keep the evaluation JSON shape (region outcome is unknown here).
				text = McpTools.FailureJson(McpTools.ErrorMessage(ex), name);
			}
			else
			{
				// {ok:false, error, tool, ...details} (details e.g. solve_block conflicts).
				text = McpTools.ErrorJson(name, ex);
			}
			// Deliberate tool failures (bad argument values, conflicts, region not found, ...) are
			// normal results; timeouts, worker rejection and unexpected exceptions stay isError:true.
			isError = ex is not McpToolException toolEx || toolEx.Unexpected;
		}
		return BuildResult(idNode, new JsonObject
		{
			["content"] = new JsonArray(new JsonObject
			{
				["type"] = "text",
				["text"] = text
			}),
			["isError"] = isError
		});
	}

	private static bool IsJsonObject(string text)
	{
		try
		{
			return JsonNode.Parse(text ?? "") is JsonObject;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static bool PayloadIsError(string text)
	{
		try
		{
			if (JsonNode.Parse(text) is JsonObject obj)
			{
				if (obj.TryGetPropertyValue("ok", out JsonNode okNode) &&
					okNode is JsonValue okValue &&
					okValue.TryGetValue(out bool ok) &&
					!ok)
				{
					return true;
				}
				if (obj.ContainsKey("error"))
				{
					return true;
				}
				if (obj.TryGetPropertyValue("error_code", out JsonNode ecNode) &&
					ecNode is JsonValue ecValue &&
					ecValue.TryGetValue(out int ec) &&
					ec != 0)
				{
					return true;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static string RunTool(string name, JsonObject args)
	{
		int workers = Interlocked.Increment(ref _activeWorkers);
		if (workers > MaxToolWorkers)
		{
			Interlocked.Decrement(ref _activeWorkers);
			throw new McpToolException("tool '" + name + "' rejected: " + MaxToolWorkers + " tool calls are already running or timed out; retry shortly") { Unexpected = true };
		}
		string result = null;
		Exception error = null;
		Thread worker = new Thread(() =>
		{
			try
			{
				result = McpTools.Call(name, args);
			}
			catch (Exception ex)
			{
				error = ex;
			}
			finally
			{
				Interlocked.Decrement(ref _activeWorkers);
			}
		})
		{
			IsBackground = true,
			Name = "McpTool-" + name
		};
		worker.Start();
		int timeoutMs = McpTools.ToolTimeoutMs(name);
		if (!worker.Join(timeoutMs))
		{
			int seconds = timeoutMs / 1000;
			CoreLogger.Write("mcp", "tool " + name + " timed out after " + seconds + "s");
			throw new McpToolException("tool '" + name + "' timed out after " + seconds + "s; outcome unknown (the call may still complete)") { Unexpected = true };
		}
		if (error != null)
		{
			if (error is McpToolException)
			{
				throw error;
			}
			throw new McpToolException(error.GetType().Name + ": " + error.Message) { Unexpected = true };
		}
		return result;
	}
}
