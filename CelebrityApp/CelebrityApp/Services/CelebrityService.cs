using CelebrityApp.Models;
using System.Globalization;
using System.Text.Json;

using static CelebrityApp.Common.Constants.LoggingConstants;

namespace CelebrityApp.Services;

public class CelebrityService : ICelebrityService
{
    private readonly string _dataPath = "Data/celebrities.json";
    private readonly string _backupPath = "Data/celebrities_backup.json";

    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly ILogger<CelebrityService> _logger;

    public CelebrityService(ILogger<CelebrityService> logger)
    {
        _logger = logger;
        EnsureDataDirectoryExists();
    }

    public async Task<List<Celebrity>> GetAllCelebritiesAsync()
    {
        await _semaphore.WaitAsync();

        try
        {
            if (!File.Exists(_dataPath))
            {
                _logger.LogWarning(Not_Found_Data_File);
                return [];
            }

            var json = await File.ReadAllTextAsync(_dataPath);
            var celebrities = JsonSerializer.Deserialize<List<Celebrity>>(json) ?? [];

            _logger.LogInformation(string.Format(Successfully_Retrieved_Celebrities, celebrities.Count));
            return celebrities;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, Error_Reading_Celebrity_Data);
            throw;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Celebrity?> GetCelebrityByIdAsync(string id)
    {
        var celebrities = await GetAllCelebritiesAsync();

        return celebrities.FirstOrDefault(c => c.Id == new Guid(id));
    }

    public async Task<Celebrity?> UpdateCelebrityAsync(string id, CelebrityUpdateRequest updateRequest)
    {
        try
        {
            var celebrities = await GetAllCelebritiesAsync();
            var celebrity = celebrities.FirstOrDefault(c => c.Id == new Guid(id));

            if (celebrity == null)
            {
                _logger.LogWarning(string.Format(Not_Found_Celebrity, id));
                return null;
            }

            await _semaphore.WaitAsync();

            if (!string.IsNullOrEmpty(updateRequest.BirthDate))
            {
                DateTime.TryParseExact(updateRequest.BirthDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDate);

                if (birthDate == default)
                {
                    _logger.LogError(Update_Celebrity_Invalid_Date);
                    throw new FormatException(Invalid_Date_Format);
                }

                celebrity.BirthDate = birthDate;
            }

            celebrity.Name = updateRequest.Name;
            celebrity.Gender = updateRequest.Gender;
            celebrity.Role = updateRequest.Role;
            celebrity.ImageUrl = updateRequest.ImageUrl;

            await SaveCelebritiesAsync(celebrities);
            _logger.LogInformation(string.Format(Successfully_Updated_Celebrity, id));
            return celebrity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, string.Format(Error_Updating_Celebritiy, id));
            throw;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<bool> DeleteCelebrityAsync(string id)
    {
        try
        {
            var celebrities = await GetAllCelebritiesAsync();
            var celebrityToRemove = celebrities.FirstOrDefault(c => c.Id == new Guid(id));

            if (celebrityToRemove == null)
            {
                _logger.LogWarning(string.Format(Not_Found_Celebrity, id));
                return false;
            }

            await _semaphore.WaitAsync();

            celebrities.Remove(celebrityToRemove);
            await SaveCelebritiesAsync(celebrities);

            _logger.LogInformation(string.Format(Successfully_Deleted_Celebrity, id));
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, string.Format(Error_Deleting_Celebritiy, id));
            throw;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task ResetDataAsync()
    {
        await _semaphore.WaitAsync();

        try
        {
            if (!File.Exists(_backupPath))
            {
                _logger.LogError(Not_Found_Backup_File);
                throw new FileNotFoundException(Not_Found_Backup_File);
            }

            File.Copy(_backupPath, _dataPath, true);
            _logger.LogInformation(Succesfully_Reset_Data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, Error_Reseting_Data);
            throw;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private void EnsureDataDirectoryExists()
    {
        var directory = Path.GetDirectoryName(_dataPath);

        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory!);
        }
    }

    private async Task SaveCelebritiesAsync(List<Celebrity> celebrities)
    {
        try
        {
            if (!File.Exists(_dataPath))
            {
                _logger.LogWarning(Not_Found_Data_File_Return_Empty);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(celebrities, options);
            await File.WriteAllTextAsync(_dataPath, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, Error_Saving_Celebrityta);
            throw;
        }
    }
}
