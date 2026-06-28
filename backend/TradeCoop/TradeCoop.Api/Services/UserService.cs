using Microsoft.EntityFrameworkCore;
using TradeCoop.Api.Data;
using TradeCoop.Api.Models;
using TradeCoop.Api.Enums;

namespace TradeCoop.Api.Services;

public class UserService
{
    private readonly TradingDbContext _context;

    public UserService(TradingDbContext context)
    {
        _context = context;
    }

    public async Task<User> CreateUserAsync(string username, string email, string password)
    {
        if (await _context.Users.AnyAsync(u => u.Email == email))
        {
            throw new InvalidOperationException("Email déjà utilisé");
        }

        if (await _context.Users.AnyAsync(u => u.Username == username))
        {
            throw new InvalidOperationException("Username déjà utilisé");
        }

        var user = new User
        {
            Username = username,
            Email = email,
            Password = password
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return user;
    }

    public async Task<(int totalSignals, decimal winRate)> GetUserStatsAsync(string userId)
    {
        var closedSignals = await _context.Signals
            .Where(s => s.UserId == userId && 
                        (s.Status == SignalStatus.TP_HIT || s.Status == SignalStatus.SL_HIT))
            .ToListAsync();
    
        var totalSignals = closedSignals.Count;
    
        if (totalSignals == 0)
            return (0, 0m);  // ← Ajouter 'm' pour decimal
    
        var successfulSignals = closedSignals.Count(s => s.IsSuccessful == true);
        var winRate = Math.Round((decimal)successfulSignals / totalSignals * 100, 2);  // ← Cast en decimal
    
        return (totalSignals, winRate);
    }
    
    public async Task<User?> GetUserByIdAsync(string id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}