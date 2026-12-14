using System;
using System.IO;
using System.Reflection;
using Ptc.IO;

namespace Ptc.VCard;

public class VCardFactory
{
	public static VCard GetInstance()
	{
		VCard vCard = null;
		string text = Path.Combine(FileUtils.GetAssemblyFolder(Assembly.GetEntryAssembly()), "Misc", "contact.vcf");
		Uri uri = new Uri(text);
		if (uri.IsFile)
		{
			text = uri.LocalPath;
		}
		using StreamReader streamReader = new StreamReader(text);
		return new VCard(streamReader.ReadToEnd());
	}
}
