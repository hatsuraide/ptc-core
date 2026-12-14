using System;
using System.IO;
using Ptc.Services;

namespace Ptc.IO;

public class FileOperationsProvider : IFileOperationsProvider, IService
{
	public string CurrentDirectory
	{
		get
		{
			return Environment.CurrentDirectory;
		}
		set
		{
			Environment.CurrentDirectory = value;
		}
	}

	public bool IsConnected { get; set; }

	public bool FileExists(string fileName)
	{
		return File.Exists(fileName);
	}

	public bool DirectoryExists(string path)
	{
		return Directory.Exists(path);
	}

	public TextReader GetFileReader(string fileName)
	{
		return new StreamReader(fileName);
	}

	public TextWriter GetFileWriter(string fileName)
	{
		return new StreamWriter(fileName);
	}

	public TextWriter GetFileWriter(string path, bool appendFlag)
	{
		return new StreamWriter(path, appendFlag);
	}

	public string[] GetFiles(string path)
	{
		return Directory.GetFiles(path);
	}

	public string[] GetFiles(string path, string filter)
	{
		return Directory.GetFiles(path, filter);
	}

	public string[] GetDirectories(string path)
	{
		return Directory.GetDirectories(path);
	}

	public string[] GetDirectories(string path, string filter)
	{
		return Directory.GetDirectories(path, filter);
	}

	public Exception CreateDirectory(string directory)
	{
		try
		{
			Directory.CreateDirectory(directory);
		}
		catch (Exception result)
		{
			return result;
		}
		return null;
	}

	public string GetFullPath(string relativePath)
	{
		return Path.GetFullPath(relativePath);
	}

	public string GetExtension(string fileName)
	{
		return Path.GetExtension(fileName);
	}
}
