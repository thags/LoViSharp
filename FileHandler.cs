using System.Text;

namespace LoviSharp;

public class FileHandler
{
    private string _currentFilePath;
    private string _currentFileContents;

    public void ChangeFile(string folder)
    {
        if (folder == _currentFilePath
            )
            return;
        
        _currentFilePath = folder;
        _currentFileContents = "";
    }

    public string Read(out bool fileFullyRefreshed)
    {
        fileFullyRefreshed = false;
        if (string.IsNullOrEmpty(_currentFilePath))
        {
            return "";
        }
        
        try
        {
            if (string.IsNullOrEmpty(_currentFileContents))
            {
                _currentFileContents = ReadFullFile();
                fileFullyRefreshed = true;
                return _currentFileContents;
            }

            if (DeletionFromFileDetected())
            {
                fileFullyRefreshed = true;
                _currentFileContents = ReadFullFile();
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
    
    
}