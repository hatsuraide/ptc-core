using System.Collections.Generic;
using System.Linq;
using Ptc.Undo;

namespace Ptc;

public class EnvironmentScope
{
	private static EnvironmentScope _currentInstance = new EnvironmentScope();

	private Stack<ActionItem> _actionItemsStack;

	public static bool IsCurrentlyInsideUndo => _currentInstance.Contains((ActionItem item) => CommandEventArgs.ActionTypeEnum.Undo == item.ActionType);

	public static bool IsCurrentlyInsideRedo => _currentInstance.Contains((ActionItem item) => CommandEventArgs.ActionTypeEnum.Redo == item.ActionType);

	public static bool IsCurrentlyInsideUndoOrRedo => _currentInstance.Contains((ActionItem item) => CommandEventArgs.ActionTypeEnum.Redo == item.ActionType || CommandEventArgs.ActionTypeEnum.Undo == item.ActionType);

	public bool Contains(DelegateFunction1<bool, ActionItem> predicate)
	{
		foreach (ActionItem item in _actionItemsStack)
		{
			if (predicate(item))
			{
				return true;
			}
		}
		return false;
	}

	private EnvironmentScope()
	{
		_actionItemsStack = new Stack<ActionItem>();
	}

	public static void RegisterWithCommandBuffer(CommandBuffer commandBuffer)
	{
		commandBuffer.BeforeCommand += _currentInstance.HandleBeforeCommand;
		commandBuffer.AfterCommand += _currentInstance.HandleAfterCommand;
	}

	public static void UnregisterWithCommandBuffer(CommandBuffer commandBuffer)
	{
		commandBuffer.BeforeCommand -= _currentInstance.HandleBeforeCommand;
		commandBuffer.AfterCommand -= _currentInstance.HandleAfterCommand;
		_currentInstance.ClearStaleCommands();
	}

	private void ClearStaleCommands()
	{
		List<ActionItem> list = _actionItemsStack.ToList();
		if (list.RemoveAll((ActionItem item) => !item.IsCommandAlive) > 0)
		{
			list.Reverse();
			_actionItemsStack = new Stack<ActionItem>(list);
			DebugTools.DevAssert(false, null);
		}
	}

	private void HandleBeforeCommand(object sender, CommandEventArgs e)
	{
		_actionItemsStack.Push(new ActionItem(e));
	}

	private void HandleAfterCommand(object sender, CommandEventArgs e)
	{
		DebugTools.DevAssert(_actionItemsStack.Peek().Command == e.Command, null);
		_actionItemsStack.Pop();
	}
}
