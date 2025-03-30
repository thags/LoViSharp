using System.Text;

namespace LoviSharp;

public class ViewHandler
{
    private StringBuilder _currentView = new StringBuilder();

    public void View(string view, bool refresh = false)
    {
        if (string.IsNullOrEmpty(view))
        {
            return;
        }
        
        if (refresh)
        {
            ClearView();
        }
        
        _currentView.Append(view);
        Console.Write(_currentView.ToString());
    }
    
    private void ClearView()
    {
        _currentView.Clear();
        Console.Clear();
    }
}