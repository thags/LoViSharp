using LoviSharp.DTOs;
using LoviSharp.Interfaces;

namespace LoviSharp.Controllers;

public class ViewController : IViewController
{
    private string? _lastFileName;

    public void View(FileDTO file)
    {
        if (file.Refresh || _lastFileName != file.FileName)
        {
            ClearView();
            _lastFileName = file.FileName;
        }

        if (string.IsNullOrEmpty(file.Contents))
            return;

        var lines = file.Contents.Split("\n");
        var linesLen = lines.Length;
        for (int i = 0; i < lines.Length; i++)
        {
            var s = $"{CalculatedSpaces(linesLen, i)}{i}: {lines[i]}";
            Console.WriteLine(s);
        }

        Console.Title = Title(file);
    }

    private static string CalculatedSpaces(int largest, int current)
    {
        var largestLen = largest.ToString().Length;
        var currentLen = current.ToString().Length;
        return new string(' ', largest.ToString().Length - current.ToString().Length);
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
