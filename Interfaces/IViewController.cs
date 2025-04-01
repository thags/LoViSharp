namespace LoviSharp.Interfaces;

public interface IViewController
{
    public void View(string? view, bool refresh = false);
}