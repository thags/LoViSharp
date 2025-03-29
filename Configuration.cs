using Newtonsoft.Json;

namespace LoviSharp;

public class Configuration
{
    public static Settings GetConfiguration()
    {
        var currentPath = Directory.GetCurrentDirectory();
        var settingsFile = Path.Combine(currentPath, "settings.json");
        return JsonFileReader.Read<Settings>(settingsFile);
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