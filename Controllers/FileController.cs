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
    private string? _currentFileName;
    private long _lastFileReadLength = 0;
    private int _xNewestFile = 0;
    private FileInfo[]? _cachedFiles;
    private DateTime _lastCacheUpdate;
    private bool _readLock = false;

    public void ChangeFile(string? folder = "")
    {
        _readLock = true;
        if (string.IsNullOrEmpty(folder) && !string.IsNullOrEmpty(_currentFilePath))
            folder = Path.GetDirectoryName(_currentFilePath);
        
        if (folder is null)
            throw new Exception($"Folder was null, and no valid path to {_currentFilePath} found.");

        var isNewFolder = _currentFolder != folder;
        var newFile = GetFileFromFolder(folder, isNewFolder);
        if (isNewFolder)
            _xNewestFile = 0;
        
        if (!string.IsNullOrEmpty(newFile))
        {
            _currentFolder = folder;
            _currentFilePath = newFile;
        }

        _readLock = false;
    }

    public void IncrementXNewestFile(int x)
    {
        _readLock = true;
        _xNewestFile += x;
        if (_xNewestFile < 0)
            _xNewestFile = 0;
        ChangeFile();
        _readLock = false;
    }

    public FileDTO Read()
    {
        var file = new FileDTO()
        {
            FileName = _currentFileName,
            Refresh = _lastFilePath != _currentFilePath,
            XNewest = _xNewestFile
        };

        if (_readLock)
            return file;

        _readLock = true;
        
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

        file.XNewest = _xNewestFile;
        file.Contents = Encoding.Default.GetString(bytes);

        _readLock = false;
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
        _currentFileName = file.Name;
        
        return file.FullName;
    }
}