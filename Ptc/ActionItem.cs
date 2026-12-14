using Ptc.Undo;

namespace Ptc;

public class ActionItem : CommandEventArgs
{
	public ActionItem(CommandEventArgs commandEventArgs)
		: base(commandEventArgs.Command, commandEventArgs.ActionType)
	{
	}

	public ActionItem(IUndoableCommand command, ActionTypeEnum actionType)
		: base(command, actionType)
	{
	}
}
