using System.Diagnostics;

namespace Ptc.Undo;

public class UndoableCommandWithSideEffects : UndoableCommand, IUndoableCommandWithSideEffects, IUndoableCommand
{
	[DebuggerStepThrough]
	public UndoableCommandWithSideEffects(string name, DelegateFunction0<bool> doMethod, Delegate0 undoMethod)
		: base(name, doMethod, undoMethod)
	{
	}

	[DebuggerStepThrough]
	public UndoableCommandWithSideEffects(string name, DelegateFunction0<bool> doMethod, Delegate0 undoMethod, Delegate0 redoMethod)
		: base(name, doMethod, undoMethod, redoMethod)
	{
	}
}
