using System;
using System.IO.Packaging;
using System.Reflection;
using System.Windows.Markup;

namespace Ptc.Core;

public static class ParserContextFactory
{
	private static readonly XamlTypeMapper _xamlMapper;

	static ParserContextFactory()
	{
		_xamlMapper = new XamlTypeMapper(Array.Empty<string>());
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				if (!assembly.IsDynamic && !assembly.FullName.StartsWith("System") && !assembly.FullName.StartsWith("Microsoft"))
				{
					string name = assembly.GetName().Name;
					_xamlMapper.AddMappingProcessingInstruction("clr-namespace:;assembly=" + name, "", name);
				}
			}
			catch
			{
			}
		}
	}

	public static ParserContext Create()
	{
		return new ParserContext
		{
			XamlTypeMapper = _xamlMapper
		};
	}

	public static ParserContext Create(Uri packageUri, Uri partUri)
	{
		ParserContext parserContext = Create();
		parserContext.BaseUri = PackUriHelper.Create(packageUri, partUri);
		return parserContext;
	}
}
