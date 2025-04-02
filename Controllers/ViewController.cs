using LoviSharp.DTOs;
using LoviSharp.Interfaces;

namespace LoviSharp.Controllers;

public class ViewController : IViewController
{
    public void View(FileDTO file)
    {
        if (file.Refresh)
        {
            ClearView();
        }

        if (string.IsNullOrEmpty(file.Contents))
            return;
        
        Console.Write(file.Contents);

        Console.Title = Title(file);
    }

    private static string Title(FileDTO file)
    {
        var title = "";
        if (!string.IsNullOrEmpty(file.FileName))
            title += file.FileName;

        if (file.XNewest is not null)
            title += $" - {file.XNewest}";

        return title;
    }
    
    private static void ClearView()
    {
        Console.Clear();
    }
}