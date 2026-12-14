#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Security;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MindTouch.IO;
using Ptc.Core;
using Ptc.IO;
using Ptc.Xml;

namespace Ptc.Wpf;

public class ImageUtils
{
	public static class BitmapFormats
	{
		public const string Gif = "gif";

		public const string Jpg = "jpg";

		public const string Jpeg = "jpeg";

		public const string Tiff = "tiff";

		public const string Tif = "tif";

		public const string Wdp = "wdp";

		public const string Bmp = "bmp";

		public const string Png = "png";
	}

	public string ImageExtension;

	static ImageUtils()
	{
	}

	public static List<Visual> GetAncestors(DependencyObject obj)
	{
		List<Visual> list = new List<Visual>();
		while (true)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(obj);
			if (parent == null)
			{
				break;
			}
			list.Add((Visual)(object)obj);
			obj = parent;
		}
		return list;
	}

	public static Visual GetRoot(DependencyObject obj)
	{
		while (true)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(obj);
			if (parent == null)
			{
				break;
			}
			obj = parent;
		}
		return obj as Visual;
	}

	public static AdornerDecorator GetAdornerDecoratorAncestor(DependencyObject obj)
	{
		while (obj != null && !(obj is AdornerDecorator))
		{
			obj = VisualTreeHelper.GetParent(obj);
		}
		return obj as AdornerDecorator;
	}

	public static void SavePngFromElementUsingScreenDpi(FrameworkElement element, Stream outStream, Visual rootVisual = null)
	{
		BitmapSource bitmapSource = CreateBitmapFromElementUsingScreenDpi(element, rootVisual);
		if (bitmapSource != null)
		{
			EncodePngImage(bitmapSource, outStream);
		}
	}

	public static BitmapSource CreateBitmapFromElementUsingScreenDpi(FrameworkElement element, Visual rootVisual = null, Rect? bounds = null)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (element == null)
		{
			return null;
		}
		if (element.ActualWidth <= 0.0 || element.ActualHeight <= 0.0)
		{
			return null;
		}
		AdornerDecorator adornerDecoratorAncestor = GetAdornerDecoratorAncestor((DependencyObject)(object)element);
		DebugTools.AssertNotNull(adornerDecoratorAncestor, null);
		Size screenDpiForApplication = GetScreenDpiForApplication();
		return CreateBitmapFromElement(element, screenDpiForApplication.Width, screenDpiForApplication.Height, adornerDecoratorAncestor, rootVisual, bounds);
	}

	public static Size GetScreenDpiForApplication()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Size val = DpiScaleForApplication();
		return new Size(val.Width * 96.0, val.Height * 96.0);
	}

	public static BitmapSource CreatePngFromElement(FrameworkElement element)
	{
		ChunkedMemoryStream chunkedMemoryStream = new ChunkedMemoryStream();
		SavePngFromElementUsingScreenDpi(element, chunkedMemoryStream);
		return BitmapFrame.Create(chunkedMemoryStream);
	}

	[Conditional("DEBUG")]
	private static void DumpBounds(UIElement element, UIElement ancestor = null, string prefix = "")
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Rect val = VisualTreeHelper.GetDescendantBounds(element);
			if (ancestor != null)
			{
				val = element.TransformToAncestor(ancestor).TransformBounds(val);
			}
			string[] array = new string[7]
			{
				prefix,
				((object)element).GetType().Name,
				": {",
				null,
				null,
				null,
				null
			};
			Rect val2 = val;
			array[3] = ((object)val2/*cast due to constrained. prefix*/).ToString();
			array[4] = "}, {";
			array[5] = ((object)element.RenderSize/*cast due to constrained. prefix*/).ToString();
			array[6] = "}";
			Trace.WriteLine(string.Concat(array));
			VisualTreeHelper.GetChildrenCount((DependencyObject)(object)element).Times((int i) =>
			{
			});
		}
		catch (Exception ex)
		{
			Trace.WriteLine(prefix + ((object)element).GetType().Name + ": " + ex);
		}
	}

	private static BitmapSource CreateBitmapFromElement(FrameworkElement element, double dpiX, double dpiY, AdornerDecorator decoratorAncestor, Visual rootVisual, Rect? bounds)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Rect val = bounds ?? VisualTreeHelper.GetDescendantBounds(element);
		if (element.Clip != null)
		{
			val.Intersect(element.Clip.Bounds);
		}
		UIElement uIElement;
		Rect val3;
		if (decoratorAncestor != null)
		{
			Rect val2 = element.TransformToAncestor(decoratorAncestor).TransformBounds(val);
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(element);
			if (adornerLayer != null && adornerLayer.IsDescendantOf((DependencyObject)(object)decoratorAncestor))
			{
				Adorner[] adorners = adornerLayer.GetAdorners(element);
				if (adorners != null)
				{
					Adorner[] array = adorners;
					foreach (Adorner obj in array)
					{
						Rect descendantBounds = VisualTreeHelper.GetDescendantBounds(obj);
						descendantBounds = obj.TransformToAncestor(decoratorAncestor).TransformBounds(descendantBounds);
						val2.Union(descendantBounds);
					}
				}
			}
			if (decoratorAncestor.Clip != null)
			{
				val2.Intersect(decoratorAncestor.Clip.Bounds);
			}
			uIElement = decoratorAncestor;
			val3 = val2;
		}
		else
		{
			uIElement = element;
			val3 = val;
		}
		UIElement uIElement2 = ((DependencyObject)(object)uIElement).TryFindVisualAncestor<UIElement>();
		Rect box = ((uIElement2 == null) ? val3 : uIElement.TransformToAncestor(uIElement2).TransformBounds(val3));
		UIElement visual = uIElement;
		bool coerceBoxPoints = element is IMaybeHasPointThatSnapsToPixel && (element as IMaybeHasPointThatSnapsToPixel).HasPointThatSnapsToPixel();
		GeneralTransform transformToRoot;
		if (rootVisual == null)
		{
			transformToRoot = null;
		}
		else
		{
			transformToRoot = ((uIElement2 == null) ? uIElement.TransformToAncestor(rootVisual) : uIElement2.TransformToAncestor(rootVisual));
		}
		return CreateBitmapFromVisual(dpiX, dpiY, box, visual, coerceBoxPoints, transformToRoot);
	}

	public static Size GetArchitectureIndependentSize(BitmapSource bitmapSource)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		return new Size((double)bitmapSource.PixelWidth * 96.0 / bitmapSource.DpiX, (double)bitmapSource.PixelHeight * 96.0 / bitmapSource.DpiY);
	}

	public static BitmapSource CreateBitmapFromVisual(double dpiX, double dpiY, Rect box, Visual visual)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return CreateBitmapFromVisual(dpiX, dpiY, box, visual, coerceBoxPoints: false, null);
	}

	[HandleProcessCorruptedStateExceptions]
	[SecurityCritical]
	private static BitmapSource CreateBitmapFromVisual(double dpiX, double dpiY, Rect box, Visual visual, bool coerceBoxPoints, GeneralTransform transformToRoot)
	{
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Size? val = null;
			GeneralTransform generalTransform = transformToRoot?.Inverse;
			if (transformToRoot != null && DebugTools.AssertNotNull(transformToRoot.Inverse, null).Passed)
			{
				box = transformToRoot.TransformBounds(box);
			}
			Size size;
			if (coerceBoxPoints)
			{
				Point val2 = box.TopLeft;
				int x = (val2.X * dpiX / 96.0).IntFloor();
				val2 = box.TopLeft;
				Point point = new Point(x, (val2.Y * dpiY / 96.0).IntFloor());
				val2 = box.BottomRight;
				int x2 = (val2.X * dpiX / 96.0).IntCeiling();
				val2 = box.BottomRight;
				Point point2 = new Point(x2, (val2.Y * dpiY / 96.0).IntCeiling());
				size = new Size(point2.X - point.X, point2.Y - point.Y);
				Point val3 = new Point((double)point.X * 96.0 / dpiX, (double)point.Y * 96.0 / dpiY);
				Point val4 = new Point((double)point2.X * 96.0 / dpiX, (double)point2.Y * 96.0 / dpiY);
				box = new Rect(val3, val4);
				if (DebugTools.IsDebug && transformToRoot == null)
				{
					GeneralTransform transformToRootVisual = SnapToRootVisualUtils.GetTransformToRootVisual(visual);
					if (DebugTools.AssertNotNull(transformToRootVisual, null).Passed)
					{
						Rect val5 = transformToRootVisual.TransformBounds(box);
						val2 = val5.TopLeft;
						double num = val2.X * dpiX / 96.0;
						val2 = val5.TopLeft;
						Point val6 = new Point(num, val2.Y * dpiY / 96.0);
						DebugTools.DevAssert(val6.X.Equals(val6.X.Round()), null);
						DebugTools.DevAssert(val6.Y.Equals(val6.Y.Round()), null);
						DebugTools.DevAssert(box.Size == val5.Size, null);
					}
				}
			}
			else
			{
				size = new Size((box.Width * dpiX / 96.0).IntCeiling(1E-05), (box.Height * dpiX / 96.0).IntCeiling(1E-05));
				box = new Rect(box.TopLeft, new Size((double)size.Width * 96.0 / dpiX, (double)size.Height * 96.0 / dpiY));
			}
			if (generalTransform != null)
			{
				val = box.Size;
				box = generalTransform.TransformBounds(box);
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size.Width, (int)size.Height, dpiX, dpiY, PixelFormats.Pbgra32);
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				VisualBrush brush = CreateVisualBrush(visual, box, val.HasValue);
				drawingContext.DrawRectangle(brush, null, new Rect(val ?? box.Size));
			}
			renderTargetBitmap.Render(drawingVisual);
			((Freezable)renderTargetBitmap).Freeze();
			return renderTargetBitmap;
		}
		catch (Exception ex)
		{
			Type type = ((visual is AdornerDecorator) ? ((object)(visual as AdornerDecorator).Child).GetType() : ((object)visual).GetType());
			DebugTools.FailAssertionDoNotThrow("{0}(0x{1:x8}){2}{3}", type.Name, ((object)visual).GetHashCode(), Environment.NewLine, ex);
			throw;
		}
	}

	public static VisualBrush CreateVisualBrush(Visual visual, Rect box, bool stretch = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new VisualBrush(visual)
		{
			ViewboxUnits = BrushMappingMode.Absolute,
			Stretch = (stretch ? Stretch.Uniform : Stretch.None),
			Viewbox = box
		};
	}

	private static Uri CopyStreamToTempFile(Stream source)
	{
		string tempFileName = Path.GetTempFileName();
		using (FileStream target = File.Open(tempFileName, FileMode.Create))
		{
			StreamUtils.CopyStream(source, target);
		}
		return new Uri(tempFileName, UriKind.Absolute);
	}

	public static Uri CopyImageToTempBitmap(Uri sourceUri)
	{
		MemoryStream memoryStream = new MemoryStream();
		CopyImageToStream(sourceUri, memoryStream, null);
		memoryStream.Flush();
		return CopyImageToTempBitmap(memoryStream);
	}

	public static Uri CopyImageToTempBitmap(Stream sourceStream)
	{
		DebugTools.DevAssert(sourceStream.Seek(0L, SeekOrigin.Begin) == 0, null);
		return CopyStreamToTempFile(sourceStream);
	}

	public static Uri CopyImageToTempBitmap(ImageSource imageSource)
	{
		if (!(imageSource is BitmapSource bitmapSource))
		{
			return null;
		}
		Uri uri = new Uri(((object)bitmapSource).ToString());
		string extension = Path.GetExtension(uri.LocalPath);
		extension = (string.IsNullOrEmpty(extension) ? xmlWorksheetNodeNames.defaultImageExtention : extension.Substring(1).ToLower());
		MemoryStream memoryStream = new MemoryStream();
		CopyImageToStream(extension, uri, memoryStream, bitmapSource, null);
		memoryStream.Flush();
		return CopyImageToTempBitmap(memoryStream);
	}

	public static void CopyImageToTempBitmap(System.Windows.Controls.Image image)
	{
		if (image.Source is BitmapSource)
		{
			image.Source = new BitmapImage(CopyImageToTempBitmap(image.Source));
		}
	}

	public static bool CopyImageToStream(Uri sourceUri, Stream stream, byte[] originalStreamHash)
	{
		if (string.Compare(sourceUri.Scheme, PackUriHelper.UriSchemePack, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return SafeCopyImageFromPackage(sourceUri, originalStreamHash, stream);
		}
		return CopyImage(sourceUri, originalStreamHash, stream);
	}

	public static void EncodePngImage(BitmapSource source, Stream target)
	{
		EncodeImage(source, "png", target);
	}

	public static void EncodeImage(BitmapSource source, string imageType, Stream target)
	{
		if (source == null)
		{
			return;
		}
		BitmapEncoder bitmapEncoder;
		if (imageType != null)
		{
			int length = imageType.Length;
			if (length != 3)
			{
				if (length == 4)
				{
					char c = imageType[0];
					if (c != 'j')
					{
						if (c == 't' && imageType == "tiff")
						{
							goto IL_00f8;
						}
					}
					else if (imageType == "jpeg")
					{
						goto IL_00f0;
					}
				}
			}
			else
			{
				char c = imageType[0];
				if ((uint)c <= 106u)
				{
					if (c != 'b')
					{
						if (c != 'g')
						{
							if (c == 'j' && imageType == "jpg")
							{
								goto IL_00f0;
							}
						}
						else if (imageType == "gif")
						{
							bitmapEncoder = new GifBitmapEncoder();
							goto IL_011a;
						}
					}
					else if (imageType == "bmp")
					{
						bitmapEncoder = new BmpBitmapEncoder();
						goto IL_011a;
					}
				}
				else if (c != 'p')
				{
					if (c != 't')
					{
						if (c == 'w' && imageType == "wdp")
						{
							bitmapEncoder = new WmpBitmapEncoder();
							goto IL_011a;
						}
					}
					else if (imageType == "tif")
					{
						goto IL_00f8;
					}
				}
				else if (imageType == "png")
				{
					bitmapEncoder = new PngBitmapEncoder();
					goto IL_011a;
				}
			}
		}
		bitmapEncoder = null;
		goto IL_011a;
		IL_00f8:
		bitmapEncoder = new TiffBitmapEncoder();
		goto IL_011a;
		IL_011a:
		if (DebugTools.AssertNotNull(bitmapEncoder, null).Failed)
		{
			bitmapEncoder = new PngBitmapEncoder();
		}
		bitmapEncoder.Frames.Add(BitmapFrame.Create(source));
		bitmapEncoder.Save(target);
		return;
		IL_00f0:
		bitmapEncoder = new JpegBitmapEncoder();
		goto IL_011a;
	}

	public static string BitmapToB16String(BitmapSource bitmap)
	{
		using MemoryStream memoryStream = new MemoryStream();
		EncodePngImage(bitmap, memoryStream);
		StringBuilder stringBuilder = new StringBuilder((int)memoryStream.Length * 2);
		byte[] buffer = memoryStream.GetBuffer();
		foreach (byte b in buffer)
		{
			stringBuilder.AppendFormat("{0:x2}", b);
		}
		return stringBuilder.ToString();
	}

	public static byte[] B16StringToBytes(string hexString)
	{
		return (from ind in Enumerable.Range(0, hexString.Length / 2)
			select Convert.ToByte(hexString.Substring(ind * 2, 2), 16)).ToArray();
	}

	public static void CopyImageToStream(string imageExtension, Uri imageSourceUri, Stream stream, BitmapSource image, byte[] originalStreamHash)
	{
		BitmapImage bitmapImage = image as BitmapImage;
		if (imageSourceUri == null && bitmapImage != null)
		{
			imageSourceUri = bitmapImage.UriSource;
		}
		bool flag;
		if (imageSourceUri != null)
		{
			try
			{
				flag = CopyImage(imageSourceUri, originalStreamHash, stream);
			}
			catch
			{
				flag = false;
			}
		}
		else if (bitmapImage != null && bitmapImage.StreamSource != null)
		{
			try
			{
				StreamUtils.CopyStream(bitmapImage.StreamSource, stream);
				flag = true;
			}
			catch
			{
				flag = false;
			}
		}
		else
		{
			flag = false;
		}
		if (!flag)
		{
			EncodeImage(image, imageExtension, stream);
		}
	}

	private static bool SafeCopyImageFromPackage(Uri sourceUri, byte[] originalStreamHash, Stream targetStream)
	{
		if (sourceUri == null)
		{
			throw new NullReferenceException("sourceUri can not be null");
		}
		if (targetStream == null)
		{
			throw new NullReferenceException("targetStream can not be null");
		}
		DebugTools.DevAssert(string.Compare(sourceUri.Scheme, PackUriHelper.UriSchemePack, StringComparison.OrdinalIgnoreCase) == 0, null);
		Uri packageUri = PackUriHelper.GetPackageUri(sourceUri);
		Uri partUri = PackUriHelper.GetPartUri(sourceUri);
		bool flag;
		using (FileStream stream = PackageOperationsProvider.OpenFileStreamForReadWithFullShare(packageUri.LocalPath))
		{
			using Package package = Package.Open(stream);
			Stream stream2 = package.GetPart(partUri).GetStream();
			flag = originalStreamHash == null || CompareHashes(originalStreamHash, StreamUtils.GetStreamHash(stream2));
			if (flag)
			{
				StreamUtils.CopyStream(stream2, targetStream);
			}
		}
		return flag;
	}

	public static bool CopyImage(Uri sourceUri, byte[] originalStreamHash, Stream targetStream)
	{
		if (sourceUri == null || targetStream == null)
		{
			throw new NullReferenceException("uri and targetStream must not be null");
		}
		if (string.Compare(sourceUri.Scheme, PackUriHelper.UriSchemePack, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return SafeCopyImageFromPackage(sourceUri, originalStreamHash, targetStream);
		}
		if (sourceUri.IsFile)
		{
			using (FileStream fileStream = File.Open(sourceUri.LocalPath, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				int num;
				if (originalStreamHash != null)
				{
					num = (CompareHashes(originalStreamHash, StreamUtils.GetStreamHash(fileStream)) ? 1 : 0);
					if (num == 0)
					{
						goto IL_0066;
					}
				}
				else
				{
					num = 1;
				}
				StreamUtils.CopyStream(fileStream, targetStream);
				goto IL_0066;
				IL_0066:
				return (byte)num != 0;
			}
		}
		throw new ArgumentOutOfRangeException("sourceUri", "The sourceUri uses not supported format, the currently supported formats are pack:// and file://");
	}

	public static int BytesNeeded(int bits)
	{
		return (bits + 7) / 8;
	}

	public static void CopyPixelsToStream(BitmapSource source, Stream target, int? maxBufferSize = null)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (!maxBufferSize.HasValue || maxBufferSize.Value <= 0)
		{
			maxBufferSize = ChunkedMemoryStream.ChunkSize;
		}
		int bitsPerPixel = source.Format.BitsPerPixel;
		int pixelHeight = source.PixelHeight;
		int pixelWidth = source.PixelWidth;
		int val = maxBufferSize.Value * 8 / bitsPerPixel;
		int num = Math.Min(pixelWidth, val);
		byte[] array = new byte[BytesNeeded(num * bitsPerPixel)];
		for (int i = 0; i < pixelHeight; i++)
		{
			for (int j = 0; j < pixelWidth; j += num)
			{
				int num2 = Math.Min(num, pixelWidth - j);
				Int32Rect sourceRect = new Int32Rect(j, i, num2, 1);
				int num3 = BytesNeeded(num2 * bitsPerPixel);
				source.CopyPixels(sourceRect, array, num3, 0);
				target.Write(array, 0, num3);
			}
		}
		target.Flush();
	}

	public static byte[] GetImageHash(BitmapSource source)
	{
		byte[] result;
		using (ChunkedMemoryStream chunkedMemoryStream = new ChunkedMemoryStream())
		{
			try
			{
				CopyPixelsToStream(source, chunkedMemoryStream);
				chunkedMemoryStream.Flush();
				chunkedMemoryStream.Seek(0L, SeekOrigin.Begin);
				result = StreamUtils.GetStreamHash(chunkedMemoryStream);
			}
			catch (Exception ex)
			{
				result = null;
				DebugTools.FailAssertion(ex.Message);
			}
		}
		return result;
	}

	public static bool CompareBitmapsHash(BitmapSource bm1, BitmapSource bm2, bool convertIfNeeded = false)
	{
		if (bm1 == null || bm2 == null)
		{
			DebugTools.FailAssertion(null, Array.Empty<object>());
			return bm1 == bm2;
		}
		if (bm1.PixelWidth != bm2.PixelWidth || bm1.PixelHeight != bm2.PixelHeight)
		{
			return false;
		}
		BitmapSource[] array = new BitmapSource[2] { bm1, bm2 };
		PixelFormat format = bm1.Format;
		PixelFormat format2 = bm2.Format;
		if (format != format2)
		{
			if (!convertIfNeeded || format.BitsPerPixel > 32 || format2.BitsPerPixel > 32)
			{
				return false;
			}
			PixelFormat bgra = PixelFormats.Bgra32;
			for (int i = 0; i < array.Length; i++)
			{
				BitmapSource bitmapSource = array[i];
				if (bitmapSource.Format != bgra)
				{
					FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap();
					formatConvertedBitmap.BeginInit();
					formatConvertedBitmap.Source = bitmapSource;
					formatConvertedBitmap.DestinationFormat = bgra;
					formatConvertedBitmap.EndInit();
					array[i] = formatConvertedBitmap;
				}
			}
		}
		byte[] imageHash = GetImageHash(array[0]);
		byte[] imageHash2 = GetImageHash(array[1]);
		return CompareHashes(imageHash, imageHash2);
	}

	public static bool CompareHashes(byte[] hash1, byte[] hash2)
	{
		if (hash1 != null && hash2 != null)
		{
			return hash1.SequenceEqual(hash2);
		}
		return false;
	}

	public static BitmapImage CreateBitmapImageWithCacheOptions(Uri uri)
	{
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.UriSource = uri;
		bitmapImage.EndInit();
		return bitmapImage;
	}

	public static BitmapImage GetBitmapImage(Stream stream)
	{
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.StreamSource = stream;
		bitmapImage.EndInit();
		return bitmapImage;
	}

	public static bool IsStreamContentEqual(Stream sourceStream, Stream targetStream)
	{
		if (sourceStream.Length != targetStream.Length)
		{
			return false;
		}
		sourceStream.Position = 0L;
		targetStream.Position = 0L;
		int num;
		int num2;
		while ((num = sourceStream.ReadByte()) != -1 && (num2 = targetStream.ReadByte()) != -1)
		{
			if (num != num2)
			{
				return false;
			}
		}
		return true;
	}

	public static Size DpiScaleForVisual(Visual visual, out HwndSource compositionTargetOwner)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (DebugTools.AssertNotNull(visual, null).Failed)
		{
			compositionTargetOwner = null;
			return Size.Empty;
		}
		compositionTargetOwner = PresentationSource.FromVisual(visual) as HwndSource;
		if (compositionTargetOwner == null || compositionTargetOwner.CompositionTarget == null)
		{
			return Size.Empty;
		}
		Matrix transformToDevice = compositionTargetOwner.CompositionTarget.TransformToDevice;
		return new Size(transformToDevice.M11, transformToDevice.M22);
	}

	public static Size DpiScaleForVisual(Visual visual)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		HwndSource compositionTargetOwner;
		return DpiScaleForVisual(visual, out compositionTargetOwner);
	}

	public static Size DpiScaleForApplication()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (Application.Current == null || Application.Current.MainWindow == null)
		{
			return new Size(1.0, 1.0);
		}
		return DpiScaleForVisual(Application.Current.MainWindow);
	}

	public static ImageSource GetImageSourceFromIcon(System.Drawing.Icon icon, int imageSize = 0)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (icon == null)
		{
			return null;
		}
		int num = ((imageSize <= 0) ? icon.Width : imageSize);
		int num2 = ((imageSize <= 0) ? icon.Height : imageSize);
		return Imaging.CreateBitmapSourceFromHIcon(icon.Handle, new Int32Rect(0, 0, num, num2), BitmapSizeOptions.FromEmptyOptions());
	}

	public static System.Drawing.Icon MessageBoxImageToIcon(MessageBoxImage image)
	{
		System.Drawing.Icon result = null;
		if (image == MessageBoxImage.Asterisk)
		{
			result = System.Drawing.SystemIcons.Asterisk;
		}
		else if (image == MessageBoxImage.Asterisk)
		{
			result = System.Drawing.SystemIcons.Information;
		}
		else if (image == MessageBoxImage.Error || image == MessageBoxImage.Error)
		{
			result = System.Drawing.SystemIcons.Error;
		}
		else
		{
			switch (image)
			{
			case MessageBoxImage.Error:
				result = System.Drawing.SystemIcons.Hand;
				break;
			case MessageBoxImage.Exclamation:
				result = System.Drawing.SystemIcons.Exclamation;
				break;
			default:
				switch (image)
				{
				case MessageBoxImage.Exclamation:
					result = System.Drawing.SystemIcons.Warning;
					break;
				case MessageBoxImage.Question:
					result = System.Drawing.SystemIcons.Question;
					break;
				case MessageBoxImage.None:
					result = null;
					break;
				}
				break;
			}
		}
		return result;
	}
}
