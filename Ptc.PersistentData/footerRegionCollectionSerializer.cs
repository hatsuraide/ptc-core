namespace Ptc.PersistentData;

public class footerRegionCollectionSerializer : RegionCollectionSerializer<footer>
{
	private footer _footer;

	public override string RootNodeName => "footer";

	public override footer RegionCollection
	{
		get
		{
			return _footer ?? (_footer = new footer());
		}
		protected set
		{
			_footer = value;
		}
	}

	public bool ConvertedFromMC14 => RegionCollection.FooterConvertedFromMC14;
}
