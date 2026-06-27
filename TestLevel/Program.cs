using System.Text.Json;

// Async method to fetch and parse levels
async Task<Level[]> FetchExtremeDemonLevelsAsync()
{
    using HttpClient client = new();

    string url = "https://gdbrowser.com/api/search/*?diff=-2&demonFilter=5&page=1";

    var json = await client.GetStringAsync(url);

    var levels = JsonSerializer.Deserialize<Level[]>(json);

    return levels ?? Array.Empty<Level>();
}

// Example usage (call from your async context):
var extremeDemons = await FetchExtremeDemonLevelsAsync();

foreach (var lvl in extremeDemons)
{
    Console.WriteLine($"{lvl.name} by {lvl.author} | Stars: {lvl.stars} | Downloads: {lvl.downloads} | Difficulty: {lvl.difficulty}");
}

// Define a level class matching JSON fields you want
public class Level
{
    public string name { get; set; }
    public string author { get; set; }
    public int stars { get; set; }
    public int downloads { get; set; }
    public int likes { get; set; }
    public string difficulty { get; set; }
}