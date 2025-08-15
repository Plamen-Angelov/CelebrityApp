using CelebrityApp.Models;
using CelebrityApp.Scraper;
using CelebrityApp.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

using static CelebrityApp.Common.Constants.LoggingConstants;

namespace CelebrityApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CelebritiesController : ControllerBase
{
    private readonly IValidator<CelebrityUpdateRequest> _validator;
    private readonly ICelebrityService _dataService;
    private readonly IScraperService _scraperService;
    private readonly ILogger<CelebritiesController> _logger;

    public CelebritiesController(
        IValidator<CelebrityUpdateRequest> validator,
        ICelebrityService dataService,
        IScraperService scraperService,
        ILogger<CelebritiesController> logger)
    {
        _validator = validator;
        _dataService = dataService;
        _scraperService = scraperService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Celebrity>>> GetCelebrities()
    {
        try
        {
            var celebrities = await _dataService.GetAllCelebritiesAsync();
            return Ok(celebrities);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, Error_Retrieving_Celebrities);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Celebrity>> GetCelebrity(string id)
    {
        try
        {
            var celebrity = await _dataService.GetCelebrityByIdAsync(id);

            if (celebrity == null)
            {
                return NotFound();
            }

            return Ok(celebrity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, string.Format(Error_Retrieving_Celebritiy, id));
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCelebrity(string id, [FromBody] CelebrityUpdateRequest request)
    {
        var result = await _validator.ValidateAsync(request);

        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }

        try
        {
            var updatedCelebrity = await _dataService.UpdateCelebrityAsync(id, request);

            if (updatedCelebrity == null)
            {
                return NotFound();
            }

            return Ok(updatedCelebrity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, string.Format(Error_Updating_Celebritiy, id));
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCelebrity(string id)
    {
        try
        {
            var success = await _dataService.DeleteCelebrityAsync(id);

            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, string.Format(Error_Deleting_Celebritiy, id));
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("reset")]
    public async Task<IActionResult> ResetData()
    {
        try
        {
            await _dataService.ResetDataAsync();
            return NoContent();
        }
        catch (FileNotFoundException)
        {
            return BadRequest(Not_Found_Backup_Data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, Error_Resetting_Data);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("scrape")]
    public async Task<IActionResult> ScrapeData()
    {
        try
        {
            _logger.LogInformation(Scraping_Initiated);
            var celebrities = await _scraperService.ScrapeIMDbListAsync();
            await _scraperService.SaveScrapedDataAsync(celebrities);
            return Ok(new { message = string.Format(Successful_Scrap, celebrities.Count)});
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, Error_Scrap);
            return StatusCode(500, "Internal server error");
        }
    }
}
