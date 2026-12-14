namespace Ptc.Undo;

public interface IUndoableCommand
{
	string Name { get; }

	bool Do();

	void Undo();

	void Redo();
}
