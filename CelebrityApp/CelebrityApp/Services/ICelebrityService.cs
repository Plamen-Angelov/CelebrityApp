using CelebrityApp.Models;

namespace CelebrityApp.Services;

public interface ICelebrityService
{
    Task<List<Celebrity>> GetAllCelebritiesAsync();

    Task<Celebrity?> GetCelebrityByIdAsync(string id);

    Task<Celebrity?> UpdateCelebrityAsync(string id, CelebrityUpdateRequest updateRequest);

    Task<bool> DeleteCelebrityAsync(string id);

    Task ResetDataAsync();
}
