using System;
using System.Collections.Generic;

namespace Ptc.Undo;

public class CommandBuffer
{
	private class MasterCommand : CompoundCommand
	{
		private readonly IUndoableCommand _top;

		public IUndoableCommand Top => _top;

		public MasterCommand(IUndoableCommand top)
		{
			Name = top.Name;
			_top = top;
		}

		public override bool Do()
		{
			throw new InvalidOperationException("Do method should never be called on a MasterCommand.");
		}

		public override void Undo()
		{
			base.UndoSideEffects();
			_top.Undo();
		}

		public override void Redo()
		{
			_top.Redo();
			base.RedoSideEffects();
		}

		public override void UndoSideEffects()
		{
			base.UndoSideEffects();
			if (Top is IUndoableCommandWithSideEffects)
			{
				Top.Undo();
			}
			else if (Top is CompoundCommand)
			{
				(Top as CompoundCommand).UndoSideEffects();
			}
		}

		public override void RedoSideEffects()
		{
			base.RedoSideEffects();
			if (Top is IUndoableCommandWithSideEffects)
			{
				Top.Redo();
			}
			else if (Top is CompoundCommand)
			{
				(Top as CompoundCommand).RedoSideEffects();
			}
		}

		public MasterCommand Clone()
		{
			MasterCommand masterCommand = new MasterCommand(_top);
			masterCommand.AddRange(this);
			return masterCommand;
		}
	}

	private static CommandBuffer _currentInstance;

	private static CommandBuffer _defaultBuffer;

	private static Dictionary<object, CommandBuffer> _instances;

	private readonly Stack<IUndoableCommand> _undoStack = new Stack<IUndoableCommand>();

	private readonly Stack<IUndoableCommand> _redoStack = new Stack<IUndoableCommand>();

	public static bool CanRedo
	{
		get
		{
			if (_currentInstance != null)
			{
				return _currentInstance._redoStack.Count > 0;
			}
			return false;
		}
	}

	public static bool CanUndo
	{
		get
		{
			if (_currentInstance != null)
			{
				return _currentInstance._undoStack.Count > 0;
			}
			return false;
		}
	}

	public static CommandBuffer CurrentInstance
	{
		get
		{
			return _currentInstance;
		}
		set
		{
			_currentInstance = value;
		}
	}

	private static IUndoableCommand NextUndoCommand
	{
		get
		{
			if (_currentInstance._undoStack.Count <= 0)
			{
				return null;
			}
			return _currentInstance._undoStack.Peek();
		}
	}

	private static IUndoableCommand NextRedoCommand
	{
		get
		{
			if (_currentInstance._redoStack.Count <= 0)
			{
				return null;
			}
			return _currentInstance._redoStack.Peek();
		}
	}

	public static int UndoStackDepth => _currentInstance._undoStack.Count;

	public event EventHandler<CommandEventArgs> BeforeCommand;

	public event EventHandler<CommandEventArgs> AfterCommand;

	static CommandBuffer()
	{
		_instances = new Dictionary<object, CommandBuffer>(1);
		Reset();
	}

	public static void Reset()
	{
		_instances.Clear();
		CurrentInstance = (_defaultBuffer = new CommandBuffer());
	}

	public static CommandBuffer SwitchBuffer(object key)
	{
		if (_currentInstance != _defaultBuffer && !_instances.ContainsValue(_currentInstance))
		{
			DebugTools.FailAssertion("Old instance is missing");
		}
		else if (!_instances.ContainsKey(key))
		{
			DebugTools.FailAssertion("New instance is missing");
		}
		else
		{
			CurrentInstance = _instances[key];
		}
		return CurrentInstance;
	}

	public static CommandBuffer CreateBufferForKey(object key)
	{
		if (_instances.ContainsKey(key))
		{
			DebugTools.DevAssert(false, null);
			return _instances[key];
		}
		CommandBuffer commandBuffer = new CommandBuffer();
		_instances[key] = commandBuffer;
		EnvironmentScope.RegisterWithCommandBuffer(commandBuffer);
		return commandBuffer;
	}

	public static void RemoveBufferForKey(object key)
	{
		if (_instances.TryGetValue(key, out var value))
		{
			if (value.Equals(_currentInstance))
			{
				_currentInstance = _defaultBuffer;
			}
			_instances.Remove(key);
			EnvironmentScope.UnregisterWithCommandBuffer(value);
		}
		else
		{
			DebugTools.DevAssert(false, null);
		}
	}

	public static void Clear()
	{
		_currentInstance._redoStack.Clear();
		_currentInstance._undoStack.Clear();
	}

