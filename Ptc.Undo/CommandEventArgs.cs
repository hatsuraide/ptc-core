using System;

namespace Ptc.Undo;

public class CommandEventArgs : EventArgs
{
	public enum ActionTypeEnum
	{
		Do,
		Undo,
		Redo
	}

	protected readonly WeakReference _commandReference;

	protected readonly ActionTypeEnum _actionType;

	public bool IsCommandAlive => _commandReference.IsAlive;

	public IUndoableCommand Command
	{
		get
		{
			IUndoableCommand obj = _commandReference.Target as IUndoableCommand;
			DebugTools.DevAssert(obj != null, null);
			return obj;
		}
	}

	public ActionTypeEnum ActionType => _actionType;

	public CommandEventArgs(IUndoableCommand command, ActionTypeEnum actionType)
	{
		_commandReference = new WeakReference(command);
		_actionType = actionType;
	}
}
