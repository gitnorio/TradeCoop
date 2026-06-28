using Microsoft.EntityFrameworkCore;
using TradeCoop.Api.Models;

namespace TradeCoop.Api.Data;

public class TradingDbContext : DbContext
{
    public TradingDbContext(DbContextOptions<TradingDbContext> options) : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Signal> Signals { get; set; }
    public DbSet<UserStats> UserStats { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Signal>()
            .Property(s => s.Symbol)
            .HasConversion<string>();
            
        modelBuilder.Entity<Signal>()
            .Property(s => s.Type)
            .HasConversion<string>();
            
        modelBuilder.Entity<Signal>()
            .Property(s => s.Status)
            .HasConversion<string>();
        
        
        modelBuilder.Entity<Signal>()
            .HasOne(s => s.User)
            .WithMany(u => u.Signals)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Index pour performance
        modelBuilder.Entity<Signal>()
            .HasIndex(s => s.UserId);
            
        modelBuilder.Entity<Signal>()
            .HasIndex(s => s.Symbol);
            
        modelBuilder.Entity<Signal>()
            .HasIndex(s => s.CreatedAt);
        
        // Contraintes uniques
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
            
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
        
        // Relation UserStats -> User
        modelBuilder.Entity<UserStats>()
            .HasOne(us => us.User)
            .WithMany(u => u.UserStats)
            .HasForeignKey(us => us.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Index unique pour éviter les doublons (UserId + Year + Month)
        modelBuilder.Entity<UserStats>()
            .HasIndex(us => new { us.UserId, us.Year, us.Month })
            .IsUnique();
        
        // Index pour performance sur les requêtes de leaderboard
        modelBuilder.Entity<UserStats>()
            .HasIndex(us => new { us.Year, us.Month, us.WinRate });
    }
}