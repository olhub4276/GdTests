using System.Text.Json.Serialization;

namespace JsonSort;

public class LevelArray
{
    [JsonPropertyName("count")]
    public int Count { get; set; }
    [JsonPropertyName("count_2013")]
    public int Count2013 { get; set; }
    [JsonPropertyName("count_2014")]
    public int Count2014 { get; set; }
    [JsonPropertyName("count_2015")]
    public int Count2015 { get; set; }
    [JsonPropertyName("count_2016")]
    public int Count2016 { get; set; }
    [JsonPropertyName("count_2017")]
    public int Count2017 { get; set; }
    [JsonPropertyName("count_2018")]
    public int Count2018 { get; set; }
    [JsonPropertyName("count_2019")]
    public int Count2019 { get; set; }
    [JsonPropertyName("levels")]
    public Level[] Levels { get; set; }
}
