using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Xps.Packaging;
using Ptc.Core;

namespace Ptc.Wine;

/// <summary>
/// In-process XPS to PDF conversion using WPF's XPS reader and renderer plus a
/// minimal PDF writer (one JPEG image XObject per page, DCTDecode).
/// </summary>
internal static class XpsToPdf
{
	private const int ConversionTimeoutMs = 120000;

	private const int JpegQuality = 88;

	private sealed class RenderedPage
	{
		internal double WidthPoints;

		internal double HeightPoints;

		internal int PixelWidth;

		internal int PixelHeight;

		internal byte[] Jpeg;
	}

	/// <summary>
	/// Converts captured XPS bytes into a PDF written to <paramref name="outputFileName"/>.
	/// Returns S_OK, E_ABORT when cancelled or E_FAIL with <paramref name="error"/> set.
	/// The work runs on a dedicated STA thread because Close may be called from
	/// an MTA spool thread while WPF visuals are STA-bound.
	/// </summary>
	internal static int ConvertToFile(byte[] xpsBytes, string outputFileName, int dpi, Action<int, int> progress, Func<bool> isCancelled, out string error)
	{
		return ConvertToFile(xpsBytes, outputFileName, dpi, progress, isCancelled, null, out error);
	}

	/// <summary>
	/// Same as above; when <paramref name="capture"/> is non-null every rendered page is also
	/// written as PNG to the capture's base path (PNG failures are recorded on the capture and
	/// never fail the PDF).  The caller completes the capture.
	/// </summary>
	internal static int ConvertToFile(byte[] xpsBytes, string outputFileName, int dpi, Action<int, int> progress, Func<bool> isCancelled, XpsPreviewCapture.Session capture, out string error)
	{
		string failure = null;
		int result = XpsPrintConstants.E_FAIL;
		int timedOut = 0;
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				result = ConvertOnStaThread(xpsBytes, outputFileName, dpi, progress, () => Volatile.Read(ref timedOut) != 0 || isCancelled(), capture);
			}
			catch (OperationCanceledException)
			{
				result = XpsPrintConstants.E_ABORT;
				failure = "cancelled";
			}
			catch (Exception ex)
			{
				result = XpsPrintConstants.E_FAIL;
				failure = ex.GetType().Name + ": " + ex.Message;
			}
		})
		{
			IsBackground = true,
			Name = "XpsToPdf"
		};
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();

		if (!thread.Join(ConversionTimeoutMs))
		{
			Interlocked.Exchange(ref timedOut, 1);
			thread.Join(5000);
			result = XpsPrintConstants.E_FAIL;
			failure = "conversion timed out after " + ConversionTimeoutMs + " ms";
		}

		error = failure;
		return result;
	}

	private static int ConvertOnStaThread(byte[] xpsBytes, string outputFileName, int dpi, Action<int, int> progress, Func<bool> isCancelled, XpsPreviewCapture.Session capture)
	{
		List<RenderedPage> pages = new List<RenderedPage>();
		string tempXps = Path.Combine(Path.GetTempPath(), "ptccore-" + Guid.NewGuid().ToString("N") + ".xps");
		try
		{
			File.WriteAllBytes(tempXps, xpsBytes);
			using (XpsDocument document = new XpsDocument(tempXps, FileAccess.Read))
			{
				FixedDocumentSequence sequence = document.GetFixedDocumentSequence();
				if (sequence != null)
				{
					DocumentPaginator paginator = ((IDocumentPaginatorSource)sequence).DocumentPaginator;
					paginator.ComputePageCount();
					int pageCount = paginator.PageCount;
					CoreLogger.Write("wine", "xps->pdf: pages=" + pageCount + ", dpi=" + dpi + ", pageSize=" + paginator.PageSize.Width.ToString("0.##", CultureInfo.InvariantCulture) + "x" + paginator.PageSize.Height.ToString("0.##", CultureInfo.InvariantCulture));
					capture?.SetPageCount(pageCount, dpi);
					for (int i = 0; i < pageCount; i++)
					{
						if (isCancelled())
						{
							throw new OperationCanceledException();
						}
						if (progress != null)
						{
							progress(i + 1, pageCount);
						}
						DocumentPage page = paginator.GetPage(i);
						if (page == null)
						{
							throw new InvalidOperationException("paginator returned no page " + i);
						}
						pages.Add(RenderPage(page, dpi, capture, i + 1));
					}
				}
			}
		}
		finally
		{
			try
			{
				if (File.Exists(tempXps))
				{
					File.Delete(tempXps);
				}
			}
			catch (Exception)
			{
			}
		}

		if (isCancelled())
		{
			throw new OperationCanceledException();
		}

		byte[] pdf = BuildPdf(pages);
		WriteAtomic(outputFileName, pdf);
		return XpsPrintConstants.S_OK;
	}

	private static RenderedPage RenderPage(DocumentPage page, int dpi, XpsPreviewCapture.Session capture, int pageNumber)
	{
		Size size = page.Size;
		double width = size.Width > 0 ? size.Width : 816.0;
		double height = size.Height > 0 ? size.Height : 1056.0;
		double scale = dpi / 96.0;
		int pixelWidth = Math.Max(1, (int)Math.Ceiling(width * scale));
		int pixelHeight = Math.Max(1, (int)Math.Ceiling(height * scale));

		RenderTargetBitmap bitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, dpi, dpi, PixelFormats.Pbgra32);
		DrawingVisual canvas = new DrawingVisual();
		using (DrawingContext dc = canvas.RenderOpen())
		{
			dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));
			if (page.Visual != null)
			{
				VisualBrush brush = new VisualBrush(page.Visual)
				{
					Stretch = Stretch.Fill
				};
				dc.DrawRectangle(brush, null, new Rect(0, 0, width, height));
			}
		}
		bitmap.Render(canvas);
		bitmap.Freeze();

		if (capture != null)
		{
			WritePreviewPng(bitmap, capture, pageNumber);
		}

		BitmapSource rgb = new FormatConvertedBitmap(bitmap, PixelFormats.Bgr24, null, 0.0);
		JpegBitmapEncoder encoder = new JpegBitmapEncoder
		{
			QualityLevel = JpegQuality
		};
		encoder.Frames.Add(BitmapFrame.Create(rgb));
		byte[] jpeg;
		using (MemoryStream output = new MemoryStream())
		{
			encoder.Save(output);
			jpeg = output.ToArray();
		}

		return new RenderedPage
		{
			WidthPoints = width * 72.0 / 96.0,
			HeightPoints = height * 72.0 / 96.0,
			PixelWidth = pixelWidth,
			PixelHeight = pixelHeight,
			Jpeg = jpeg
		};
	}

	/// <summary>Writes the rendered page as PNG for an active preview capture; failures are recorded, not thrown.</summary>
	private static void WritePreviewPng(BitmapSource bitmap, XpsPreviewCapture.Session capture, int pageNumber)
	{
		string pngPath = capture.PagePath(pageNumber);
		try
		{
			string directory = Path.GetDirectoryName(Path.GetFullPath(pngPath));
			if (!string.IsNullOrEmpty(directory))
			{
				Directory.CreateDirectory(directory);
			}
			PngBitmapEncoder png = new PngBitmapEncoder();
			png.Frames.Add(BitmapFrame.Create(bitmap));
			using (FileStream file = new FileStream(pngPath, FileMode.Create, FileAccess.Write, FileShare.Read))
			{
				png.Save(file);
			}
			capture.AddImage(pngPath, bitmap.PixelWidth, bitmap.PixelHeight);
		}
		catch (Exception ex)
		{
			string message = "png page " + pageNumber + " (" + pngPath + "): " + ex.GetType().Name + ": " + ex.Message;
			capture.RecordError(message);
			CoreLogger.Write("wine", "xps preview " + message);
		}
	}

	private static void WriteAtomic(string outputFileName, byte[] pdf)
	{
		string fullPath = Path.GetFullPath(outputFileName);
		string directory = Path.GetDirectoryName(fullPath);
		if (string.IsNullOrEmpty(directory))
		{
			directory = ".";
		}
		string tempPath = Path.Combine(directory, "." + Path.GetFileName(fullPath) + ".xps2pdf-" + Guid.NewGuid().ToString("N") + ".tmp");
		File.WriteAllBytes(tempPath, pdf);
		try
		{
			File.Move(tempPath, fullPath, overwrite: true);
		}
		catch (Exception)
		{
			// MoveFileEx replace can fail on some Wine/Windows file-system setups.
			if (File.Exists(fullPath))
			{
				File.Delete(fullPath);
			}
			File.Move(tempPath, fullPath);
		}
	}

	private static byte[] BuildPdf(List<RenderedPage> pages)
	{
		using MemoryStream output = new MemoryStream();
		List<long> offsets = new List<long>();
		int nextId = 1;

		int catalogId = nextId++;
		int pagesId = nextId++;
		int[] pageIds = new int[pages.Count];
		int[] contentIds = new int[pages.Count];
		int[] imageIds = new int[pages.Count];
		for (int i = 0; i < pages.Count; i++)
		{
			pageIds[i] = nextId++;
			contentIds[i] = nextId++;
			imageIds[i] = nextId++;
		}
		offsets.Capacity = nextId;

		WriteAscii(output, "%PDF-1.4\n");
		output.Write(new byte[6] { 0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A }, 0, 6);

		BeginObject(output, offsets, catalogId);
		WriteAscii(output, "<< /Type /Catalog /Pages " + pagesId + " 0 R >>\nendobj\n");

		BeginObject(output, offsets, pagesId);
		WriteAscii(output, "<< /Type /Pages /Kids [");
		for (int i = 0; i < pageIds.Length; i++)
		{
			WriteAscii(output, (i == 0 ? " " : " ") + pageIds[i] + " 0 R");
		}
		WriteAscii(output, pages.Count == 0 ? " ] /Count 0 >>\nendobj\n" : " ] /Count " + pages.Count + " >>\nendobj\n");

		for (int i = 0; i < pages.Count; i++)
		{
			RenderedPage page = pages[i];
			string widthPoints = page.WidthPoints.ToString("0.###", CultureInfo.InvariantCulture);
			string heightPoints = page.HeightPoints.ToString("0.###", CultureInfo.InvariantCulture);

			BeginObject(output, offsets, pageIds[i]);
			WriteAscii(output, "<< /Type /Page /Parent " + pagesId + " 0 R /MediaBox [0 0 " + widthPoints + " " + heightPoints + "] /Resources << /XObject << /Im0 " + imageIds[i] + " 0 R >> >> /Contents " + contentIds[i] + " 0 R >>\nendobj\n");

			byte[] content = Encoding.ASCII.GetBytes("q " + widthPoints + " 0 0 " + heightPoints + " 0 0 cm /Im0 Do Q\n");
			BeginObject(output, offsets, contentIds[i]);
			WriteAscii(output, "<< /Length " + content.Length + " >>\nstream\n");
			output.Write(content, 0, content.Length);
			WriteAscii(output, "endstream\nendobj\n");

			BeginObject(output, offsets, imageIds[i]);
			WriteAscii(output, "<< /Type /XObject /Subtype /Image /Width " + page.PixelWidth + " /Height " + page.PixelHeight + " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length " + page.Jpeg.Length + " >>\nstream\n");
			output.Write(page.Jpeg, 0, page.Jpeg.Length);
			WriteAscii(output, "\nendstream\nendobj\n");
		}

		long xrefOffset = output.Position;
		WriteAscii(output, "xref\n0 " + nextId + "\n");
		WriteAscii(output, "0000000000 65535 f \n");
		for (int id = 1; id < nextId; id++)
		{
			WriteAscii(output, offsets[id].ToString("D10", CultureInfo.InvariantCulture) + " 00000 n \n");
		}
		WriteAscii(output, "trailer\n<< /Size " + nextId + " /Root " + catalogId + " 0 R >>\nstartxref\n" + xrefOffset.ToString(CultureInfo.InvariantCulture) + "\n%%EOF\n");

		return output.ToArray();
	}

	private static void BeginObject(MemoryStream output, List<long> offsets, int id)
	{
		while (offsets.Count <= id)
		{
			offsets.Add(-1);
		}
		offsets[id] = output.Position;
		WriteAscii(output, id.ToString(CultureInfo.InvariantCulture) + " 0 obj\n");
	}

	private static void WriteAscii(MemoryStream output, string text)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(text);
		output.Write(bytes, 0, bytes.Length);
	}
}
