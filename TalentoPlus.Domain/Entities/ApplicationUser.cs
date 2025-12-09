using TalentoPlus.Domain.Enums;

namespace TalentoPlus.Domain.Entities;

public class ApplicationUser
{
    public int Id { get; set; }
    public string Email { get; set; } =  string.Empty;
    public string Username { get; set; } = string.Empty;
    
    public UserRole Role { get; set; }
    public UserStatus Status { get; set; }
    
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime?  DateLastLogin { get; set; }
    
    public IEnumerable<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}