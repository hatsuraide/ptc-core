using System.IO;
using System.Security.Cryptography;
using Ptc.Services;

namespace Ptc;

public interface IHashAlgorithmProvider : IService
{
	byte[] ComputeHash(Stream stream);

	byte[] ComputeHash(byte[] sourceBytes);

	HashAlgorithm GetDisposableHash();
}
