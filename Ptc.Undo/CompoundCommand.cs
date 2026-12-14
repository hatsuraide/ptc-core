using System.Collections.Generic;

namespace Ptc.Undo;

public class CompoundCommand : List<IUndoableCommand>, IUndoableCommand
{
	private string _name;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public CompoundCommand(string name, IEnumerable<IUndoableCommand> subCommands)
		: base(subCommands)
	{
		_name = name;
	}

	public CompoundCommand()
	{
		_name = string.Empty;
	}

	public virtual bool Do()
	{
		for (int i = 0; i < Count; i++)
		{
			if (!base[i].Do())
			{
				for (int num = i - 1; num >= 0; num--)
				{
					base[num].Undo();
				}
				return false;
			}
		}
		return true;
	}

	public virtual void Undo()
	{
		for (int num = Count - 1; num >= 0; num--)
		{
			base[num].Undo();
		}
	}

	public virtual void UndoSideEffects()
	{
		for (int num = Count - 1; num >= 0; num--)
		{
			IUndoableCommand undoableCommand = base[num];
			if (undoableCommand is IUndoableCommandWithSideEffects)
			{
				undoableCommand.Undo();
			}
			else if (undoableCommand is CompoundCommand)
			{
				(undoableCommand as CompoundCommand).UndoSideEffects();
			}
		}
	}

	public virtual void RedoSideEffects()
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			IUndoableCommand current = enumerator.Current;
			if (current is IUndoableCommandWithSideEffects)
			{
				current.Redo();
			}
			else if (current is CompoundCommand)
			{
				(current as CompoundCommand).RedoSideEffects();
			}
		}
	}

	public virtual void Redo()
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Redo();
		}
	}

	public override string ToString()
	{
		return $"CompoundCommand Name: {Name}";
	}
}
