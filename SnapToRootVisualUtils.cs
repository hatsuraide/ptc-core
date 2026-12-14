using System.Windows;
using System.Windows.Media;
using Ptc;
using Ptc.Wpf;

public static class SnapToRootVisualUtils
{
	private static ScaleTransform _dpiScale;

	private static ScaleTransform DpiScale
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (_dpiScale == null)
			{
				Size val = ImageUtils.DpiScaleForApplication();
				_dpiScale = new ScaleTransform(val.Width, val.Height);
				((Freezable)_dpiScale).Freeze();
			}
			return _dpiScale;
		}
	}

	public static Visual GetSnappableRootVisual(Visual visual)
	{
		IAlignedRoot alignedRoot = ((DependencyObject)(object)visual).TryFindVisualAncestor<IAlignedRoot>();
		Visual result = null;
		if (alignedRoot != null)
		{
			result = alignedRoot.Visual;
		}
		else
		{
			PresentationSource presentationSource = PresentationSource.FromVisual(visual);
			if (presentationSource != null)
			{
				result = presentationSource.RootVisual;
			}
		}
		return result;
	}

	public static GeneralTransform GetTransformToRootVisual(Visual visual)
	{
		Visual snappableRootVisual = GetSnappableRootVisual(visual);
		if (!DebugTools.AssertNotNull(snappableRootVisual, null).Failed)
		{
			return visual.TransformToAncestor(snappableRootVisual);
		}
		return null;
	}

	public static GeneralTransform GetTransformToRootVisualConsideringDpi(Visual visual)
	{
		GeneralTransform transformToRootVisual = GetTransformToRootVisual(visual);
		if (transformToRootVisual != null)
		{
			return WpfUtils.GroupTransformsAsFrozen(transformToRootVisual, DpiScale);
		}
		return null;
	}
}
