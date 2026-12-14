using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Documents;
using Ptc.Undo;
using Ptc.Wpf;

namespace Ptc.Core;

public class SynchFontSizeOnScriptRunsWrapperCmd : IUndoableCommandWithSideEffects, IUndoableCommand
{
	private readonly double _newFntSize;

	private readonly (int offset, LogicalDirection direction) _rangeStart;

	private readonly (int offset, LogicalDirection direction) _rangeEnd;

	private readonly FlowDocument _document;

	private readonly CompoundCommand _nestedCommand;

	private readonly Delegate0 _internalCmdDelegate;

	private Dictionary<int, double> _dicScriptElementsSzs;

	public string Name { get; }

	public static SynchFontSizeOnScriptRunsWrapperCmd CreateSynchFontSizeOnScriptRunsWrapperCmd(System.Windows.Documents.TextRange range, double newFontSize, Delegate0 internalCmdDelegate, string name)
	{
		SynchFontSizeOnScriptRunsWrapperCmd synchFontSizeOnScriptRunsWrapperCmd = null;
		if (range.Start.DocumentStart.Parent is FlowDocument flowDocument && flowDocument.Parent is ITextFormatOwner)
		{
			synchFontSizeOnScriptRunsWrapperCmd = new SynchFontSizeOnScriptRunsWrapperCmd(range, newFontSize, flowDocument, internalCmdDelegate, name);
		}
		if (synchFontSizeOnScriptRunsWrapperCmd == null)
		{
			DebugTools.FailAssertion(null, Array.Empty<object>());
		}
		return synchFontSizeOnScriptRunsWrapperCmd;
	}

	private SynchFontSizeOnScriptRunsWrapperCmd(System.Windows.Documents.TextRange range, double newFontSize, FlowDocument ownerDocument, Delegate0 internalCmdDelegate, string name)
	{
		_newFntSize = newFontSize;
		_dicScriptElementsSzs = range.EnumerateInlinesInRange<Run>().OfType<ICustomFontSizeOwner>().ToDictionary((ICustomFontSizeOwner run) => run.GetHashCode(), (ICustomFontSizeOwner run) => run.FontSizeForReport);
		_document = ownerDocument;
		_rangeStart = (offset: _document.ContentStart.GetOffsetToPosition(range.Start), direction: range.Start.LogicalDirection);
		_rangeEnd = (offset: _document.ContentEnd.GetOffsetToPosition(range.End), direction: range.End.LogicalDirection);
		_nestedCommand = new CompoundCommand();
		_internalCmdDelegate = internalCmdDelegate;
		Name = name;
	}

	private System.Windows.Documents.TextRange GetRange()
	{
		return new System.Windows.Documents.TextRange(_document.ContentStart.GetPositionAtOffset(_rangeStart.offset, _rangeStart.direction), _document.ContentEnd.GetPositionAtOffset(_rangeEnd.offset, _rangeEnd.direction));
	}

	private System.Windows.Documents.TextRange GetExtendedRange()
	{
		TextPointer textPointer = _document.ContentStart.GetPositionAtOffset(_rangeStart.offset, _rangeStart.direction);
		TextPointer textPointer2 = _document.ContentEnd.GetPositionAtOffset(_rangeEnd.offset, _rangeEnd.direction);
		if (textPointer?.GetAdjacentElement(LogicalDirection.Backward) is Run run)
		{
			textPointer = run.ContentEnd;
		}
		if (textPointer2?.GetAdjacentElement(LogicalDirection.Forward) is Run run2)
		{
			textPointer2 = run2.ContentStart;
		}
		return new System.Windows.Documents.TextRange(textPointer, textPointer2);
	}

	public bool Do()
	{
		using (new CommandScope(_nestedCommand))
		{
			_internalCmdDelegate();
		}
		return _nestedCommand.Count >= 1;
	}

	public void Undo()
	{
		List<ICustomFontSizeOwner> items = GetExtendedRange().EnumerateInlinesInRange<Run>().OfType<ICustomFontSizeOwner>().ToList();
		items.Each((ICustomFontSizeOwner scriptElement) =>
		{
			if (_dicScriptElementsSzs.TryGetValue(scriptElement.GetHashCode(), out var value))
			{
				scriptElement.FontSizeToRestore = value;
			}
		});
		_nestedCommand.Undo();
		items.Each((ICustomFontSizeOwner scriptElement) =>
		{
			scriptElement.FontSizeToRestore = null;
		});
	}

	public void Redo()
	{
		List<ICustomFontSizeOwner> items = GetRange().EnumerateInlinesInRange<Run>().OfType<ICustomFontSizeOwner>().ToList();
		items.Each((ICustomFontSizeOwner scriptElement) =>
		{
			scriptElement.FontSizeToRestore = _newFntSize;
		});
		_nestedCommand.Redo();
		items.Each((ICustomFontSizeOwner scriptElement) =>
		{
			scriptElement.FontSizeToRestore = null;
		});
	}
}
