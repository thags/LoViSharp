using LoviSharp.Interfaces;

namespace LoviSharp.Controllers;

public class UserController
{
    private readonly IFileController _file;
    private readonly CancellationTokenSource _ct;
    private readonly IConfigurationController _config;
    
    public UserController(IFileController file, IConfigurationController config, CancellationTokenSource ct)
    {
        _file = file;
        _config = config;
        _ct = ct;
    }

    public void StartInputListenerLoop()
    {
        _ = Task.Run(InputListener);
    }
    
    private async Task InputListener()
    {
        do
        {
            if (Console.KeyAvailable)
            {
                var keyPress = Console.ReadKey(true);
                switch (keyPress.Key)
                {
                    case ConsoleKey.Q:
                        await _ct.CancelAsync();
                        return;
                    case ConsoleKey.LeftArrow:
                        _file.IncrementXNewestFile(-1);
                        continue;
                    case ConsoleKey.RightArrow:
                        _file.IncrementXNewestFile(1);
                        continue;
                    default:
                        var hotkeyFolder = _config.GetPathFromHotkey(keyPress.KeyChar);
                        if (string.IsNullOrEmpty(hotkeyFolder)) continue;
                        _file.ChangeFile(hotkeyFolder);
                        continue;
                }
            }
            await Task.Delay(TimeSpan.FromSeconds(1));
        } while (!_ct.IsCancellationRequested);
    }
}