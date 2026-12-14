using System;
using System.IO;
using System.Security.Cryptography;
using Ptc.Services;

namespace Ptc;

public class HashAlgorithmProvider : IHashAlgorithmProvider, IService, IDisposable
{
	private static HashAlgorithm _hashAlgorithm;

	private static HashAlgorithm Sha256Service
	{
		get
		{
			if (_hashAlgorithm != null)
			{
				_hashAlgorithm.Initialize();
			}
			else
			{
				_hashAlgorithm = CreateHash();
			}
			return _hashAlgorithm;
		}
	}

	public bool IsConnected { get; set; }

	private static HashAlgorithm CreateHash()
	{
		try
		{
			return SHA256.Create();
		}
		catch (Exception)
		{
			DebugTools.FailAssertion(null, Array.Empty<object>());
			return new SHA256Managed();
		}
	}

	public byte[] ComputeHash(Stream stream)
	{
		return Sha256Service.ComputeHash(stream);
	}

	public byte[] ComputeHash(byte[] sourceBytes)
	{
		return Sha256Service.ComputeHash(sourceBytes);
	}

	public HashAlgorithm GetDisposableHash()
	{
		return CreateHash();
	}

	public void Dispose()
	{
		if (_hashAlgorithm != null)
		{
			_hashAlgorithm.Dispose();
			_hashAlgorithm = null;
		}
	}
}
