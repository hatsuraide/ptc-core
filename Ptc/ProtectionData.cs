using System;
using System.ComponentModel;
using Ptc.PersistentData;
using Ptc.Services;

namespace Ptc;

public class ProtectionData : INotifyPropertyChanged
{
	private readonly byte[] _EncryptedPassowrd;

	private readonly DateTime? _timestamp;

	private readonly ProtectionLevel _protectionLevel;

	public bool HasPassword => _EncryptedPassowrd.IsNotEmpty();

	public DateTime? Timestamp => _timestamp;

	public bool ShowTimestamp { get; private set; }

	public ProtectionLevel ProtectionLevel => _protectionLevel;

	public byte[] EncryptedPassword => _EncryptedPassowrd;

	public event PropertyChangedEventHandler PropertyChanged;

	public ProtectionData(string password, DateTime? timestamp, bool showTimestamp, ProtectionLevel protectionLevel)
	{
		_EncryptedPassowrd = (password.IsNullOrEmpty() ? null : AppServiceRegistry.GetService<IEncryptor>().Encrypt(password));
		_timestamp = timestamp;
		ShowTimestamp = showTimestamp;
		DebugTools.DevAssert(protectionLevel.IsProtected(), null);
		_protectionLevel = protectionLevel;
	}

	public ProtectionData(ProtectionDataType persistentData)
	{
		_EncryptedPassowrd = persistentData.Password;
		_timestamp = persistentData.Timestamp;
		ShowTimestamp = persistentData.ShowTimestamp;
		_protectionLevel = persistentData.ProtectionLevelWrapper;
	}

	public ProtectionData(ProtectionData protectionData, Version formatVersion)
	{
		_EncryptedPassowrd = AppServiceRegistry.GetService<IEncryptor>().UpdateEncryption(protectionData.EncryptedPassword, formatVersion);
		_timestamp = protectionData.Timestamp;
		ShowTimestamp = protectionData.ShowTimestamp;
		_protectionLevel = protectionData.ProtectionLevel;
	}

	public ProtectionDataType GetProtectionPersistentData()
	{
		return new ProtectionDataType
		{
			Password = _EncryptedPassowrd,
			TimestampWrapper = Timestamp,
			ShowTimestamp = ShowTimestamp,
			ProtectionLevelWrapper = ProtectionLevel
		};
	}
}
