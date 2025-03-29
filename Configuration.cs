using Newtonsoft.Json;

namespace LoviSharp;

public class Configuration
{
    private Settings config;

    public Configuration(string path = "")
    {
        if (string.IsNullOrEmpty(path))
        {
            var currentDir = Directory.GetCurrentDirectory();
            path = Path.Combine(path, "settings.json");
        }
        
        config = GetConfiguration(path);
    }
    
    private static Settings GetConfiguration(string path)
    {
        return JsonFileReader.Read<Settings>(path);
    }

    public string? GetPathFromHotkey(char key)
    {
        var matchingConfig = config.Folders.FirstOrDefault(f => f.Hotkey == key.ToString());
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