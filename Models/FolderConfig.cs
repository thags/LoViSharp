using Newtonsoft.Json;

namespace LoviSharp.Models;

public class FolderConfig
{
     [JsonProperty("name")]
     public string? Name;

     [JsonProperty("filepath")]
     public required string Filepath;

     [JsonProperty("hotkey")]
     public string? Hotkey;
}
