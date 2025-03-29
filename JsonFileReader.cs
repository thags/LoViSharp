using Newtonsoft.Json;

namespace LoviSharp;

public static class JsonFileReader
{
        public static T Read<T>(string filePath)
        {
            var contents = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<T>(contents);;
        }
}