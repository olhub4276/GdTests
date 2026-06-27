string levelId = "23579781";
string url = $"https://history.geometrydash.eu/api/v1/date/level/{levelId}/";

using HttpClient client = new HttpClient();

try
{
    var json = await client.GetStringAsync(url);
    Console.WriteLine(json);
}
catch (Exception e)
{
    Console.WriteLine("Request error: " + e.Message);
    return;
}