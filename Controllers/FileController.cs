using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading.Channels;
using LoviSharp.DTOs;
using LoviSharp.Interfaces;

namespace LoviSharp.Controllers;

public class FileController : IFileController
{
    private string? _currentFilePath;
    private string? _lastFilePath;
    private long _lastFileReadLength = 0;
    private int _xNewestFile = 0;

    public void ChangeFile(string? folder = "")
    {
        if (string.IsNullOrEmpty(folder) && !string.IsNullOrEmpty(_currentFilePath))
            folder = Path.GetDirectoryName(_currentFilePath);
        
        if (folder is null)
            throw new Exception($"Folder was null, and no valid path to {_currentFilePath} found.");
        
        var newFile = GetFileFromFolder(folder);
        if (!string.IsNullOrEmpty(newFile))
        {
            _currentFilePath = newFile;
        }
    }

    public void IncrementXNewestFile(int x)
    {
        _xNewestFile += x;
        if (_xNewestFile < 0)
            _xNewestFile = 0;
        ChangeFile();
    }

    public FileDTO Read()
    {
        var file = new FileDTO()
        {
            Refresh = _lastFilePath != _currentFilePath
        };
        
        if (string.IsNullOrEmpty(_currentFilePath))
        {
            return file;
        }
        
        using var fs = File.Open(_currentFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        var thisFileLength = fs.Length;
        if (thisFileLength < _lastFileReadLength || file.Refresh)
        {
            file.Refresh = true;
            _lastFileReadLength = 0;
        }

        fs.Seek(_lastFileReadLength, SeekOrigin.Begin);
        var bytes = new byte[thisFileLength - _lastFileReadLength];
        fs.ReadExactly(bytes);
        fs.Close();
        
        _lastFileReadLength = thisFileLength;
        _lastFilePath = _currentFilePath;

        file.Contents = Encoding.Default.GetString(bytes);

        return file;
    }
    
    private string GetFileFromFolder(string folder)
    {
        var di = new DirectoryInfo(folder);
        var maxFiles = di.GetFiles().Length - 1;
        if (_xNewestFile > maxFiles) _xNewestFile = maxFiles;
        var file = di.GetFiles().OrderByDescending(f => f.CreationTime).ToList()[_xNewestFile];
        return file.FullName;
    }
}