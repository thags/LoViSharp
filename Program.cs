using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace LoviSharp;

class Program
{
    static Task Main(string[] args)
    {
        var config = new Configuration();
        var fileHandler = new FileHandler();
        var view = new ViewHandler();
        
        ConsoleKeyInfo keypress = new ConsoleKeyInfo();

        if (args.Length > 0)
        {
            var folder = config.GetPathFromName(args[0]);
            fileHandler.ChangeFile(folder);
        }

        do
        {
            string? contents;
            if (Console.KeyAvailable == true)
            {
                keypress = Console.ReadKey(true);

                if (keypress.Key is ConsoleKey.RightArrow or ConsoleKey.LeftArrow)
                {
                    if (keypress.Key == ConsoleKey.RightArrow)
                    {
                        fileHandler.IncrementXNewestFile(1);
                    }
                    else
                    {
                        fileHandler.IncrementXNewestFile(-1);
                    }
                }
                
                fileHandler.ChangeFile(config.GetPathFromHotkey(keypress.KeyChar));
            }
            
            contents = fileHandler.Read(out bool fileRefreshed);
            
            view.View(contents, fileRefreshed);

            Task.Delay(TimeSpan.FromSeconds(1));
        } while (keypress.Key != ConsoleKey.Q);

        return Task.CompletedTask;
    }
}