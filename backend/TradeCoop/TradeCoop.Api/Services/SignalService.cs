using Microsoft.EntityFrameworkCore;
using TradeCoop.Api.Data;
using TradeCoop.Api.Models;
using TradeCoop.Api.Enums;

namespace TradeCoop.Api.Services;

public class SignalService
{
    private readonly TradingDbContext _context;

    public SignalService(TradingDbContext context)
    {
        _context = context;
    }

    public async Task<Signal> CreateSignalAsync(string userId, Symbol symbol, TradeType type, 
                                               string entryPrice, string takeProfit, string stopLoss)
    {
        if (!decimal.TryParse(entryPrice, out var entry) ||
            !decimal.TryParse(takeProfit, out var tp) ||
            !decimal.TryParse(stopLoss, out var sl))
        {
            throw new ArgumentException("Prix invalides");
        }

        if (type == TradeType.BUY && tp <= entry)
        {
            throw new ArgumentException("Pour un BUY, le Take Profit doit Ãªtre supÃ©rieur Ã  l'entrÃ©e");
        }

        if (type == TradeType.SELL && tp >= entry)
        {
            throw new ArgumentException("Pour un SELL, le Take Profit doit Ãªtre infÃ©rieur Ã  l'entrÃ©e");
        }

        var signal = new Signal
        {
            UserId = userId,
            Symbol = symbol,
            Type = type,
            EntryPrice = entryPrice,
            TakeProfit = takeProfit,
            StopLoss = stopLoss
        };

        await _context.Signals.AddAsync(signal);
        await _context.SaveChangesAsync();

        return signal;
    }

    public async Task<List<Signal>> GetAllSignalsAsync()
    {
        return await _context.Signals
            .Include(s => s.User)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Signal>> GetSignalsByUserAsync(string userId)
    {
        return await _context.Signals
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<List<Signal>> GetSignalsBySymbolAsync(Symbol symbol)
    {
        return await _context.Signals
            .Where(s => s.Symbol == symbol)
            .Include(s => s.User)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<List<Signal>> GetSignalsBySymbolAndStatusAsync(Symbol symbol, SignalStatus status)
    {
        return await _context.Signals
            .Where(s => s.Symbol == symbol && s.Status == status)
            .Include(s => s.User)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<List<Signal>> GetActiveSignalsBySymbolAsync(Symbol symbol)
    {
        return await _context.Signals
            .Where(s => s.Symbol == symbol && s.Status == SignalStatus.ACTIVE)
            .Include(s => s.User)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<Signal?> UpdateSignalStatusAsync(string signalId, SignalStatus newStatus)
    {
        var signal = await _context.Signals.FindAsync(signalId);
        
        if (signal == null)
        {
            return null;
        }
        
        signal.Status = newStatus;
        
        if (newStatus == SignalStatus.TP_HIT)
        {
            signal.IsSuccessful = true;
        }
        else if (newStatus == SignalStatus.SL_HIT)
        {
            signal.IsSuccessful = false;
        }
        
        await _context.SaveChangesAsync();
        
        return signal;
    }
    public async Task<Signal?> GetSignalByIdAsync(string signalId)
    {
        return await _context.Signals
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == signalId);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}