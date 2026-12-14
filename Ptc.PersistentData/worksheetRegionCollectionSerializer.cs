using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

public class worksheetRegionCollectionSerializer : RegionCollectionSerializer<worksheet>
{
	private worksheet _worksheet;

	public override string RootNodeName => "worksheet";

	public override worksheet RegionCollection
	{
		get
		{
			return _worksheet ?? (_worksheet = new worksheet());
		}
		protected set
		{
			_worksheet = value;
		}
	}

	public bool ConvertedFromMC14 => RegionCollection.WorksheetConvertedFromMC14;

	public worksheetMessageIdType MsgId => RegionCollection.MsgId;
}
