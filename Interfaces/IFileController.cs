using LoviSharp.DTOs;

namespace LoviSharp.Interfaces;

public interface IFileController
{
    public void ChangeFile(string? folder = null);
    public void IncrementXNewestFile(int x);
    public FileDTO Read();
}