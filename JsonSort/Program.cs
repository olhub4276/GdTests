using JsonSort;
using System.Text.Json;

var url = @"C:\Temp\GD\ExtremeDemons.json";

var json = await File.ReadAllTextAsync(url);
var levels = (JsonSerializer.Deserialize<Level[]>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!)
    .OrderBy(x => x.CreationTime);
var levelArray = new LevelArray
{
    Count = levels.Count(),
    Count2013 = levels.Count(x => x.CreationTime.Year == 2013),
    Count2014 = levels.Count(x => x.CreationTime.Year == 2014),
    Count2015 = levels.Count(x => x.CreationTime.Year == 2015),
    Count2016 = levels.Count(x => x.CreationTime.Year == 2016),
    Count2017 = levels.Count(x => x.CreationTime.Year == 2017),
    Count2018 = levels.Count(x => x.CreationTime.Year == 2018),
    Count2019 = levels.Count(x => x.CreationTime.Year == 2019),
    Levels = levels.ToArray()
};

var file = JsonSerializer.Serialize(levelArray, new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    WriteIndented = true
});

await File.WriteAllTextAsync(url, file);
