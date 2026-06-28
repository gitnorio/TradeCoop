using Microsoft.EntityFrameworkCore;
using TradeCoop.Api.Data;
using TradeCoop.Api.Models;
using TradeCoop.Api.Enums;

namespace TradeCoop.Api.Services;

public class UserStatsService
{
    private readonly TradingDbContext _dbContext;
    private readonly ILogger<UserStatsService> _logger;

    public UserStatsService(TradingDbContext dbContext, ILogger<UserStatsService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Calculer et mettre à jour les stats d'un utilisateur pour un mois donné
    /// </summary>
    public async Task UpdateUserStatsForMonthAsync(string userId, int year, int month)
{
    // Récupérer tous les signaux de l'utilisateur pour ce mois
    var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
    var endDate = startDate.AddMonths(1);

    var signals = await _dbContext.Signals
        .Where(s => s.UserId == userId && s.CreatedAt >= startDate && s.CreatedAt < endDate)
        .OrderBy(s => s.ClosedAt)
        .ToListAsync();

    var totalSignals = signals.Count;
    var closedSignals = signals
        .Where(s => s.Status == SignalStatus.TP_HIT || s.Status == SignalStatus.SL_HIT)
        .ToList();
    
    var winningSignals = closedSignals.Count(s => s.Status == SignalStatus.TP_HIT);
    var losingSignals = closedSignals.Count(s => s.Status == SignalStatus.SL_HIT);

    double winRate = closedSignals.Count > 0
        ? ((double)winningSignals / closedSignals.Count) * 100
        : 0;

    // 🆕 STATS BUY vs SELL
    var buySignals = signals.Where(s => s.Type == TradeType.BUY).ToList();
    var sellSignals = signals.Where(s => s.Type == TradeType.SELL).ToList();
    
    var buyWins = buySignals.Count(s => s.Status == SignalStatus.TP_HIT);
    var buyTotal = buySignals.Count(s => s.Status == SignalStatus.TP_HIT || s.Status == SignalStatus.SL_HIT);
    var buyWinRate = buyTotal > 0 ? ((double)buyWins / buyTotal) * 100 : 0;
    
    var sellWins = sellSignals.Count(s => s.Status == SignalStatus.TP_HIT);
    var sellTotal = sellSignals.Count(s => s.Status == SignalStatus.TP_HIT || s.Status == SignalStatus.SL_HIT);
    var sellWinRate = sellTotal > 0 ? ((double)sellWins / sellTotal) * 100 : 0;

    // 🆕 STREAKS (série de wins/losses)
    int currentStreak = 0;
    int bestWinStreak = 0;
    int worstLossStreak = 0;
    int tempStreak = 0;

    foreach (var signal in closedSignals.OrderBy(s => s.ClosedAt))
    {
        if (signal.Status == SignalStatus.TP_HIT)
        {
            tempStreak = tempStreak > 0 ? tempStreak + 1 : 1;
            bestWinStreak = Math.Max(bestWinStreak, tempStreak);
        }
        else
        {
            tempStreak = tempStreak < 0 ? tempStreak - 1 : -1;
            worstLossStreak = Math.Min(worstLossStreak, tempStreak);
        }
    }
    currentStreak = tempStreak;

    // 🆕 PROFIT/LOSS
    var totalPL = closedSignals.Sum(s => s.ProfitLossPoints ?? 0);
    var largestWin = closedSignals.Where(s => s.IsSuccessful == true).Max(s => s.ProfitLossPoints) ?? 0;
    var largestLoss = closedSignals.Where(s => s.IsSuccessful == false).Min(s => s.ProfitLossPoints) ?? 0;

    // 🆕 RISK/REWARD moyen
    var riskRewardRatios = new List<decimal>();
    foreach (var signal in closedSignals)
    {
        var entry = decimal.Parse(signal.EntryPrice);
        var tp = decimal.Parse(signal.TakeProfit);
        var sl = decimal.Parse(signal.StopLoss);
        
        var risk = Math.Abs(entry - sl);
        var reward = Math.Abs(tp - entry);
        
        if (risk > 0)
        {
            riskRewardRatios.Add(reward / risk);
        }
    }
    var avgRR = riskRewardRatios.Count > 0 ? riskRewardRatios.Average() : 0;

    // 🆕 HOLD TIME moyen
    var avgHoldTime = closedSignals
        .Where(s => s.HoldTimeMinutes.HasValue)
        .Select(s => s.HoldTimeMinutes!.Value)
        .DefaultIfEmpty(0)
        .Average();

    // Chercher ou créer les stats
    var existingStats = await _dbContext.UserStats
        .FirstOrDefaultAsync(us => us.UserId == userId && us.Year == year && us.Month == month);

    if (existingStats != null)
    {
        // Mettre à jour
        existingStats.TotalSignals = totalSignals;
        existingStats.ClosedSignals = closedSignals.Count;
        existingStats.WinningSignals = winningSignals;
        existingStats.LosingSignals = losingSignals;
        existingStats.WinRate = winRate;
        
        existingStats.BuySignals = buySignals.Count;
        existingStats.SellSignals = sellSignals.Count;
        existingStats.BuyWinRate = buyWinRate;
        existingStats.SellWinRate = sellWinRate;
        
        existingStats.CurrentStreak = currentStreak;
        existingStats.BestWinStreak = bestWinStreak;
        existingStats.WorstLossStreak = Math.Abs(worstLossStreak);
        
        existingStats.TotalProfitLoss = totalPL;
        existingStats.AverageRiskReward = avgRR;
        existingStats.LargestWin = largestWin;
        existingStats.LargestLoss = Math.Abs(largestLoss);
        
        existingStats.AverageHoldTimeMinutes = (int)avgHoldTime;

        _dbContext.UserStats.Update(existingStats);
    }
    else
    {
        // Créer
        var newStats = new UserStats
        {
            UserId = userId,
            Year = year,
            Month = month,
            TotalSignals = totalSignals,
            ClosedSignals = closedSignals.Count,
            WinningSignals = winningSignals,
            LosingSignals = losingSignals,
            WinRate = winRate,
            
            BuySignals = buySignals.Count,
            SellSignals = sellSignals.Count,
            BuyWinRate = buyWinRate,
            SellWinRate = sellWinRate,
            
            CurrentStreak = currentStreak,
            BestWinStreak = bestWinStreak,
            WorstLossStreak = Math.Abs(worstLossStreak),
            
            TotalProfitLoss = totalPL,
            AverageRiskReward = avgRR,
            LargestWin = largestWin,
            LargestLoss = Math.Abs(largestLoss),
            
            AverageHoldTimeMinutes = (int)avgHoldTime
        };

        await _dbContext.UserStats.AddAsync(newStats);
    }

    await _dbContext.SaveChangesAsync();

    _logger.LogInformation(
        $"📊 Updated stats for user {userId} - {year}/{month}: " +
        $"{winRate:F2}% winrate ({winningSignals}W/{losingSignals}L), " +
        $"Streak: {currentStreak}, P/L: {totalPL:F2}");
}

    /// <summary>
    /// Récupérer les stats d'un utilisateur pour un mois donné
    /// </summary>
    public async Task<UserStats?> GetUserStatsForMonthAsync(string userId, int year, int month)
    {
        return await _dbContext.UserStats
            .FirstOrDefaultAsync(us => us.UserId == userId && us.Year == year && us.Month == month);
    }

    /// <summary>
    /// Récupérer les stats d'un utilisateur pour le mois en cours
    /// </summary>
    public async Task<UserStats?> GetCurrentMonthStatsAsync(string userId)
    {
        var now = DateTime.UtcNow;
        return await GetUserStatsForMonthAsync(userId, now.Year, now.Month);
    }

    /// <summary>
    /// Récupérer toutes les stats d'un utilisateur (historique complet)
    /// </summary>
    public async Task<List<UserStats>> GetAllUserStatsAsync(string userId)
    {
        return await _dbContext.UserStats
            .Where(us => us.UserId == userId)
            .OrderByDescending(us => us.Year)
            .ThenByDescending(us => us.Month)
            .ToListAsync();
    }

    /// <summary>
    /// Calculer le winrate global (tous les mois confondus)
    /// </summary>
    public async Task<double> GetOverallWinRateAsync(string userId)
    {
        var allSignals = await _dbContext.Signals
            .Where(s => s.UserId == userId)
            .ToListAsync();

        var closedSignals = allSignals
            .Where(s => s.Status == SignalStatus.TP_HIT || s.Status == SignalStatus.SL_HIT)
            .ToList();
        
        if (closedSignals.Count == 0) return 0;

        var wins = closedSignals.Count(s => s.Status == SignalStatus.TP_HIT);
        return ((double)wins / closedSignals.Count) * 100;
    }

    /// <summary>
    /// Obtenir le top N traders du mois en cours
    /// </summary>
    public async Task<List<UserStats>> GetTopTradersCurrentMonthAsync(int limit = 10)
    {
        var now = DateTime.UtcNow;
        
        return await _dbContext.UserStats
            .Include(us => us.User)
            .Where(us => us.Year == now.Year && us.Month == now.Month && us.ClosedSignals >= 5)
            .OrderByDescending(us => us.WinRate)
            .ThenByDescending(us => us.ClosedSignals)
            .Take(limit)
            .ToListAsync();
    }
}