using System;
using System.Drawing;
using System.Windows;
using Point = System.Windows.Point;
using System.Windows.Forms;
using System.Windows.Media;

namespace Ptc.Wpf;

public class WindowLocatedRelativelyToPositionProvider : Window
{
	private struct DpiFactors(double dpiFactorX, double dpiFactorY)
	{
		public readonly double DpiFactorX = dpiFactorX;

		public readonly double DpiFactorY = dpiFactorY;
	}

	internal enum ItemQuarterLocationInOwnerWindow
	{
		TopLeft,
		TopRight,
		BottomRight,
		BottomLeft
	}

	protected IPositionProvider PositionProvider { get; set; }

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (sizeInfo.PreviousSize == default(System.Windows.Size))
		{
			SetWindowLocation();
		}
		base.OnRenderSizeChanged(sizeInfo);
	}

	private void SetWindowLocation()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (PositionProvider.IsVisible)
			{
				Point popupLocation = GetPopupLocation();
				Left = popupLocation.X;
				Top = popupLocation.Y;
			}
			else
			{
				DebugTools.DevAssert(false, "positionProvider is not visible in the application.");
			}
		}
		catch (Exception ex)
		{
			DebugTools.DevAssert(false, "The following exception has been thrown when trying to set the window location:\n" + ex.Message);
		}
	}

	private ItemQuarterLocationInOwnerWindow GetPositionProviderQuarterPosition(Point positionProviderRelativePointFromOwner)
	{
		bool flag = positionProviderRelativePointFromOwner.Y <= Owner.ActualHeight / 2.0;
		bool flag2 = positionProviderRelativePointFromOwner.X <= Owner.ActualWidth / 2.0;
		if (!flag)
		{
			if (!flag2)
			{
				return ItemQuarterLocationInOwnerWindow.BottomRight;
			}
			return ItemQuarterLocationInOwnerWindow.BottomLeft;
		}
		if (!flag2)
		{
			return ItemQuarterLocationInOwnerWindow.TopRight;
		}
		return ItemQuarterLocationInOwnerWindow.TopLeft;
	}

	private Point GetPopupLocation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Rect positionProviderScreenBounds = GetPositionProviderScreenBounds();
		Point positionProviderRelativePointFromOwner = PositionProvider.TranslatePoint(new Point(0.0, 0.0), Owner);
		ItemQuarterLocationInOwnerWindow positionProviderQuarterPosition = GetPositionProviderQuarterPosition(positionProviderRelativePointFromOwner);
		bool popupLocationAndVisibility = GetPopupLocationAndVisibility(positionProviderScreenBounds, positionProviderQuarterPosition, out var popupLocationPoint);
		if (!popupLocationAndVisibility)
		{
			Point val = new Point(popupLocationPoint.X, popupLocationPoint.Y);
			int length = Enum.GetValues(typeof(ItemQuarterLocationInOwnerWindow)).Length;
			int num = (int)positionProviderQuarterPosition;
			int num2 = (num + 1) % length;
			while (!popupLocationAndVisibility && num2 != num)
			{
				EnumHelper.TryParse<ItemQuarterLocationInOwnerWindow>(num2, out var enumValue);
				popupLocationAndVisibility = GetPopupLocationAndVisibility(positionProviderScreenBounds, enumValue, out popupLocationPoint);
				num2 = (num2 + 1) % length;
			}
			if (!popupLocationAndVisibility)
			{
				popupLocationPoint = val;
				return popupLocationPoint;
			}
		}
		return popupLocationPoint;
	}

	private Rect GetPositionProviderScreenBounds()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		DpiFactors dpiFactor = GetDpiFactor();
		Rect val = new Rect(PositionProvider.PointToScreen(new Point(0.0, 0.0)), PositionProvider.PointToScreen(new Point(PositionProvider.ActualWidth, PositionProvider.ActualHeight)));
		return new Rect(val.X / dpiFactor.DpiFactorX, val.Y / dpiFactor.DpiFactorY, val.Width / dpiFactor.DpiFactorX, val.Height / dpiFactor.DpiFactorY);
	}

	private bool GetPopupLocationAndVisibility(Rect positionProviderAbsoluteScreenBounds, ItemQuarterLocationInOwnerWindow quarterLocation, out Point popupLocationPoint)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		switch (quarterLocation)
		{
		case ItemQuarterLocationInOwnerWindow.TopLeft:
			popupLocationPoint = positionProviderAbsoluteScreenBounds.BottomRight;
			break;
		case ItemQuarterLocationInOwnerWindow.TopRight:
			popupLocationPoint = positionProviderAbsoluteScreenBounds.BottomLeft - new Vector(ActualWidth, 0.0);
			break;
		case ItemQuarterLocationInOwnerWindow.BottomLeft:
			popupLocationPoint = positionProviderAbsoluteScreenBounds.TopRight - new Vector(0.0, ActualHeight);
			break;
		case ItemQuarterLocationInOwnerWindow.BottomRight:
			popupLocationPoint = positionProviderAbsoluteScreenBounds.TopLeft - new Vector(ActualWidth, ActualHeight);
			break;
		default:
			throw new ArgumentOutOfRangeException("quarterLocation");
		}
		return IsPopUpWindowWillFullyShowOnScreen(popupLocationPoint);
	}

	private bool IsPopUpWindowWillFullyShowOnScreen(Point popupLocationPoint)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DpiFactors dpiFactor = GetDpiFactor();
			popupLocationPoint = new Point(popupLocationPoint.X * dpiFactor.DpiFactorX, popupLocationPoint.Y * dpiFactor.DpiFactorY);
			System.Drawing.Point point = new System.Drawing.Point(Convert.ToInt32(popupLocationPoint.X), Convert.ToInt32(popupLocationPoint.Y));
			return Screen.FromPoint(point).WorkingArea.Contains(new System.Drawing.Rectangle(point, new System.Drawing.Size(Convert.ToInt32(ActualWidth * dpiFactor.DpiFactorX), Convert.ToInt32(ActualHeight * dpiFactor.DpiFactorY))));
		}
		catch (Exception ex)
		{
			DebugTools.DevAssert(false, "Problem with using Windows Forms API usage: " + ex.Message);
			return false;
		}
	}

	private DpiFactors GetDpiFactor()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Matrix transformToDevice = PresentationSource.FromVisual(Owner).CompositionTarget.TransformToDevice;
		double m = transformToDevice.M11;
		double m2 = transformToDevice.M22;
		return new DpiFactors(m, m2);
	}
}
