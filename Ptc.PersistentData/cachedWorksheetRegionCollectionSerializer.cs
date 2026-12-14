namespace Ptc.PersistentData;

public class cachedWorksheetRegionCollectionSerializer : RegionCollectionSerializer<cachedWorksheetType>
{
	private cachedWorksheetType _cachedWorksheet;

	public override string RootNodeName => "cachedWorksheet";

	public override cachedWorksheetType RegionCollection
	{
		get
		{
			return _cachedWorksheet ?? (_cachedWorksheet = new cachedWorksheetType());
		}
		protected set
		{
			_cachedWorksheet = value;
		}
	}
}
