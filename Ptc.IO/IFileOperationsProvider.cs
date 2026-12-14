using System;
using System.IO;
using Ptc.Services;

namespace Ptc.IO;

public interface IFileOperationsProvider : IService
{
	string CurrentDirectory { get; set; }

	bool FileExists(string fileName);

	bool DirectoryExists(string path);

	TextReader GetFileReader(string fileName);

	TextWriter GetFileWriter(string fileName);

	TextWriter GetFileWriter(string path, bool appendFlag);

	string[] GetFiles(string path);

	string[] GetFiles(string path, string filter);

	string[] GetDirectories(string path);

	string[] GetDirectories(string path, string filter);

	Exception CreateDirectory(string directory);

	string GetFullPath(string relativePath);

	string GetExtension(string fileName);
}
