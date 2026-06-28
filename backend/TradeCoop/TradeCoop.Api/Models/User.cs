namespace TradeCoop.Api.Models;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public DateTime JoinedDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    public virtual ICollection<Signal> Signals { get; set; } = new List<Signal>();
    public virtual ICollection<UserStats> UserStats { get; set; } = new List<UserStats>(); 
}