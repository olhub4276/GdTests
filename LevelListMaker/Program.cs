using LevelListMaker;
using System.Text.Json;

var url = "https://gdbrowser.com/api/search/*?diff=-2";
var dateUrl = "https://history.geometrydash.eu/api/v1/date/level";
var tableUrl = @"C:\Temp\GD\EasyDemons.json";

var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
var optionsForFile = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    WriteIndented = true
};

//var proxy = new HttpToSocks5Proxy("154.6.96.119", 1337);

//var handler = new HttpClientHandler
//{
//    Proxy = proxy,
//    UseProxy = true
//};

var client = new HttpClient();

var allValidDemons = new List<Level>();

int page = 0;
while (true)
{
    var extractedDemons = await LevelRetriever.FetchLevelsAndSetCreationDatesAsync(
        5,
        client,
        jsonOptions,
        1,
        page,
        url,
        dateUrl);

    if (extractedDemons.Length == 0)
    {
        Console.WriteLine("No more levels found.");
        break;
    }

    var demonsToAdd = extractedDemons
        .Where(level => level.CreationTime < new DateTime(2017, 1, 1))
        .ToArray();

    allValidDemons.AddRange(demonsToAdd);

    Console.WriteLine($"Page {page} processed, {demonsToAdd.Length} levels added.");
    page++;

    await Task.Delay(3000);
}

File.Create(tableUrl).Close();
await File.WriteAllTextAsync(tableUrl, JsonSerializer.Serialize(allValidDemons, optionsForFile));

Console.WriteLine($"Saved {allValidDemons.Count} levels to {tableUrl}");
