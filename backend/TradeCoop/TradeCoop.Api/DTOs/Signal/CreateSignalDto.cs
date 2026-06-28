using System.ComponentModel.DataAnnotations;
using TradeCoop.Api.Enums;

namespace TradeCoop.Api.DTOs.Signal;

public class CreateSignalDto
{
    [Required]
    public Symbol Symbol { get; set; }
    
    [Required]
    public TradeType Type { get; set; }
    
    [Required]
    public string EntryPrice { get; set; } = string.Empty;
    
    [Required]
    public string TakeProfit { get; set; } = string.Empty;
    
    [Required]
    public string StopLoss { get; set; } = string.Empty;
}