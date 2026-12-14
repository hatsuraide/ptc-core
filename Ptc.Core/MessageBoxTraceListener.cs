using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using Ptc.UI;

namespace Ptc.Core;

public sealed class MessageBoxTraceListener : TraceListener
{
	private static ConcurrentQueue<string> _messages = new ConcurrentQueue<string>();

	private static bool _dialogShown = false;

	private static readonly object _padlock = new object();

	public override void Fail(string? message)
	{
		Fail(message, null);
	}

	public override void Fail(string? message, string? detailMessage)
	{
		string text = message + (string.IsNullOrEmpty(detailMessage) ? "" : (Environment.NewLine + detailMessage));
		Application current = Application.Current;
		if (((current != null) ? ((DispatcherObject)current).Dispatcher : null) != null)
		{
			_messages.Enqueue(text);
			if (_dialogShown)
			{
				return;
			}
			lock (_padlock)
			{
				if (_dialogShown)
				{
					return;
				}
				try
				{
					_dialogShown = true;
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						string result = "";
						while (_messages.TryDequeue(out result))
						{
							new ScrollableMessageBox(result, "Assertion Failed").ShowDialog();
						}
					}));
					return;
				}
				catch
				{
					Console.Error.WriteLine("Failed to show assertion UI");
					return;
				}
				finally
				{
					_dialogShown = false;
				}
			}
		}
		Console.Error.WriteLine("ASSERT: " + text);
	}

	public override void Write(string message)
	{
	}

	public override void WriteLine(string message)
	{
	}
}
