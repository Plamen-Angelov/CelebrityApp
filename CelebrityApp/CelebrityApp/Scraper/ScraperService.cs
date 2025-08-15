using CelebrityApp.Models;
using HtmlAgilityPack;
using System.Globalization;
using System.Text.Json;

using static CelebrityApp.Common.Constants.ScrapingConstants;

namespace CelebrityApp.Scraper;

public class ScraperService : IScraperService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ScraperService> _logger;

    private const string IMDB_Url = "https://www.imdb.com/list/ls052283250/";

    public ScraperService(HttpClient httpClient, ILogger<ScraperService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        _httpClient.DefaultRequestHeaders.Add("User-Agent",
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
    }

    public async Task<List<Celebrity>> ScrapeIMDbListAsync()
    {
        var html = await _httpClient.GetStringAsync(IMDB_Url);
        var document = new HtmlDocument();
        document.LoadHtml(html);

        var celebrities = new List<Celebrity>();
        var scriptNode = document.DocumentNode.SelectSingleNode(Script_Next_Data);

        if (scriptNode == null)
        {
            _logger.LogWarning(Not_Found_Next_Data);
            return celebrities;
        }

        using var jsonDoc = JsonDocument.Parse(scriptNode.InnerText);
        var root = jsonDoc.RootElement;

        var edges = root
            .GetProperty("props")
            .GetProperty("pageProps")
            .GetProperty("mainColumnData")
            .GetProperty("list")
            .GetProperty("nameListItemSearch")
            .GetProperty("edges");

        foreach (var edge in edges.EnumerateArray())
        {
            var item = edge.GetProperty("listItem");
            string name = item.GetProperty("nameText").GetProperty("text").GetString()!;

            if (name == null)
            {
                continue;
            }

            string imdbId = item.GetProperty("id").GetString()!;
            var birthDate = await ExtractBirthDate(string.Format(Celebrity_Profile_Url, imdbId));
            var roles = GetRoles(item);
            var gender = GetGender(roles);

            string? imageUrl = null;

            if (item.TryGetProperty("primaryImage", out var img))
            {
                if (img.TryGetProperty("url", out var imgUrlProp))
                {
                    imageUrl = imgUrlProp.GetString();
                }
            }

            celebrities.Add(new Celebrity
            {
                Id = Guid.NewGuid(),
                Name = name,
                BirthDate = birthDate,
                Gender = gender,
                Role = string.Join(", ", roles),
                ImageUrl = imageUrl!
            });
        }

        return celebrities;
    }

    public async Task SaveScrapedDataAsync(List<Celebrity> celebrities)
    {
        try
        {
            const string dataPath = "Data/celebrities.json";
            const string backupPath = "Data/celebrities_backup.json";

            var directory = Path.GetDirectoryName(dataPath);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(celebrities, options);

            await File.WriteAllTextAsync(dataPath, json);
            await File.WriteAllTextAsync(backupPath, json);

            _logger.LogInformation(string.Format(Saved_Celebrities, celebrities.Count));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, Error_Saving_Celebrities);
            throw;
        }
    }

    private List<string> GetRoles(JsonElement element)
    {
        var roles = new List<string>();

        if (element.TryGetProperty("primaryProfessions", out var professions))
        {
            foreach (var roleElement in professions.EnumerateArray())
            {
                roles.Add(roleElement.GetProperty("category").GetProperty("text").GetString()!);
            }
        }

        return roles;
    }

    private static string GetGender(List<string> roles)
    {
        var gender = "unknown";

        if (roles.Any(role => role == "Actor"))
        {
            gender = "male";
        }
        else if (roles.Any(role => role == "Actress"))
        {
            gender = "female";
        }

        return gender;
    }

    private async Task<DateTime?> ExtractBirthDate(string profileUrl)
    {
        if (string.IsNullOrEmpty(profileUrl))
        {  
            return null; 
        }

        try
        {
            var html = await _httpClient.GetStringAsync(profileUrl);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var birthNode = doc.DocumentNode.SelectSingleNode(Birth_Date_Xpath);

            string? bornValue = null;

            if (birthNode != null)
            {
                var spans = birthNode.SelectNodes(Span_Xpath);

                if (spans != null && spans.Count > 1)
                {
                    bornValue = spans[1].InnerText.Trim();
                }
            }

            DateTime.TryParseExact(bornValue, "MMMM d, yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date);

            return date;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, Error_Extracting_Celebrity_Info);
            return null;
        }
    }
}
