using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace LoviSharp;

class Program
{
    static Task Main(string[] args)
    {
        var config = new Configuration();
        var fileHandler = new FileHandler();
        
        ConsoleKeyInfo keypress = new ConsoleKeyInfo();

        do
        {
            if (Console.KeyAvailable == true)
            {
                keypress = Console.ReadKey(true);
                fileHandler.ChangeFile(config.GetPathFromHotkey(keypress.KeyChar));
                Console.Clear();
            }
            
            var contents = fileHandler.Read(out bool fileRefreshed);
            if (fileRefreshed)
            {
                Console.Clear();
            }
            
            Console.Write(contents);

        } while (keypress.Key != ConsoleKey.Q);

        return Task.CompletedTask;
    }
}