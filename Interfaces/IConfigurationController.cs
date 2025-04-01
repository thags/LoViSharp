using LoviSharp.Controllers;

namespace LoviSharp.Interfaces;

public interface IConfigurationController
{
   public string GetPathFromHotkey(char key);
   public string GetPathFromName(string name);
}