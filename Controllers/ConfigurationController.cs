using LoviSharp.Interfaces;
using LoviSharp.Models;
using Newtonsoft.Json;

namespace LoviSharp.Controllers;

public class ConfigurationController : IConfigurationController
{
    private readonly Settings _config;

    public ConfigurationController(string path = "")
    {
        if (string.IsNullOrEmpty(path))
        {
            var currentDir = AppDomain.CurrentDomain.BaseDirectory;
            path = Path.Combine(currentDir, "settings.json");
        }

        if (!Path.Exists(path))
            throw new Exception($"settings.json at {path} does not exist");
        
        _config = GetConfiguration(path);
        
        if (_config is null)
            throw new Exception("Settings are configured improperly");
    }
    
    public string GetPathFromHotkey(char key)
    {
        var matchingConfig = _config.Folders!.FirstOrDefault(f => f.Hotkey == key.ToString());
        return matchingConfig == null ? "" : matchingConfig.Filepath;
    }

    public string GetPathFromName(string name)
    {
        var matchingConfig = _config.Folders!.FirstOrDefault(f => f.Name == name);
        return matchingConfig == null ? "" : matchingConfig.Filepath;
    }
    
    private static Settings GetConfiguration(string path)
    {
        var contents = File.ReadAllText(path);
        var settings = JsonConvert.DeserializeObject<Settings>(contents);
        if (settings == null)
        {
            throw new FileNotFoundException($"Settings file at {path} not found");
        }
        
        return settings;
    }

}