	public static bool Execute(IUndoableCommand command, CompoundCommand attachToCommand = null)
	{
		bool flag = false;
		bool flag2 = attachToCommand != null;
		CommandEventArgs args = new CommandEventArgs(command, CommandEventArgs.ActionTypeEnum.Do);
		FireCommandEvent(_currentInstance.BeforeCommand, args);
		ICollectableCommand collectableCommand = command as ICollectableCommand;
		if (!flag2 && collectableCommand != null && GetTopCommand(NextUndoCommand) is ICollectableCommand collectableCommand2 && collectableCommand2.CollectNewCommand(collectableCommand))
		{
			flag = true;
		}
		if (!flag)
		{
			CompoundCommand compoundCommand = SafeDo(command);
			flag = compoundCommand != null;
			if (flag)
			{
				if (!flag2)
				{
					CurrentInstance.PushCommand(compoundCommand);
				}
				else
				{
					attachToCommand.Add(compoundCommand);
				}
			}
		}
		FireCommandEvent(_currentInstance.AfterCommand, args);
		return flag;
	}

	public static bool Execute(string name, DelegateFunction0<bool> doMethod, Delegate0 undoMethod)
	{
		return Execute(new UndoableCommand(name, doMethod, undoMethod));
	}

	public static bool Execute(string name, DelegateFunction0<bool> doMethod, Delegate0 undoMethod, Delegate0 redoMethod)
	{
		return Execute(new UndoableCommand(name, doMethod, undoMethod, redoMethod));
	}

	public static bool ExecuteAndAttach(IUndoableCommand command)
	{
		CompoundCommand compoundCommand = NextUndoCommand as CompoundCommand;
		return Execute(command, EnvironmentScope.IsCurrentlyInsideUndoOrRedo ? null : compoundCommand);
	}

	private static void FireCommandEvent(EventHandler<CommandEventArgs> ev, CommandEventArgs args)
	{
		ev?.Invoke(_currentInstance, args);
	}

	private static CompoundCommand SafeDo(IUndoableCommand command)
	{
		MasterCommand masterCommand = new MasterCommand(command);
		bool flag;
		using (new CommandScope(masterCommand))
		{
			flag = command.Do();
		}
		if (!flag)
		{
			masterCommand.UndoSideEffects();
		}
		if (!flag)
		{
			return null;
		}
		return masterCommand;
	}

	private static IUndoableCommand GetTopCommand(IUndoableCommand cmd)
	{
		if (!(cmd is MasterCommand masterCommand))
		{
			return cmd;
		}
		return masterCommand.Top;
	}

	public static void Redo()
	{
		if (CanRedo)
		{
			IUndoableCommand undoableCommand = _currentInstance._redoStack.Pop();
			CommandEventArgs args = new CommandEventArgs(undoableCommand, CommandEventArgs.ActionTypeEnum.Redo);
			FireCommandEvent(_currentInstance.BeforeCommand, args);
			CompoundCommand compoundCommand = new MasterCommand(undoableCommand);
			using (new CommandScope(compoundCommand))
			{
				undoableCommand.Redo();
			}
			_currentInstance._undoStack.Push(compoundCommand);
			FireCommandEvent(_currentInstance.AfterCommand, args);
		}
	}

	public static void RemoveTopUndo()
	{
		if (_currentInstance != null && _currentInstance._undoStack.Count != 0)
		{
			_currentInstance._undoStack.Pop();
		}
	}

	public static void Undo()
	{
		if (!CanUndo)
		{
			return;
		}
		IUndoableCommand undoableCommand = _currentInstance._undoStack.Pop();
		CommandEventArgs args = new CommandEventArgs(undoableCommand, CommandEventArgs.ActionTypeEnum.Undo);
		FireCommandEvent(_currentInstance.BeforeCommand, args);
		CompoundCommand targetCommand = new CompoundCommand();
		try
		{
			using (new CommandScope(targetCommand))
			{
				undoableCommand.Undo();
			}
		}
		finally
		{
			_currentInstance._redoStack.Push(undoableCommand);
			FireCommandEvent(_currentInstance.AfterCommand, args);
		}
	}

	public IUndoableCommand[] GetUndoCommands()
	{
		IUndoableCommand[] array = _undoStack.ToArray();
		Array.Reverse(array);
		return array;
	}

	public IUndoableCommand[] GetRedoCommands()
	{
		IUndoableCommand[] array = _redoStack.ToArray();
		Array.Reverse(array);
		return array;
	}

	public void PushCommand(IUndoableCommand command)
	{
		_currentInstance._redoStack.Clear();
		_currentInstance._undoStack.Push(command);
	}
}
