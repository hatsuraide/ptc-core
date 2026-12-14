using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Xml;
using MindTouch.IO;
using Ptc.IO;
using Ptc.Services;
using Ptc.Undo;
using Ptc.Wpf;

namespace Ptc;

public class WpfClipboard : IClipboard
{
	private class ClipboardOverride : IDisposable
	{
		private readonly IClipboard _oldClipboard;

		public ClipboardOverride(IClipboard oldClipboard)
		{
			_oldClipboard = oldClipboard;
		}

		public void Dispose()
		{
			_current = _oldClipboard;
		}
	}

	public static readonly WpfClipboard Default = new WpfClipboard();

	private static IClipboard _current;

	private static readonly string _xmlSpreadsheetDataType = DataFormats.GetDataFormat("XML Spreadsheet").Name;

	private static readonly string _primeXamlStreamCompressed = DataFormats.GetDataFormat("PrimeXamlStreamCompressed").Name;

	private static readonly string _mathNodeSExpression = DataFormats.GetDataFormat("MathNodeSExpression").Name;

	internal static readonly string _richTextEmbeddedItemsInfo = DataFormats.GetDataFormat("RichTextEmbeddedItemsInfoDataFormat").Name;

	private static readonly string _canPasteIntoTextRegion = DataFormats.GetDataFormat("CanPasteIntoTextRegion").Name;

	public static IClipboard Current => _current ?? Default;

	public static IDisposable Override(IClipboard clipboard)
	{
		ClipboardOverride result = new ClipboardOverride(_current);
		_current = clipboard;
		return result;
	}

	public void Clear()
	{
		Clipboard.Clear();
	}

	public string GetText()
	{
		return Clipboard.GetText();
	}

	public void SetText(string text)
	{
		SafeClipboardAction(() =>
		{
			Clipboard.SetText(text);
		});
	}

	private static void SafeClipboardAction(Action clipboardAction)
	{
		for (int i = 0; i < 10; i++)
		{
			try
			{
				clipboardAction();
				break;
			}
			catch
			{
			}
			Thread.Sleep(10);
		}
	}

	public static void SetDataObjectToClipboard(IDataObject dataObject, bool copy = false)
	{
		SafeClipboardAction(() =>
		{
			Clipboard.SetDataObject(dataObject, copy);
		});
	}

	public static bool CopySExpressionToDataObject(IDataObject dataObject, string sExpression)
	{
		dataObject.SetData(_mathNodeSExpression, sExpression);
		return true;
	}

