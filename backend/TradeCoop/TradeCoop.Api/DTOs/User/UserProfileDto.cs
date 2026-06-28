namespace TradeCoop.Api.DTOs.User;

public class UserProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime JoinedDate { get; set; }
    public bool IsActive { get; set; }
    public int TotalSignals { get; set; }
    public decimal WinRate { get; set; }
}