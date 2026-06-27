using System.Text.Json.Serialization;

public class ApproxInfo
{
    [JsonPropertyName("estimation")]
    public DateTime CreationDate { get; set; }

    [JsonPropertyName("online_id")]
    public int OnlineId { get; set; }
}
