using Microsoft.EntityFrameworkCore;

namespace MtgCollectionApi.Data;

[Index(nameof(Email), IsUnique = true)]
public class User
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
