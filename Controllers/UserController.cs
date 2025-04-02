using System.Timers;
using LoviSharp.Interfaces;
using Timer = System.Timers.Timer;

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
        SetTimer();
    }
    
    private void InputListener(object? source, ElapsedEventArgs e)
    {
        if (!Console.KeyAvailable) return;
        
        var keyPress = Console.ReadKey(true);
        switch (keyPress.Key)
        {
            case ConsoleKey.Q:
                _ct.Cancel();
                return;
            case ConsoleKey.LeftArrow:
                _file.IncrementXNewestFile(1);
                return;
            case ConsoleKey.RightArrow:
                _file.IncrementXNewestFile(-1);
                return;
            case ConsoleKey.N:
                _file.IncrementXNewestFile(int.MinValue);
                return;
            case ConsoleKey.O:
                _file.IncrementXNewestFile(int.MaxValue);
                return;
            default:
                var hotkeyFolder = _config.GetPathFromHotkey(keyPress.KeyChar);
                if (string.IsNullOrEmpty(hotkeyFolder)) return;
                _file.ChangeFile(hotkeyFolder);
                return;
        }
    }
   
    private void SetTimer()
    {
        var timer = new Timer(TimeSpan.FromMilliseconds(5));
        _ct.Token.Register(() => timer.Stop());
        timer.Elapsed += InputListener;
        timer.AutoReset = true;
        timer.Enabled = true;
    }
}