using System.Windows.Input;

namespace Ptc.Services;

public class MouseFacade : IMouseFacade, IService
{
	public bool IsConnected { get; set; }

	public Cursor ShowWaitCursor()
	{
		return SetOverrideCursor(Cursors.Wait);
	}

	public void ClearOverrideCursor()
	{
		SetOverrideCursor(null);
	}

	public Cursor GetOverrideCursor()
	{
		return Mouse.OverrideCursor;
	}

	public Cursor SetOverrideCursor(Cursor cursor)
	{
		Cursor overrideCursor = Mouse.OverrideCursor;
		Mouse.OverrideCursor = cursor;
		return overrideCursor;
	}

	public bool SetCursor(Cursor cursor)
	{
		return Mouse.SetCursor(cursor);
	}
}
