using Newtonsoft.Json;

namespace LoviSharp;

public class Configuration
{
    private readonly Settings _config;

    public Configuration(string path = "")
    {
        if (string.IsNullOrEmpty(path))
        {
            var currentDir = Directory.GetCurrentDirectory();
            path = Path.Combine(path, "settings.json");
        }
        
        _config = GetConfiguration(path);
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

    public string GetPathFromHotkey(char key)
    {
        var matchingConfig = _config.Folders.FirstOrDefault(f => f.Hotkey == key.ToString());
        return matchingConfig == null ? "" : matchingConfig.Filepath;
    }

    public string GetPathFromName(string name)
    {
        var matchingConfig = _config.Folders.FirstOrDefault(f => f.Name == name);
        return matchingConfig == null ? "" : matchingConfig.Filepath;
    }
}

    public class Folder
    {
        [JsonProperty("name")]
        public string Name;

        [JsonProperty("filepath")]
        public string Filepath;

        [JsonProperty("hotkey")]
        public string Hotkey;
    }

    public class Settings
    {
        [JsonProperty("folders")]
        public List<Folder> Folders;
    }