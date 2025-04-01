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

        if (args.Length > 0)
        {
            var folder = config.GetPathFromName(args[0]);
            fileHandler.ChangeFile(folder);
        }

        con.StartInputListenerLoop();
        
        do
        {
            var fileUpdate = fileHandler.Read();
            view.View(fileUpdate.Contents, fileUpdate.Refresh);
            await Task.Delay(TimeSpan.FromMilliseconds(5));
        } while (!ct.IsCancellationRequested);
        
        Console.Clear();
        Environment.Exit(0);
    }
}