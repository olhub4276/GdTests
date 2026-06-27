using System.Text.Json;

namespace LevelListMaker;

public static class LevelRetriever
{
    public static async Task<Level[]> FetchLevelsAndSetCreationDatesAsync(
        int maxConcurrency,
        HttpClient client,
        JsonSerializerOptions jsonOptions,
        int demonFilter,
        int page,
        string url,
        string dateUrl)
    {
        try
        {
            var json = await client.GetStringAsync($"{url}&demonFilter={demonFilter}&page={page}");
            var levels = JsonSerializer.Deserialize<Level[]>(json, jsonOptions) ?? Array.Empty<Level>();

            using var semaphoreSlim = new SemaphoreSlim(maxConcurrency);
            var tasks = new List<Task>();

            foreach (var level in levels)
            {
                await semaphoreSlim.WaitAsync();

                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        var levelDateUrl = $"{dateUrl}/{level.Id}/";
                        var dateJson = await client.GetStringAsync(levelDateUrl);
                        var dateInfo = JsonSerializer.Deserialize<DateInfo>(dateJson, jsonOptions);

                        if (dateInfo?.Estimation != null)
                            level.CreationTime = dateInfo.Estimation.CreationDate;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Error fetching date for level {level.Id}: {e.Message}");
                    }
                    finally
                    {
                        semaphoreSlim.Release();
                    }
                }));
            }

            await Task.WhenAll(tasks);

            return levels;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to fetch levels: {ex.Message}");
            return Array.Empty<Level>();
        }
    }
}
