using System.IO;
using System.Windows.Media.Imaging;
using System.Xml;

namespace Ptc;

public interface IClipboard
{
	void Clear();

	string GetText();

	void SetText(string text);

	bool HasText();

	BitmapSource GetImage();

	bool HasImage();

	object GetPrimeObject();

	bool HasPrimeObject();

	XmlDocument GetXMLSpreadsheet();

	bool HasXMLSpreadsheet();

	string GetFormattedText(out string dataFormat, out bool isPlainText);

	Stream GetPrimeXamlStream();

	void SetSExpression(string sExpression);

	bool HasSExpression();

	string GetSExpression();
}
