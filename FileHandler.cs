using System.Text;

namespace LoviSharp;

public class FileHandler
{
    private string _currentFilePath;
    private string _currentFileContents;
    private int _xNewestFile = 0;

    public void ChangeFile(string folder = "")
    {
        if (string.IsNullOrEmpty(folder))
        {
            folder = Path.GetDirectoryName(_currentFilePath);
        }
        
        var oldFile = _currentFilePath;
        GetFileFromFolder(folder);
        if (_currentFilePath != oldFile)
            _currentFileContents = "";
    }

    public void IncrementXNewestFile(int x)
    {
        _xNewestFile += x;
        if (_xNewestFile < 0)
            _xNewestFile = 0;
        ChangeFile();
    }

    public string Read(out bool fileFullyRefreshed)
    {
        fileFullyRefreshed = false;
        if (string.IsNullOrEmpty(_currentFilePath) )
        {
            return "";
        }
        
        try
        {
            if (string.IsNullOrEmpty(_currentFileContents)
                || DeletionFromFileDetected())
            {
                _currentFileContents = ReadFullFile();
                fileFullyRefreshed = true;
                return _currentFileContents;
            }

            return ReadTail();
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    private bool DeletionFromFileDetected()
    {
        using FileStream fs = File.Open(_currentFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        if (fs.Length < _currentFileContents.Length)
            return true;
        
        return false;
    }
    
    private string ReadTail()
    {
        using FileStream fs = File.Open(_currentFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        fs.Seek(_currentFileContents.Length, SeekOrigin.Begin);
        byte[] bytes = new byte[fs.Length - _currentFileContents.Length];
        fs.ReadExactly(bytes);
        string stringFromBytes = Encoding.Default.GetString(bytes);
        _currentFileContents += stringFromBytes;
        return stringFromBytes;
    }

    private string ReadFullFile()
    {
        try
        {
            var contents = File.ReadAllText(_currentFilePath);
            return contents;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    private void GetFileFromFolder(string folder)
    {
        DirectoryInfo di = new DirectoryInfo(folder);
        var maxFiles = di.GetFiles().Length - 1;
        if (_xNewestFile > maxFiles) _xNewestFile = maxFiles;
        var file = di.GetFiles().OrderByDescending(f => f.CreationTime).ToList()[_xNewestFile];
        _currentFilePath = file.FullName;
    }
}