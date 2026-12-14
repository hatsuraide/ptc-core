namespace Ptc.Undo;

public interface ICollectableCommand : IUndoableCommand
{
	bool CollectNewCommand(ICollectableCommand nextCommand);
}
