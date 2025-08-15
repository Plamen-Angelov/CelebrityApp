namespace CelebrityApp.Models;

public class Celebrity
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime? BirthDate { get; set; }

    public string Gender { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string ImageUrl { get; set; } = null!;
}
