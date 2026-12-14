using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Ptc.License;
using Ptc.Services;

namespace Ptc;

public class Encryptor : IEncryptor, IService
{
	private readonly ICryptoTransform _cryptoTransformer;

	private SortedDictionary<Version, ICryptoTransform> _legacyDecryptorsDictionary;

	public bool IsConnected { get; set; }

	public Encryptor(ILicenseManager licenseManager)
	{
		_cryptoTransformer = new AesCryptoServiceProvider().CreateEncryptor(licenseManager.GetEncryptionKey(EncryptorVersion.Current), licenseManager.GetEncryptionInitVector(EncryptorVersion.Current));
		DebugTools.DevAssert(_cryptoTransformer.CanReuseTransform, null);
		_legacyDecryptorsDictionary = new SortedDictionary<Version, ICryptoTransform> { 
		{
			new Version(11, 0, 0, 0),
			new TripleDESCryptoServiceProvider().CreateDecryptor(licenseManager.GetEncryptionKey(EncryptorVersion.PrePrime11), licenseManager.GetEncryptionInitVector(EncryptorVersion.PrePrime11))
		} };
		DebugTools.DevAssert(_legacyDecryptorsDictionary.First().Value.CanReuseTransform, null);
	}

	public byte[] Encrypt(string data)
	{
		return Encrypt(_cryptoTransformer, data);
	}

	internal static byte[] Encrypt(ICryptoTransform encryptor, string data)
	{
		if (data.IsNullOrEmpty())
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
		byte[] bytes = new UTF8Encoding().GetBytes(data);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return memoryStream.ToArray();
	}

	internal static string Decrypt(ICryptoTransform decryptor, byte[] encryptedData)
	{
		if (encryptedData.IsNullOrEmpty())
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(encryptedData, 0, encryptedData.Length);
		memoryStream.Flush();
		memoryStream.Seek(0L, SeekOrigin.Begin);
		using CryptoStream stream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
		using StreamReader streamReader = new StreamReader(stream);
		return streamReader.ReadToEnd();
	}

	public bool MatchesEncrypted(byte[] encryptedData, string data)
	{
		return encryptedData.SequenceEqual(Encrypt(data));
	}

	public bool ShouldUpdateEncryption(Version formatVersion)
	{
		Version key = _legacyDecryptorsDictionary.LastOrDefault().Key;
		return formatVersion.CompareTo(key) <= 0;
	}

	public byte[] UpdateEncryption(byte[] encryptedData, Version formatVersion)
	{
		ICryptoTransform decryptorForVersion = GetDecryptorForVersion(formatVersion);
		if (decryptorForVersion == null)
		{
			return encryptedData;
		}
		return Encrypt(Decrypt(decryptorForVersion, encryptedData));
	}

	private ICryptoTransform GetDecryptorForVersion(Version formatVersion)
	{
		return _legacyDecryptorsDictionary?.FirstOrDefault((KeyValuePair<Version, ICryptoTransform> el) => formatVersion.CompareTo(el.Key) <= 0).Value;
	}
}