	public static bool CopyPrimeXamlToDataObject(IDataObject dataObject, object item, int itemsCount)
	{
		try
		{
			ChunkedMemoryStream chunkedMemoryStream = new ChunkedMemoryStream();
			using (DeflateStream stream = new DeflateStream(chunkedMemoryStream, CompressionMode.Compress, leaveOpen: true))
			{
				using StreamWriter writer = new StreamWriter(stream);
				XamlWriter.Save(item, writer);
			}
			dataObject.SetData(_primeXamlStreamCompressed, chunkedMemoryStream);
			bool flag = itemsCount < 2;
			dataObject.SetData(_canPasteIntoTextRegion, flag);
			return true;
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException is ApplicationException ex2)
			{
				AppServiceRegistry.GetService<IMessageBoxManager>().ShowWarning(ex2.Message, WpfUtils.ApplicationFullName);
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool CopyRtfStringToDataObject(DataObject dataObject, string rtfString)
	{
		dataObject.SetData(DataFormats.Rtf, rtfString);
		return true;
	}

	public static bool CopyItemAsImageToDataObject(DataObject dataObject, object whiteboardItem)
	{
		if (!(whiteboardItem is FrameworkElement element))
		{
			return false;
		}
		try
		{
			BitmapSource image = ImageUtils.CreatePngFromElement(element);
			dataObject.SetImage(image);
			return true;
		}
		catch
		{
		}
		return false;
	}

	public bool HasText()
	{
		return Clipboard.ContainsText();
	}

	private static void CreateBitmapFromDib(Stream dib, Stream outStream)
	{
		int num = new BinaryReader(dib).ReadInt32();
		int num2 = (int)dib.Length - num;
		int value = 14 + num + num2;
		BinaryWriter binaryWriter = new BinaryWriter(outStream);
		binaryWriter.Write((byte)66);
		binaryWriter.Write((byte)77);
		binaryWriter.Write(value);
		binaryWriter.Write(0);
		binaryWriter.Write(14 + num);
		dib.Position = 0L;
		StreamUtils.CopyStream(dib, outStream);
	}

	public BitmapSource GetImage()
	{
		BitmapSource result = null;
		IDataObject dataObject = Clipboard.GetDataObject();
		if (dataObject != null)
		{
			try
			{
				try
				{
					result = CreateBitmapSourceFromStream(dataObject.GetData(DataFormats.Dib, autoConvert: false) as Stream);
				}
				catch (OutOfMemoryException)
				{
					result = CreateBitmapSourceFromStream(dataObject.GetData(DataFormats.Bitmap, autoConvert: false) as Stream);
				}
			}
			catch (COMException)
			{
				result = CreateBitmapSourceFromWpfClipboardGetImage();
			}
		}
		return result;
	}

	private static BitmapSource CreateBitmapSourceFromStream(Stream stream)
	{
		if (stream == null)
		{
			return null;
		}
		string tempFileName = Path.GetTempFileName();
		using (FileStream outStream = File.Open(tempFileName, FileMode.Create))
		{
			CreateBitmapFromDib(stream, outStream);
		}
		return new BitmapImage(new Uri(tempFileName, UriKind.Absolute));
	}

	private static BitmapSource CreateBitmapSourceFromWpfClipboardGetImage()
	{
		BitmapSource result = null;
		if (Clipboard.ContainsImage())
		{
			BitmapSource image = Clipboard.GetImage();
			if (image != null)
			{
				string tempFileName = Path.GetTempFileName();
				using (FileStream target = new FileStream(tempFileName, FileMode.Create))
				{
					ImageUtils.EncodePngImage(image, target);
				}
				result = new BitmapImage(new Uri(tempFileName, UriKind.Absolute));
			}
		}
		return result;
	}

	public Stream GetPrimeXamlStream()
	{
		return Clipboard.GetData(_primeXamlStreamCompressed) as Stream;
	}

	public object GetPrimeObject()
	{
		if (!Clipboard.ContainsData(_primeXamlStreamCompressed))
		{
			return null;
		}
		Stream primeXamlStream = GetPrimeXamlStream();
		if (DebugTools.AssertNotNull(primeXamlStream, null).Failed)
		{
			return null;
		}
		object result;
		using (new CommandScope(new CompoundCommand()))
		{
			using DeflateStream stream = new DeflateStream(primeXamlStream, CompressionMode.Decompress);
			try
			{
				primeXamlStream.Position = 0L;
				ParserContext parserContext = new ParserContext();
				parserContext.XmlSpace = "preserve";
				result = XamlReader.Load(stream, parserContext);
			}
			catch (Exception ex)
			{
				result = null;
				DebugTools.FailAssertionDoNotThrow(ex);
			}
		}
		return result;
	}

	public bool HasImage()
	{
		return Clipboard.ContainsImage();
	}

	public bool HasPrimeObject()
	{
		return Clipboard.ContainsData(_primeXamlStreamCompressed);
	}

	public bool HasXMLSpreadsheet()
	{
		return Clipboard.ContainsData(_xmlSpreadsheetDataType);
	}

	public XmlDocument GetXMLSpreadsheet()
	{
		if (!(Clipboard.GetData(_xmlSpreadsheetDataType) is Stream inStream))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(inStream);
		return xmlDocument;
	}

	public string GetFormattedText(out string dataFormat, out bool isPlainText)
	{
		isPlainText = false;
		if (Clipboard.ContainsText(TextDataFormat.Xaml) && HasTextWithEmbeddedItemsInfo())
		{
			dataFormat = DataFormats.Xaml;
		}
		else if (Clipboard.ContainsText(TextDataFormat.Rtf))
		{
			dataFormat = DataFormats.Rtf;
		}
		else
		{
			isPlainText = true;
			dataFormat = DataFormats.UnicodeText;
		}
		if (!isPlainText)
		{
			return Clipboard.GetData(dataFormat) as string;
		}
		return GetText();
	}

	public void SetSExpression(string sExpression)
	{
		DataObject dataObject = new DataObject();
		CopySExpressionToDataObject(dataObject, sExpression);
		dataObject.SetText(sExpression);
		SetDataObjectToClipboard(dataObject);
	}

	public bool HasSExpression()
	{
		return Clipboard.ContainsData(_mathNodeSExpression);
	}

	public string GetSExpression()
	{
		return Clipboard.GetData(_mathNodeSExpression) as string;
	}

	public bool HasTextWithEmbeddedItemsInfo()
	{
		return Clipboard.ContainsData(_richTextEmbeddedItemsInfo);
	}

	public static bool CanPasteIntoTextRegion()
	{
		try
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			if (dataObject != null && dataObject.GetDataPresent(_canPasteIntoTextRegion))
			{
				return (bool)dataObject.GetData(_canPasteIntoTextRegion);
			}
		}
		catch
		{
		}
		return true;
	}
}
