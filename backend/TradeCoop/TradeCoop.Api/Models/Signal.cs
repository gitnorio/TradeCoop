using TradeCoop.Api.Enums;

namespace TradeCoop.Api.Models;

public class Signal
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    public Symbol Symbol { get; set; }
    public TradeType Type { get; set; }
    
    public string EntryPrice { get; set; } = string.Empty;
    public string TakeProfit { get; set; } = string.Empty;
    public string StopLoss { get; set; } = string.Empty;
    
    public string? ActivationPrice { get; set; }      // Prix réel quand activé
    public string? ClosePrice { get; set; }           // Prix réel quand fermé
    public decimal? ProfitLossPoints { get; set; }    // P/L en points (pips)
    public int? HoldTimeMinutes { get; set; }         // Durée en minutes
    
    public SignalStatus Status { get; set; } = SignalStatus.PENDING;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ActivatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public bool? IsSuccessful { get; set; }
    
    public virtual User User { get; set; } = null!;
}