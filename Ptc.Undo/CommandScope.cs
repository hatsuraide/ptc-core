using System;
using System.Collections.Generic;

namespace Ptc.Undo;

public class CommandScope : IDisposable
{
	private readonly CommandBuffer _parentBuffer;

	private readonly CommandBuffer _buffer;

	private readonly string _name;

	private bool _canUndoTreeOperations;

	private readonly CompoundCommand _targetCommand;

	private static readonly Stack<CommandScope> _scopeStack = new Stack<CommandScope>();

	public static bool RequireTreeOperationsInUndoScope = false;

	public static bool CanUndoTreeOperations
	{
		get
		{
			lock (_scopeStack)
			{
				if (CommandBuffer.CurrentInstance == null)
				{
					return false;
				}
				return _scopeStack.Count > 0 && _scopeStack.Peek()._canUndoTreeOperations;
			}
		}
	}

	public CommandScope(string name)
		: this(name, canUndoTreeOperations: false)
	{
	}

	public CommandScope(string name, bool canUndoTreeOperations)
	{
		_canUndoTreeOperations = canUndoTreeOperations;
		_parentBuffer = CommandBuffer.CurrentInstance;
		CommandBuffer.CurrentInstance = (_buffer = new CommandBuffer());
		_name = name;
		lock (_scopeStack)
		{
			_scopeStack.Push(this);
		}
	}

	public CommandScope(CompoundCommand targetCommand)
		: this(targetCommand, canUndoTreeOperations: false)
	{
	}

	public CommandScope(CompoundCommand targetCommand, bool canUndoTreeOperations)
		: this(targetCommand.Name, canUndoTreeOperations)
	{
		_targetCommand = targetCommand;
	}

	public void Dispose()
	{
		lock (_scopeStack)
		{
			DebugTools.DevAssert(CommandBuffer.CurrentInstance == _buffer, null);
			DebugTools.DevAssert(_scopeStack.Peek() == this, null);
			_scopeStack.Pop();
		}
		CommandBuffer.CurrentInstance = _parentBuffer;
		if (_parentBuffer == null)
		{
			return;
		}
		IUndoableCommand[] undoCommands = _buffer.GetUndoCommands();
		if (undoCommands.Length != 0)
		{
			if (_targetCommand != null)
			{
				_targetCommand.Clear();
				_targetCommand.Name = _name;
				_targetCommand.AddRange(undoCommands);
			}
			else if (undoCommands.Length == 1)
			{
				_parentBuffer.PushCommand(undoCommands[0]);
			}
			else
			{
				_parentBuffer.PushCommand(new CompoundCommand(_name, undoCommands));
			}
		}
	}
}
