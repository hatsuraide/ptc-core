using System;
using Ptc.Services;

namespace Ptc;

public interface IEncryptor : IService
{
	byte[] Encrypt(string data);

	bool MatchesEncrypted(byte[] encryptedData, string data);

	bool ShouldUpdateEncryption(Version formatVersion);

	byte[] UpdateEncryption(byte[] encryptedData, Version formatVersion);
}
