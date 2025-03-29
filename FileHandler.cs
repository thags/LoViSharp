using System.Text;

namespace LoviSharp;

public static class FileHandler
{
    public static string ReadTail(string filename)
    {
        try
        {
            using (FileStream fs = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                // Seek 1024 bytes from the end of the file
                fs.Seek(-1024, SeekOrigin.End);
                // read 1024 bytes
                byte[] bytes = new byte[1024];
                fs.Read(bytes, 0, 1024);
                // Convert bytes to string
                string s = Encoding.Default.GetString(bytes);
                // and output to console
                return s;
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public static string ReadFile(string filename)
    {
        try
        {
            var contents = File.ReadAllText(filename);
            return contents;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
    
}