using LoviSharp.Controllers;
using LoviSharp.Interfaces;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace LoviSharp;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        IConfigurationController config = new ConfigurationController();
        IFileController fileHandler = new FileController();
        IViewController view = new ViewController();
        var ct = new CancellationTokenSource();
        UserController con = new UserController(fileHandler, config, ct);

        Console.Clear();
        Console.CursorVisible = false;

        if (args.Length > 0)
        {
            var input = args[0];
            var isChar = char.TryParse(input, out var c);
            var folder = isChar ? config.GetPathFromHotkey(c) : config.GetPathFromName(input);

            if (!string.IsNullOrEmpty(folder))
                fileHandler.ChangeFile(folder);
        }

        con.StartInputListenerLoop();
        
        do
        {
            var fileUpdate = fileHandler.Read();
            view.View(fileUpdate);
            await Task.Delay(TimeSpan.FromMilliseconds(5));
        } while (!ct.IsCancellationRequested);
        
        Console.Clear();
        Environment.Exit(0);
    }
}