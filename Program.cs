using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace LoviSharp;

class Program
{
    static Task Main(string[] args)
    {
        var settings = Configuration.GetConfiguration();
        
        ConsoleKeyInfo keypress = new ConsoleKeyInfo();
        var hotkeys = settings.Folders.Select(f => f.Hotkey);
        var currentFileContents = string.Empty;
        var currentFolder = string.Empty;
        bool folderChanged = true;

        do
        {
            if (Console.KeyAvailable == true)
            {
                keypress = Console.ReadKey(true);
            }

            var hotkeyFolder = settings.Folders.FirstOrDefault(f => f.Hotkey == keypress.KeyChar.ToString());

        if (hotkeyFolder != null && folderChanged == true)
            {
                folderChanged = false;
                Console.Clear();
                currentFolder = hotkeyFolder.Filepath;
                currentFileContents = FileHandler.ReadFile(currentFolder);
                Console.Write(currentFileContents);
            }
            else if (hotkeyFolder != null)
            {
                var newContents = FileHandler.ReadFile(currentFolder);
                var diff = newContents.Length - currentFileContents.Length;
                if (diff > 0)
                {
                    var tail = newContents.Substring(newContents.Length - diff);
                    currentFileContents += tail;
                    Console.Write(tail);
                }
            }
            
            
        } while (keypress.Key != ConsoleKey.Q);

        return Task.CompletedTask;
    }
}