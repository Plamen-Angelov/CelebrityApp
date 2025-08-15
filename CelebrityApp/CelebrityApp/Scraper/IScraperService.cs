using CelebrityApp.Models;

namespace CelebrityApp.Scraper;

public interface IScraperService
{
    Task<List<Celebrity>> ScrapeIMDbListAsync();

    Task SaveScrapedDataAsync(List<Celebrity> celebrities);
}
