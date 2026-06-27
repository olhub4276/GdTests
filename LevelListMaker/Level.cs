using System.Text.Json.Serialization;

namespace LevelListMaker;

public class Level
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("author")]
    public string Author { get; set; }
    [JsonPropertyName("difficulty")]
    public string Difficulty { get; set; }
    [JsonPropertyName("creation_time")]
    public DateTime CreationTime { get; set; }
}
