namespace TradeCoop.Api.DTOs.User;

public class PublicProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public DateTime JoinedDate { get; set; }
    public int TotalSignals { get; set; }
    public decimal WinRate { get; set; }
}