using System.Diagnostics;

namespace Ptc.Undo;

public class UndoableCommand : IUndoableCommand
{
	private DelegateFunction0<bool> _do;

	private Delegate0 _undo;

	private Delegate0 _redo;

	private string _name;

	public string Name
	{
		[DebuggerStepThrough]
		get
		{
			return _name;
		}
	}

	[DebuggerStepThrough]
	public UndoableCommand(string name, DelegateFunction0<bool> doMethod, Delegate0 undoMethod, Delegate0 redoMethod)
	{
		_name = name;
		_do = doMethod;
		_undo = undoMethod;
		_redo = redoMethod;
	}

	[DebuggerStepThrough]
	public UndoableCommand(string name, DelegateFunction0<bool> doMethod, Delegate0 undoMethod)
		: this(name, doMethod, undoMethod, () =>
		{
			doMethod();
		})
	{
	}

	[DebuggerStepThrough]
	public virtual bool Do()
	{
		return _do();
	}

	[DebuggerStepThrough]
	public virtual void Undo()
	{
		_undo();
	}

	[DebuggerStepThrough]
	public virtual void Redo()
	{
		_redo();
	}
}
