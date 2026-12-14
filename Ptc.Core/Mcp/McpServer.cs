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

	private const int BindRetryMs = 30000;

	private const int ShellPollMs = 1000;

	private static int _started;

	private static int _port;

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
				if (ex.SocketErrorCode == SocketError.Interrupted || ex.SocketErrorCode == SocketError.OperationAborted)
				{
					throw;
				}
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
		try
		{
			using (client)
			{
				client.NoDelay = true;
				client.ReceiveTimeout = RequestTimeoutMs;
				client.SendTimeout = RequestTimeoutMs;
				using NetworkStream stream = client.GetStream();
				if (!ReadRequestHead(stream, out string method, out string target, out Dictionary<string, string> headers))
				{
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
					WriteText(stream, 404, "Not Found", "not found\n");
					return;
				}
				if (string.Equals(method, "GET", StringComparison.OrdinalIgnoreCase))
				{
					WriteText(stream, 405, "Method Not Allowed", "GET /mcp is not supported; use POST /mcp\n");
					return;
				}
				if (!string.Equals(method, "POST", StringComparison.OrdinalIgnoreCase))
				{
					WriteText(stream, 405, "Method Not Allowed", "method not allowed; use POST /mcp\n");
					return;
				}
				if (!headers.TryGetValue("content-length", out string lengthText) ||
					!int.TryParse(lengthText, NumberStyles.None, CultureInfo.InvariantCulture, out int length) ||
					length < 0)
				{
					WriteText(stream, 411, "Length Required", "Content-Length is required\n");
					return;
				}
				if (length > MaxBodyBytes)
				{
					WriteText(stream, 413, "Payload Too Large", "request body exceeds " + MaxBodyBytes + " bytes\n");
					return;
				}
				byte[] body = new byte[length];
				int read = 0;
				while (read < length)
				{
					int n = stream.Read(body, read, length - read);
					if (n <= 0)
					{
						return;
					}
					read += n;
				}
				string json = Encoding.UTF8.GetString(body);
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
	}

	private static bool ReadRequestHead(NetworkStream stream, out string method, out string target, out Dictionary<string, string> headers)
	{
		method = null;
		target = null;
		headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		MemoryStream buffer = new MemoryStream();
		bool complete = false;
		while (buffer.Length < MaxHeaderBytes)
		{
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

	private static void SendResult(NetworkStream stream, JsonNode id, JsonNode result)
	{
		WriteJson(stream, new JsonObject
		{
			["jsonrpc"] = "2.0",
			["id"] = id?.DeepClone(),
			["result"] = result
		});
	}

	private static void SendError(NetworkStream stream, JsonNode id, int code, string message)
	{
		WriteJson(stream, new JsonObject
		{
			["jsonrpc"] = "2.0",
			["id"] = id?.DeepClone(),
			["error"] = new JsonObject
			{
				["code"] = code,
				["message"] = message
			}
		});
	}

	// ------------------------------------------------------------------ JSON-RPC

	private static void ProcessJsonRpc(NetworkStream stream, string json)
	{
		JsonNode request;
		try
		{
			request = JsonNode.Parse(json);
		}
		catch (JsonException ex)
		{
			SendError(stream, null, -32700, "parse error: " + ex.Message);
			return;
		}
		if (request is not JsonObject obj)
		{
			SendError(stream, null, -32600, "invalid request");
			return;
		}
		string method = null;
		if (obj["method"] is JsonValue methodValue)
		{
			methodValue.TryGetValue(out method);
		}
		if (string.IsNullOrEmpty(method))
		{
			if (!obj.TryGetPropertyValue("id", out JsonNode idForInvalid) || idForInvalid == null)
			{
				WriteResponse(stream, 202, "Accepted", null, Array.Empty<byte>());
				return;
			}
			SendError(stream, idForInvalid, -32600, "invalid request: method is required");
			return;
		}
		if (!obj.TryGetPropertyValue("id", out JsonNode idNode) || idNode == null)
		{
			// Notifications (notifications/initialized, cancelled, ...) have no reply.
			WriteResponse(stream, 202, "Accepted", null, Array.Empty<byte>());
			return;
		}

		try
		{
			switch (method)
			{
			case "initialize":
				SendResult(stream, idNode, InitializeResult(obj["params"]));
				break;
			case "ping":
				SendResult(stream, idNode, new JsonObject());
				break;
			case "tools/list":
				SendResult(stream, idNode, new JsonObject { ["tools"] = McpTools.ToolCatalog() });
				break;
			case "tools/call":
				HandleToolCall(stream, idNode, obj["params"] as JsonObject);
				break;
			case "resources/list":
				SendResult(stream, idNode, new JsonObject { ["resources"] = new JsonArray() });
				break;
			case "prompts/list":
				SendResult(stream, idNode, new JsonObject { ["prompts"] = new JsonArray() });
				break;
			default:
				SendError(stream, idNode, -32601, "method not found: " + method);
				break;
			}
		}
		catch (Exception ex)
		{
			CoreLogger.Write("mcp", "handler failed: " + ex.GetType().Name + ": " + ex.Message);
			SendError(stream, idNode, -32603, ex.Message);
		}
	}

	private static JsonObject InitializeResult(JsonNode param)
	{
		string requested = null;
		if (param is JsonObject p && p["protocolVersion"] is JsonValue versionValue)
		{
			versionValue.TryGetValue(out requested);
		}
		string version = string.IsNullOrEmpty(requested) ? "2024-11-05" : requested;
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

	private static void HandleToolCall(NetworkStream stream, JsonNode idNode, JsonObject param)
	{
		string name = "";
		if (param?["name"] is JsonValue nameValue)
		{
			nameValue.TryGetValue(out name);
		}
		name ??= "";
		JsonObject args = param?["arguments"] as JsonObject ?? new JsonObject();
		string text;
		bool isError = false;
		try
		{
			text = RunTool(name, args);
		}
		catch (Exception ex)
		{
			text = ex is McpToolException ? ex.Message : ex.GetType().Name + ": " + ex.Message;
			isError = true;
		}
		SendResult(stream, idNode, new JsonObject
		{
			["content"] = new JsonArray(new JsonObject
			{
				["type"] = "text",
				["text"] = text
			}),
			["isError"] = isError
		});
	}

	private static string RunTool(string name, JsonObject args)
	{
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
		})
		{
			IsBackground = true,
			Name = "McpTool-" + name
		};
		worker.Start();
		if (!worker.Join(McpHost.ToolTimeoutMs))
		{
			int seconds = McpHost.ToolTimeoutMs / 1000;
			CoreLogger.Write("mcp", "tool " + name + " timed out after " + seconds + "s");
			throw new McpToolException("tool '" + name + "' timed out after " + seconds + "s");
		}
		if (error != null)
		{
			if (error is McpToolException)
			{
				throw error;
			}
			throw new McpToolException(error.GetType().Name + ": " + error.Message);
		}
		return result;
	}
}
