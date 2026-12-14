using System;
using System.Windows.Media.Imaging;

namespace Ptc.Wpf;

public struct ImagePackagingInformation
{
	public Uri ImageSourceUri;

	public byte[] ImageOriginalStreamHash;

	public BitmapSource Image;

	public const string DefaultImageNameFormat = "Image{0}";

	public string ImageExtension;

	public string ImageNameFormat { get; set; }

	public string ImageId { get; set; }

	public string ImageName
	{
		get
		{
			if (string.IsNullOrEmpty(ImageNameFormat))
			{
				ImageNameFormat = "Image{0}";
			}
			return string.Format(ImageNameFormat, ImageId);
		}
	}
}
