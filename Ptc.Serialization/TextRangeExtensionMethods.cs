using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;
using Ptc.Core;

namespace Ptc.Serialization;

public static class TextRangeExtensionMethods
{
	public static void LoadWithCustomContext(this System.Windows.Documents.TextRange range, Stream packageStream, bool export = false)
	{
		Uri uri = new Uri($"pack://temp_{Guid.NewGuid():N}.pkg");
		using Package package = Package.Open(packageStream, FileMode.Open, FileAccess.Read);
		PackageStore.AddPackage(uri, package);
		try
		{
			PackagePart xamlPart = GetXamlPart(package);
			if (xamlPart != null)
			{
				ParserContext parserContext = ParserContextFactory.Create(uri, xamlPart.Uri);
				object content;
				using (Stream stream = xamlPart.GetStream())
				{
					content = XamlReader.Load(stream, parserContext);
				}
				if (export)
				{
					range.LoadElementToExport(content);
				}
				else
				{
					range.LoadElementFromFile(content);
				}
			}
		}
		finally
		{
			PackageStore.RemovePackage(uri);
		}
	}

	private static PackagePart GetXamlPart(Package package)
	{
		return package.GetParts().FirstOrDefault((PackagePart p) => (p.ContentType != null && p.ContentType.IndexOf("xaml", StringComparison.OrdinalIgnoreCase) >= 0) || p.Uri.ToString().EndsWith(".xaml", StringComparison.OrdinalIgnoreCase));
	}

	public static void LoadElementFromClipboard(this System.Windows.Documents.TextRange textRange, string pasteXaml)
	{
		using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(pasteXaml));
		textRange.Load(stream, DataFormats.Xaml);
		textRange.Select(textRange.End, textRange.End);
	}

	public static void LoadElementFromFile(this System.Windows.Documents.TextRange textRange, object content)
	{
		Block firstInsertedBlock = null;
		Block lastInsertedBlock = null;
		if (content is Block block)
		{
			InsertBlock(textRange, block, ref firstInsertedBlock, ref lastInsertedBlock);
		}
		if (firstInsertedBlock != null && lastInsertedBlock != null)
		{
			textRange.Select(firstInsertedBlock.ElementStart, lastInsertedBlock.ElementEnd);
		}
	}

	public static void LoadElementToExport(this System.Windows.Documents.TextRange textRange, object content)
	{
		if (content is Section section)
		{
			textRange.Text = string.Empty;
			if (!(textRange.Start.Parent is FlowDocument flowDocument))
			{
				return;
			}
			List<Block> list = section.Blocks.ToList();
			flowDocument.Blocks.Clear();
			{
				foreach (Block item2 in list)
				{
					section.Blocks.Remove(item2);
					flowDocument.Blocks.Add(item2);
				}
				return;
			}
		}
		if (content is Paragraph item)
		{
			textRange.Text = string.Empty;
			if (textRange.Start.Parent is FlowDocument flowDocument2)
			{
				flowDocument2.Blocks.Clear();
				flowDocument2.Blocks.Add(item);
			}
		}
	}

	private static void InsertBlock(System.Windows.Documents.TextRange textRange, Block block, ref Block firstInsertedBlock, ref Block lastInsertedBlock)
	{
		TextPointer start = textRange.Start;
		BlockCollection blockCollection = null;
		if (start.Parent is FlowDocument flowDocument)
		{
			blockCollection = flowDocument.Blocks;
		}
		else if (start.Parent is Section section)
		{
			blockCollection = section.Blocks;
		}
		else if (start.Parent is Paragraph paragraph)
		{
			if (paragraph.Parent is FlowDocument flowDocument2)
			{
				blockCollection = flowDocument2.Blocks;
			}
			else if (paragraph.Parent is Section section2)
			{
				blockCollection = section2.Blocks;
			}
		}
		if (blockCollection == null || !(block is Section section3))
		{
			return;
		}
		Block block2 = blockCollection.FirstBlock;
		foreach (Block item in section3.Blocks.ToList())
		{
			section3.Blocks.Remove(item);
			if (block2 != null)
			{
				blockCollection.InsertAfter(block2, item);
				block2 = item;
			}
			else
			{
				blockCollection.Add(item);
			}
			if (firstInsertedBlock == null)
			{
				firstInsertedBlock = item;
			}
			lastInsertedBlock = item;
		}
	}
}
