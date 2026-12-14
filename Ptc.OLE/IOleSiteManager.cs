using System;
using System.Collections.Generic;
using System.Windows;

namespace Ptc.OLE;

public interface IOleSiteManager : IDisposable
{
	bool IsOutOfPlaceActive { get; }

	bool IsRunning { get; }

	string ProgId { get; }

	bool SiteCreated { get; }

	event Action Saved;

	event Action Shown;

	event Action Hidden;

	event Action ViewChanged;

	event Action Closed;

	event Action DataChanged;

	event Action EditingStarted;

	event Action EditingEnded;

	bool CreateSiteFromProgID(string progID, string oleContainerPath);

	bool CreateSiteFromFile(string filePath, bool link, string oleContainerPath);

	bool SetExtent(int width, int height);

	void GetExtent(out int width, out int height);

	bool Save(string filename, string[] excludeElementsNames);

	bool Load(string filename, Dictionary<Guid, Guid> guidsConversionDict);

	bool UpdateStorage();

	bool ActivateOutOfPlace();

	bool ActivateInPlace();

	bool ActivatePrimary();

	void Deactivate();

	nint CreateHBitmap(Int32Rect newRect, nint hwndPtr);

	void SetHostNames(string appName, string objName);

	OleResult Run();

	object GetOleObject(bool forceRun);

	bool CreateSiteWithDialog(nint winHandle, string title, string oleContainerPath, out bool isNew, out bool isLink, out bool isCanceled);

	OleResult UpdateLink();

	void SetOleContainerPath(string containerPath);
}
