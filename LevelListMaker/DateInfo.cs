using System.Text.Json.Serialization;

namespace LevelListMaker;

public class DateInfo
{
    [JsonPropertyName("approx")]
    public ApproxInfo Estimation { get; set; }
}
