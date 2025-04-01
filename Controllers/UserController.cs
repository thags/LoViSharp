using System.Timers;
using LoviSharp.Interfaces;

namespace LoviSharp.Controllers;

public class UserController
{
    private readonly IFileController _file;
    private readonly CancellationTokenSource _ct;
    private readonly IConfigurationController _config;
    private static System.Timers.Timer aTimer;
    
    public UserController(IFileController file, IConfigurationController config, CancellationTokenSource ct)
    {
        _file = file;
        _config = config;
        _ct = ct;
    }

    public void StartInputListenerLoop()
    {
        SetTimer();
    }
    
    private void InputListener(object? source, ElapsedEventArgs e)
    {
            if (Console.KeyAvailable)
            {
                var keyPress = Console.ReadKey(true);
                switch (keyPress.Key)
                {
                    case ConsoleKey.Q:
                        aTimer.Enabled = false;
                        _ct.Cancel();
                        return;
                    case ConsoleKey.LeftArrow:
                        _file.IncrementXNewestFile(1);
                        return;
                    case ConsoleKey.RightArrow:
                        _file.IncrementXNewestFile(-1);
                        return;
                    default:
                        var hotkeyFolder = _config.GetPathFromHotkey(keyPress.KeyChar);
                        if (string.IsNullOrEmpty(hotkeyFolder)) return;
                        _file.ChangeFile(hotkeyFolder);
                        return;
                }
            }
    }
   
    private void SetTimer()
    {
        aTimer = new System.Timers.Timer(TimeSpan.FromMilliseconds(5));
        aTimer.Elapsed += InputListener;
        aTimer.AutoReset = true;
        aTimer.Enabled = true;
    }
}