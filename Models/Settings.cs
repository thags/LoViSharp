using LoviSharp.Controllers;
using Newtonsoft.Json;

namespace LoviSharp.Models;

public class Settings
{
    [JsonProperty("folders")]
    public List<FolderConfig>? Folders;
}