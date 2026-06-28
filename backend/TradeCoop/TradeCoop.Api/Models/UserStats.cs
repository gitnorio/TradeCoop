using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeCoop.Api.Models;

public class UserStats
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    public int Year { get; set; }
    public int Month { get; set; }

    // Stats de base
    public int TotalSignals { get; set; }
    public int ClosedSignals { get; set; }
    public int WinningSignals { get; set; }
    public int LosingSignals { get; set; }
    public double WinRate { get; set; }
    
    // STATS AVANCÉES
    public int BuySignals { get; set; }
    public int SellSignals { get; set; }
    public double BuyWinRate { get; set; }
    public double SellWinRate { get; set; }
    
    public int CurrentStreak { get; set; }          // Série actuelle (positif=wins, négatif=losses)
    public int BestWinStreak { get; set; }          // Meilleure série de wins
    public int WorstLossStreak { get; set; }        // Pire série de losses
    
    public decimal TotalProfitLoss { get; set; }    // P/L total en points
    public decimal AverageRiskReward { get; set; }  // Ratio R:R moyen
    public decimal LargestWin { get; set; }         // Plus gros win en points
    public decimal LargestLoss { get; set; }        // Plus grosse perte en points
    
    public int AverageHoldTimeMinutes { get; set; } // Durée moyenne d'un trade
}