namespace Ptc.PersistentData;

public class headerRegionCollectionSerializer : RegionCollectionSerializer<header>
{
	private header _header;

	public override string RootNodeName => "header";

	public override header RegionCollection
	{
		get
		{
			return _header ?? (_header = new header());
		}
		protected set
		{
			_header = value;
		}
	}

	public bool ConvertedFromMC14 => RegionCollection.HeaderConvertedFromMC14;
}
