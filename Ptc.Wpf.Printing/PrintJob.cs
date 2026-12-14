using System;
using System.IO;
using System.Printing;
using System.Windows.Documents;
using System.Windows.Documents.Serialization;
using System.Windows.Xps;
using System.Windows.Xps.Packaging;
using Ptc.IO;

namespace Ptc.Wpf.Printing;

public class PrintJob
{
	private XpsDocument _activeXpsDocument;

	private XpsDocumentWriter _docWriter;

	public IDocumentPaginatorSource PrintableDocument { get; set; }

	public bool IsRunning { get; private set; }

	public event EventHandler<WritingProgressChangedEventArgs> JobStarted;

	public event EventHandler<WritingCompletedEventArgs> JobCompleted;

	public void Print(PrintQueue queue, PrintTicket ticket, bool async)
	{
		XpsDocumentWriter docWriter = PrintQueue.CreateXpsDocumentWriter(queue);
		if (async)
		{
			WriteAsync(docWriter, ticket);
		}
		else
		{
			Write(docWriter, ticket);
		}
	}

	public void PrintToFile(string filePath, bool async)
	{
		XpsDocumentWriter xpsDocumentWriter = GetXpsDocumentWriter(filePath);
		if (async)
		{
			WriteAsync(xpsDocumentWriter, null);
		}
		else
		{
			Write(xpsDocumentWriter, null);
		}
	}

	public void CancelAsyncJob()
	{
		if (DebugTools.AssertNotNull(_docWriter, null).Passed)
		{
			_docWriter.CancelAsync();
		}
	}

	private void Write(XpsDocumentWriter docWriter, PrintTicket ticket)
	{
		if (!JobInitialize(docWriter))
		{
			return;
		}
		Exception ex = null;
		try
		{
			if (ticket == null)
			{
				docWriter.Write(PrintableDocument.DocumentPaginator);
			}
			else
			{
				docWriter.Write(PrintableDocument.DocumentPaginator, ticket);
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		finally
		{
			JobFinalize(docWriter, new WritingCompletedEventArgs(cancelled: true, null, ex));
		}
		if (ex != null)
		{
			DebugTools.FailAssertion(ex);
		}
	}

	private void WriteAsync(XpsDocumentWriter docWriter, PrintTicket ticket)
	{
		if (!JobInitialize(docWriter))
		{
			return;
		}
		try
		{
			if (ticket == null)
			{
				_docWriter.WriteAsync(PrintableDocument.DocumentPaginator);
			}
			else
			{
				_docWriter.WriteAsync(PrintableDocument.DocumentPaginator, ticket);
			}
		}
		catch (Exception ex)
		{
			if (_docWriter != null)
			{
				JobFinalize(docWriter, new WritingCompletedEventArgs(cancelled: true, null, ex));
			}
			DebugTools.FailAssertion(ex);
		}
	}

	private void AttachWriteEventHandlers(XpsDocumentWriter docWriter)
	{
		docWriter.WritingCompleted += HandleWritingCompleted;
		docWriter.WritingCancelled += HandleWritingCancelled;
	}

	private void DetachWriteEventHandlers(XpsDocumentWriter docWriter)
	{
		docWriter.WritingCompleted -= HandleWritingCompleted;
		docWriter.WritingCancelled -= HandleWritingCancelled;
	}

	private XpsDocumentWriter GetXpsDocumentWriter(string filePath)
	{
		if (File.Exists(filePath))
		{
			try
			{
				using (new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite))
				{
				}
				File.Delete(filePath);
			}
			catch (FileNotFoundException)
			{
			}
			catch (IOException innerException)
			{
				throw new FileIsUsedByAnotherProcessException(innerException);
			}
		}
		_activeXpsDocument = new XpsDocument(filePath, FileAccess.ReadWrite);
		return XpsDocument.CreateXpsDocumentWriter(_activeXpsDocument);
	}

	private bool JobInitialize(XpsDocumentWriter docWriter)
	{
		if (DebugTools.AssertNotNull(docWriter, null).Failed)
		{
			return false;
		}
		DebugTools.DevAssert(_docWriter == null, null);
		_docWriter = docWriter;
		IsRunning = true;
		FireJobStarted();
		AttachWriteEventHandlers(docWriter);
		return true;
	}

	private void JobFinalize(XpsDocumentWriter docWriter, WritingCompletedEventArgs args)
	{
		DebugTools.DevAssert(docWriter == _docWriter, "This PrintJob was finished by a different document writer than was used to start it!");
		DetachWriteEventHandlers(docWriter);
		if (_activeXpsDocument != null)
		{
			_activeXpsDocument.Close();
			_activeXpsDocument = null;
		}
		_docWriter = null;
		IsRunning = false;
		FireJobCompleted(args);
	}

	private void HandleWritingCancelled(object sender, WritingCancelledEventArgs cancelledArgs)
	{
		HandleWritingCompleted(sender, new WritingCompletedEventArgs(cancelled: true, null, cancelledArgs.Error));
	}

	private void HandleWritingCompleted(object sender, WritingCompletedEventArgs args)
	{
		JobFinalize((XpsDocumentWriter)sender, args);
	}

	private void FireJobStarted()
	{
		if (JobStarted != null)
		{
			JobStarted(this, new WritingProgressChangedEventArgs(WritingProgressChangeLevel.FixedDocumentWritingProgress, 0, 0, null));
		}
	}

	private void FireJobCompleted(WritingCompletedEventArgs args)
	{
		if (JobCompleted != null)
		{
			JobCompleted(this, args);
		}
	}
}
