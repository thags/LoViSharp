using LoviSharp.Controllers;
using LoviSharp.Interfaces;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace LoviSharp;

internal static class Program
{
    private static void Main(string[] args)
    {
        IConfigurationController config = new ConfigurationController();
        IFileController fileHandler = new FileController();
        IViewController view = new ViewController();
        var ct = new CancellationTokenSource();
        UserController con = new UserController(fileHandler, config, ct); 

        //ConsoleKeyInfo keypress = new ConsoleKeyInfo();

        if (args.Length > 0)
        {
            var folder = config.GetPathFromName(args[0]);
            fileHandler.ChangeFile(folder);
        }

        do
        {
            con.StartInputListenerLoop();
            var fileUpdate = fileHandler.Read();
            view.View(fileUpdate.Contents, fileUpdate.Refresh);
        } while (!ct.IsCancellationRequested);
    }
}