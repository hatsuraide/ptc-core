using System.Windows.Input;

namespace Ptc.Services;

public interface IMouseFacade : IService
{
	Cursor ShowWaitCursor();

	void ClearOverrideCursor();

	Cursor GetOverrideCursor();

	Cursor SetOverrideCursor(Cursor cursor);

	bool SetCursor(Cursor cursor);
}
