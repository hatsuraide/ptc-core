using System;
using System.IO;
using System.IO.Packaging;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using Ptc.Wpf;

namespace Ptc.Serialization;

public class TextRangeExtended : System.Windows.Documents.TextRange
{
	private const string StylePattern = " style=\"(?<style>[^.\"]+)\"";

	public TextRangeExtended(TextPointer tpStart, TextPointer tpEnd)
		: base(tpStart, tpEnd)
	{
	}

	public new void Save(Stream st, string format, bool preserveTextElements)
	{
		if (format != DataFormats.XamlPackage)
		{
			base.Save(st, format, preserveTextElements);
		}
		else
		{
			SaveInternal(st, preserveTextElements);
		}
	}

	public void LoadInternal(Stream st)
	{
		MemoryStream memoryStream = new MemoryStream();
		st.CopyTo(memoryStream);
		bool isSysDefFont = Fonts.SystemFontFamilies.Contains(new FontFamily("Mathcad UniMath Prime"));
		bool isSysConFont = Fonts.SystemFontFamilies.Contains(new FontFamily("Mathcad UniMath"));
		string[] styleNames;
		using (Package package = Package.Open(memoryStream, FileMode.Open, FileAccess.ReadWrite))
		{
			Uri partUri = new Uri("/Xaml/Document.xaml", UriKind.Relative);
			PackagePart part = package.GetPart(partUri);
			string input;
			using (StreamReader streamReader = new StreamReader(part.GetStream()))
			{
				input = streamReader.ReadToEnd();
			}
			MatchCollection matchCollection = Regex.Matches(input, "<(Run|Ptc.Controls.Text:(SubscriptRun|SuperscriptRun))[^>]*>");
			styleNames = new string[matchCollection.Count];
			for (int i = 0; i < matchCollection.Count; i++)
			{
				MatchCollection matchCollection2 = Regex.Matches(matchCollection[i].Value, " style=\"(?<style>[^.\"]+)\"");
				if (matchCollection2.Count > 0)
				{
					styleNames[i] = matchCollection2[0].Groups["style"].Value;
				}
			}
			input = Regex.Replace(input, " style=\"(?<style>[^.\"]+)\"", "");
			using Stream stream = part.GetStream(FileMode.Create, FileAccess.Write);
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(input);
		}
		this.LoadWithCustomContext(memoryStream);
		if (styleNames.Length == 0)
		{
			return;
		}
		int i2 = 0;
		this.EnumerateRunsInRange().Each((Run run) =>
		{
			if (i2 < styleNames.Length && styleNames[i2].IsNotEmpty())
			{
				string text = styleNames[i2];
				TextElementAttachedProperties.SetStyleKey((DependencyObject)(object)run, text);
				if (run.FontFamily.Source.Contains("#"))
				{
					run.FontFamily = new FontFamily(new Uri("pack://application:,,,"), run.FontFamily.Source);
				}
				if (!isSysDefFont && run.FontFamily.Source.Equals("Mathcad UniMath Prime"))
				{
					run.FontFamily = new FontFamily(new Uri("pack://application:,,,"), "Ptc.Controls.Core;component/Fonts/#" + "Mathcad UniMath Prime");
				}
				if (!isSysConFont && run.FontFamily.Source.Equals("Mathcad UniMath"))
				{
					run.FontFamily = new FontFamily(new Uri("pack://application:,,,"), "Ptc.Controls.Core;component/Fonts/#" + "Mathcad UniMath");
				}
				run.Tag = text;
			}
			i2++;
		});
	}

	public void SaveInternal(Stream st, bool preserveTextElements)
	{
		MemoryStream memoryStream = new MemoryStream();
		base.Save((Stream)memoryStream, DataFormats.XamlPackage, preserveTextElements);
		using (Package package = Package.Open(memoryStream, FileMode.Open, FileAccess.ReadWrite))
		{
			Uri partUri = new Uri("/Xaml/Document.xaml", UriKind.Relative);
			PackagePart part = package.GetPart(partUri);
			string xamlText;
			using (StreamReader streamReader = new StreamReader(part.GetStream()))
			{
				xamlText = streamReader.ReadToEnd();
			}
			StringBuilder sb = new StringBuilder(xamlText);
			int j = 0;
			int jOffset = 0;
			this.EnumerateRunsInRange().Each((Run run) =>
			{
				string text = TextElementAttachedProperties.GetStyleKey((DependencyObject)(object)run) ?? ((string)run.Tag);
				string text2 = ((run is ICustomFontSizeOwner) ? (((object)run).GetType().Namespace + ":" + ((object)run).GetType().Name) : ((object)run).GetType().Name);
				string text3 = "<" + text2;
				j = xamlText.IndexOf(text3, j + 1, StringComparison.Ordinal);
				while (xamlText.Substring(j, "<Run> </Run>".Length) == "<Run> </Run>" && run.Text != " ")
				{
					j = xamlText.IndexOf(text3, j + 1, StringComparison.Ordinal);
				}
				if (!text.IsNullOrEmpty() && DebugTools.DevAssert(j > -1, null).Passed)
				{
					string text4 = " style=\"" + text + "\"";
					sb.Insert(j + jOffset + text3.Length, text4);
					jOffset += text4.Length;
				}
			});
			using StreamWriter streamWriter = new StreamWriter(part.GetStream(FileMode.Create, FileAccess.Write));
			streamWriter.Write(sb.ToString());
			streamWriter.Flush();
		}
		memoryStream.WriteTo(st);
	}

	public new void Load(Stream st, string format)
	{
		if (format != DataFormats.XamlPackage)
		{
			base.Load(st, format);
		}
		else
		{
			LoadInternal(st);
		}
	}
}
