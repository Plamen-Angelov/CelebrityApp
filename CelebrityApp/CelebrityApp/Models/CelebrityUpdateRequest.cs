namespace CelebrityApp.Models;

public class CelebrityUpdateRequest
{
    public string Name { get; set; } = null!;

    public string BirthDate { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string ImageUrl { get; set; } = null!;
}
