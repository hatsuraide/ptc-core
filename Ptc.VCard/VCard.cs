using System;
using System.Collections.Generic;

namespace Ptc.VCard;

public class VCard
{
	private static readonly string[] Newline = new string[1] { "\r\n" };

	public string Version { get; private set; }

	public string FormattedName { get; private set; }

	public Name Name { get; private set; }

	public string Title { get; private set; }

	public string Organization { get; private set; }

	public Address DeliveryAddress { get; private set; }

	public string AddressLabel { get; private set; }

	public Telephone[] TelephoneList { get; private set; }

	public string PrimaryPhone
	{
		get
		{
			if (TelephoneList != null)
			{
				Telephone[] telephoneList = TelephoneList;
				for (int i = 0; i < telephoneList.Length; i++)
				{
					Telephone telephone = telephoneList[i];
					if (telephone.IsVoice)
					{
						return telephone.Number;
					}
				}
			}
			return null;
		}
	}

	public string PrimaryFax
	{
		get
		{
			if (TelephoneList != null)
			{
				Telephone[] telephoneList = TelephoneList;
				for (int i = 0; i < telephoneList.Length; i++)
				{
					Telephone telephone = telephoneList[i];
					if (telephone.IsFax)
					{
						return telephone.Number;
					}
				}
			}
			return null;
		}
	}

	public string Email { get; private set; }

	public string Url { get; private set; }

	public string SafeUrl
	{
		get
		{
			if (Url == null)
			{
				return null;
			}
			string result = null;
			try
			{
				Uri uri = ((Url.ToLowerInvariant().IndexOf("://") > 0) ? new Uri(Url) : new Uri("http://" + Url));
				string scheme = uri.Scheme;
				if (scheme == "http" || scheme == "https")
				{
					result = Uri.EscapeUriString(uri.ToString());
				}
			}
			catch (Exception)
			{
			}
			return result;
		}
	}

	public byte[] Photo { get; private set; }

	public VCard(string vCardString)
	{
		foreach (string vCardStringLine in GetVCardStringLines(vCardString))
		{
			VCardContentLine vCardContentLine = new VCardContentLine(vCardStringLine);
			switch (vCardContentLine.Name)
			{
			case "VERSION":
				Version = vCardContentLine.Value;
				break;
			case "FN":
				FormattedName = vCardContentLine.Value;
				break;
			case "N":
				Name = new Name
				{
					FamilyName = vCardContentLine.GetValue(0),
					GivenName = vCardContentLine.GetValue(1),
					AdditionalNames = vCardContentLine.GetValue(2),
					HonorificPrefixes = vCardContentLine.GetValue(3),
					HonorificSuffixes = vCardContentLine.GetValue(4)
				};
				break;
			case "TITLE":
				Title = vCardContentLine.Value;
				break;
			case "ORG":
				Organization = vCardContentLine.Value;
				break;
			case "ADR":
				DeliveryAddress = new Address
				{
					POBox = vCardContentLine.GetValue(0),
					ExtendedAddress = vCardContentLine.GetValue(1),
					StreetAddress = vCardContentLine.GetValue(2),
					City = vCardContentLine.GetValue(3),
					StateOrProvince = vCardContentLine.GetValue(4),
					PostalCode = vCardContentLine.GetValue(5),
					CountryName = vCardContentLine.GetValue(6)
				};
				break;
			case "TEL":
			case "X-MS-TEL":
			{
				bool flag = vCardContentLine.GetParam("FAX") != null;
				Telephone telephone = new Telephone
				{
					IsFax = flag,
					IsVoice = !flag,
					Number = vCardContentLine.Value,
					Type = Telephone.Types.Work
				};
				if (TelephoneList == null)
				{
					TelephoneList = new Telephone[1];
					TelephoneList[0] = telephone;
					break;
				}
				Telephone[] array = new Telephone[TelephoneList.Length + 1];
				for (int i = 0; i < TelephoneList.Length; i++)
				{
					array[i] = TelephoneList[i];
				}
				array[TelephoneList.Length] = telephone;
				TelephoneList = array;
				break;
			}
			case "EMAIL":
				Email = vCardContentLine.Value;
				break;
			case "URL":
				Url = vCardContentLine.Value;
				break;
			case "LABEL":
				AddressLabel = vCardContentLine.Value;
				break;
			case "PHOTO":
				Photo = Convert.FromBase64String(vCardContentLine.Value);
				break;
			}
		}
	}

	private static IEnumerable<string> GetVCardStringLines(string vCardString)
	{
		string[] array = vCardString.Replace("\r\n ", "").Replace("\r\n\t", "").Split(Newline, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length && array[i] != null; i++)
		{
			if (array[i].Contains("ENCODING=QUOTED-PRINTABLE") && array[i].EndsWith("=") && i + 1 < array.Length)
			{
				array[i] = array[i].Substring(0, array[i].Length - 1) + array[i + 1];
				for (int j = i + 1; j < array.Length - 1; j++)
				{
					array[j] = array[j + 1];
				}
				i--;
			}
		}
		return array;
	}
}
