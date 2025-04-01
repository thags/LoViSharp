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
    private string? _currentFolder;
    private long _lastFileReadLength = 0;
    private int _xNewestFile = 0;
    private FileInfo[]? _cachedFiles;
    private DateTime _lastCacheUpdate;

    public void ChangeFile(string? folder = "")
    {
        if (string.IsNullOrEmpty(folder) && !string.IsNullOrEmpty(_currentFilePath))
            folder = Path.GetDirectoryName(_currentFilePath);
        
        if (folder is null)
            throw new Exception($"Folder was null, and no valid path to {_currentFilePath} found.");
        
        var newFile = GetFileFromFolder(folder, _currentFolder != folder);
        if (!string.IsNullOrEmpty(newFile))
        {
            _currentFolder = folder;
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
            _xNewestFile = 0;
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
    
    private string GetFileFromFolder(string folder, bool refreshCache)
    {
        if (_cachedFiles is null || refreshCache || _lastCacheUpdate.Subtract(DateTime.Now) > TimeSpan.FromMinutes(5))
        {
            var di = new DirectoryInfo(folder);
            _cachedFiles = di.GetFiles().OrderByDescending(f => f.CreationTime).ToArray();
            _lastCacheUpdate = DateTime.Now;
        }
        
        if (_xNewestFile > _cachedFiles.Length - 1) _xNewestFile = _cachedFiles.Length - 1;
        var file = _cachedFiles[_xNewestFile];
        return file.FullName;
    }
}