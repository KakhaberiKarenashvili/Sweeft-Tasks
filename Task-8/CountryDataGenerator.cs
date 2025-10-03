
using System.Text.Json;

namespace Task_8;

public class CountryDataGenerator
{
    public async Task GenerateCountryDataFiles()
    {
        using var client = new HttpClient();

        string url = "https://restcountries.com/v3.1/all?fields=name,region,subregion,latlng,area,population";
        string json = await client.GetStringAsync(url);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var countries = JsonSerializer.Deserialize<List<Country>>(json, options);

        if (countries == null) return;
        
        string folder = "Countries";
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        foreach (var country in countries)
        {
            string fileName = Path.Combine(folder, $"{country.Name.Common}.txt");
            
            foreach (char c in Path.GetInvalidFileNameChars())
                fileName = fileName.Replace(c, '_');

            string latlng = (country.Latlng != null && country.Latlng.Count > 0)
                ? string.Join(", ", country.Latlng)
                : "N/A";

            string content =
                $"Region: {country.Region}\n" +
                $"Subregion: {country.Subregion}\n" +
                $"LatLng: {latlng}\n" +
                $"Area: {country.Area}\n" +
                $"Population: {country.Population}\n";

            await File.WriteAllTextAsync(fileName, content);

            Console.WriteLine($"Created {fileName}");
        }
    }
}