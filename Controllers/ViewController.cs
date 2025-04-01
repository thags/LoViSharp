using LoviSharp.Interfaces;

namespace LoviSharp.Controllers;

public class ViewController : IViewController
{

    public void View(string? view, bool refresh = false)
    {
        if (refresh)
            ClearView();
        
        if (string.IsNullOrEmpty(view))
            return;
        
        Console.Write(view);
    }
    
    private void ClearView()
    {
        Console.Clear();
    }
}