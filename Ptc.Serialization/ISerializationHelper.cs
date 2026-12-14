using System;
using System.Collections.Generic;
using System.Windows;
using Ptc.Xml;

namespace Ptc.Serialization;

public interface ISerializationHelper
{
	string ApplicationName { get; set; }

	Version AppVersion { get; set; }

	string Release { get; set; }

	Version FormatVersion { get; set; }

	string EngineVersion { get; set; }

	IDictionary<SchemasManager.SchemaNameEnum, Version> SerializedSchemaVersions { get; }

	bool ErrorsOccurredWhenLoadingRegions { get; }

	IList<IRegionPersistentData> MainRegions { get; set; }

	IList<IRegionPersistentData> HeaderRegions { get; set; }

	IList<IRegionPersistentData> FooterRegions { get; set; }

	IList<IRegionPersistentData> FirstPageHeaderRegions { get; set; }

	IList<IRegionPersistentData> FirstPageFooterRegions { get; set; }

	long GetRegionId(UIElement region);

	void AssignNextRegionId(UIElement region);

	long GetNextRegionId();

	void SetRegionId(UIElement region, long regionId);

	void CleanSerializerTempData(IList<UIElement> regions);

	UIElement GetRegionById(IEnumerable<UIElement> regions, long value);

	void Reset();

	void AddImagePath(string imageType, byte[] imageHash, Pair<string, Uri> imagePath);

	Pair<string, Uri> GetImagePath(string imageType, byte[] imageHash);

	Pair<string, Uri> GetCachedWorksheetPath(Pair<string, DateTime> fullFilePathAndTimeStamp);

	void AddCachedPartPath(Pair<string, DateTime> fullFilePathAndTimeStamp, Pair<string, Uri> includePath);

	void InitializeForWrite(string appName);
}
