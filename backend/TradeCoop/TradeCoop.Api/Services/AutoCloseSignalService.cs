using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TradeCoop.Api.Data;
using TradeCoop.Api.Enums;

namespace TradeCoop.Api.Services;

public class AutoCloseSignalService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AutoCloseSignalService> _logger;
    private readonly IConfiguration _configuration;
    private readonly Dictionary<string, decimal> _currentPrices = new();
    private readonly Dictionary<Symbol, string> _symbolMapping;

    public AutoCloseSignalService(
        IServiceProvider serviceProvider,
        ILogger<AutoCloseSignalService> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
        
        // Mapping de tes symboles vers Twelve Data
        _symbolMapping = new Dictionary<Symbol, string>
        {
            { Symbol.EURUSD, "EUR/USD" },
            { Symbol.BTCUSD, "BTC/USD" }
        };
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 Service de fermeture automatique démarré");

        // Lancer deux tâches en parallèle
        var websocketTask = ConnectToWebSocketAsync(stoppingToken);
        var monitoringTask = MonitorSignalsAsync(stoppingToken);

        await Task.WhenAll(websocketTask, monitoringTask);
    }

    // ═══════════════════════════════════════════════════════════════
    // CONNEXION WEBSOCKET POUR RECEVOIR LES PRIX
    // ═══════════════════════════════════════════════════════════════
    private async Task ConnectToWebSocketAsync(CancellationToken stoppingToken)
    {
        var apiKey = _configuration["TwelveData:ApiKey"];
        
        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogError("❌ Clé API Twelve Data manquante dans appsettings.json");
            return;
        }

        var url = $"wss://ws.twelvedata.com/v1/quotes/price?apikey={apiKey}";

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var ws = new ClientWebSocket();
                _logger.LogInformation("🔌 Connexion à Twelve Data WebSocket...");
                
                await ws.ConnectAsync(new Uri(url), stoppingToken);
                _logger.LogInformation("✅ Connecté à Twelve Data WebSocket");

                // S'abonner aux symboles
                await SubscribeToSymbolsAsync(ws, stoppingToken);

                // Recevoir les messages
                await ReceiveMessagesAsync(ws, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur WebSocket, reconnexion dans 10s...");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }

    private async Task SubscribeToSymbolsAsync(ClientWebSocket ws, CancellationToken stoppingToken)
    {
        var symbols = string.Join(",", _symbolMapping.Values);
        
        var subscribeMessage = JsonSerializer.Serialize(new
        {
            action = "subscribe",
            @params = new { symbols }
        });

        _logger.LogInformation($"📡 Abonnement aux symboles: {symbols}");

        var bytes = Encoding.UTF8.GetBytes(subscribeMessage);
        await ws.SendAsync(
            new ArraySegment<byte>(bytes),
            WebSocketMessageType.Text,
            true,
            stoppingToken);
    }

    private async Task ReceiveMessagesAsync(ClientWebSocket ws, CancellationToken stoppingToken)
    {
        var buffer = new byte[8192];

        while (ws.State == WebSocketState.Open && !stoppingToken.IsCancellationRequested)
        {
            var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), stoppingToken);

            if (result.MessageType == WebSocketMessageType.Text)
            {
                var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
                ProcessPriceMessage(json);
            }
            else if (result.MessageType == WebSocketMessageType.Close)
            {
                _logger.LogWarning("⚠️ WebSocket fermé par le serveur");
                break;
            }
        }
    }

    private void ProcessPriceMessage(string json)
    {
        try
        {
            var response = JsonSerializer.Deserialize<TwelveDataResponse>(json);

            if (response?.Event == "price" && !string.IsNullOrEmpty(response.Symbol))
            {
                _currentPrices[response.Symbol] = response.Price;
                _logger.LogDebug($"💰 {response.Symbol}: {response.Price:F5}");
            }
            else if (response?.Event == "subscribe-status")
            {
                _logger.LogInformation($"✅ Abonnement confirmé: {response.Symbol}");
            }
            else if (response?.Event == "heartbeat")
            {
                _logger.LogDebug("💓 Heartbeat reçu");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Erreur parsing message");
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // SURVEILLANCE ET FERMETURE AUTOMATIQUE DES SIGNAUX
    // ═══════════════════════════════════════════════════════════════
    
    private async Task MonitorSignalsAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<TradingDbContext>();
                var userStatsService = scope.ServiceProvider.GetRequiredService<UserStatsService>();

                // Récupérer les signaux PENDING et ACTIVE
                var signals = await context.Signals
                    .Where(s => s.Status == SignalStatus.PENDING || s.Status == SignalStatus.ACTIVE)
                    .Include(s => s.User)
                    .ToListAsync(stoppingToken);

                if (signals.Count > 0)
                {
                    var pendingCount = signals.Count(s => s.Status == SignalStatus.PENDING);
                    var activeCount = signals.Count(s => s.Status == SignalStatus.ACTIVE);
                    
                    _logger.LogInformation(
                        $"📊 Surveillance: {pendingCount} signal(s) en attente, {activeCount} signal(s) actif(s)");

                    foreach (var signal in signals)
                    {
                        await CheckAndProcessSignalAsync(context, userStatsService, signal);
                    }

                    await context.SaveChangesAsync(stoppingToken);
                }

                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur monitoring signaux");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task CheckAndProcessSignalAsync(
        TradingDbContext context, 
        UserStatsService userStatsService,
        Models.Signal signal)
    {
        if (!_symbolMapping.TryGetValue(signal.Symbol, out var apiSymbol))
            return;

        if (!_currentPrices.TryGetValue(apiSymbol, out var currentPrice))
        {
            _logger.LogDebug($"⏳ Pas encore de prix pour {apiSymbol}");
            return;
        }

        var entry = decimal.Parse(signal.EntryPrice);
        var tp = decimal.Parse(signal.TakeProfit);
        var sl = decimal.Parse(signal.StopLoss);

        // SI PENDING: Vérifier activation
        if (signal.Status == SignalStatus.PENDING)
        {
            CheckAndActivateSignal(signal, currentPrice, entry);
            return;
        }

        // SI ACTIVE: Vérifier TP/SL
        if (signal.Status == SignalStatus.ACTIVE)
        {
            await CheckAndCloseSignalAsync(context, userStatsService, signal, currentPrice, entry, tp, sl);
        }
    }

    private void CheckAndActivateSignal(Models.Signal signal, decimal currentPrice, decimal entry)
    {
        bool shouldActivate = false;

        if (signal.Type == TradeType.BUY)
        {
            if (currentPrice <= entry)
            {
                shouldActivate = true;
            }
        }
        else if (signal.Type == TradeType.SELL)
        {
            if (currentPrice >= entry)
            {
                shouldActivate = true;
            }
        }

        if (shouldActivate)
        {
            signal.Status = SignalStatus.ACTIVE;
            signal.ActivatedAt = DateTime.UtcNow;
            signal.ActivationPrice = currentPrice.ToString("F5");  
        
            _logger.LogInformation(
                $"🟢 SIGNAL ACTIVÉ\n" +
                $"   Signal ID: {signal.Id}\n" +
                $"   User: {signal.User.Username}\n" +
                $"   {signal.Symbol} {signal.Type}\n" +
                $"   Entry: {entry} (Prix actuel: {currentPrice})\n" +
                $"   TP: {decimal.Parse(signal.TakeProfit)}, SL: {decimal.Parse(signal.StopLoss)}");
        }
    }

private async Task CheckAndCloseSignalAsync(
    TradingDbContext context,
    UserStatsService userStatsService,
    Models.Signal signal, 
    decimal currentPrice, 
    decimal entry, 
    decimal tp, 
    decimal sl)
{
    bool signalClosed = false;
    decimal profitLoss = 0;
    
    if (signal.Type == TradeType.BUY)
    {
        if (currentPrice >= tp)
        {
            signal.Status = SignalStatus.TP_HIT;
            signal.IsSuccessful = true;
            signal.ClosedAt = DateTime.UtcNow;
            signal.ClosePrice = currentPrice.ToString("F5");  // 🆕
            profitLoss = currentPrice - entry;
            signalClosed = true;
            
            _logger.LogInformation(
                $"✅ TP HIT (BUY)\n" +
                $"   Signal: {signal.Id}\n" +
                $"   User: {signal.User.Username}\n" +
                $"   {signal.Symbol}: Entry {entry} → Current {currentPrice} (TP {tp})\n" +
                $"   Profit: +{profitLoss:F2} points");
        }
        else if (currentPrice <= sl)
        {
            signal.Status = SignalStatus.SL_HIT;
            signal.IsSuccessful = false;
            signal.ClosedAt = DateTime.UtcNow;
            signal.ClosePrice = currentPrice.ToString("F5");  // 🆕
            profitLoss = currentPrice - entry; // Négatif
            signalClosed = true;
            
            _logger.LogInformation(
                $"❌ SL HIT (BUY)\n" +
                $"   Signal: {signal.Id}\n" +
                $"   User: {signal.User.Username}\n" +
                $"   {signal.Symbol}: Entry {entry} → Current {currentPrice} (SL {sl})\n" +
                $"   Loss: {profitLoss:F2} points");
        }
    }
    else if (signal.Type == TradeType.SELL)
    {
        if (currentPrice <= tp)
        {
            signal.Status = SignalStatus.TP_HIT;
            signal.IsSuccessful = true;
            signal.ClosedAt = DateTime.UtcNow;
            signal.ClosePrice = currentPrice.ToString("F5");  // 🆕
            profitLoss = entry - currentPrice;
            signalClosed = true;
            
            _logger.LogInformation(
                $"✅ TP HIT (SELL)\n" +
                $"   Signal: {signal.Id}\n" +
                $"   User: {signal.User.Username}\n" +
                $"   {signal.Symbol}: Entry {entry} → Current {currentPrice} (TP {tp})\n" +
                $"   Profit: +{profitLoss:F2} points");
        }
        else if (currentPrice >= sl)
        {
            signal.Status = SignalStatus.SL_HIT;
            signal.IsSuccessful = false;
            signal.ClosedAt = DateTime.UtcNow;
            signal.ClosePrice = currentPrice.ToString("F5");  // 🆕
            profitLoss = entry - currentPrice; // Négatif
            signalClosed = true;
            
            _logger.LogInformation(
                $"❌ SL HIT (SELL)\n" +
                $"   Signal: {signal.Id}\n" +
                $"   User: {signal.User.Username}\n" +
                $"   {signal.Symbol}: Entry {entry} → Current {currentPrice} (SL {sl})\n" +
                $"   Loss: {profitLoss:F2} points");
        }
    }

    // 🆕 CALCULER LES ANALYTICS
    if (signalClosed)
    {
        // P/L en points
        signal.ProfitLossPoints = profitLoss;
        
        // Durée du trade
        if (signal.ActivatedAt.HasValue)
        {
            var holdTime = signal.ClosedAt!.Value - signal.ActivatedAt.Value;
            signal.HoldTimeMinutes = (int)holdTime.TotalMinutes;
        }
        
        // Mettre à jour les stats
        var now = DateTime.UtcNow;
        await userStatsService.UpdateUserStatsForMonthAsync(signal.UserId, now.Year, now.Month);
        _logger.LogInformation($"📊 Stats updated for user {signal.User.Username}");
    }
}
}

// ═══════════════════════════════════════════════════════════════
// DTOs pour Twelve Data
// ═══════════════════════════════════════════════════════════════
public class TwelveDataResponse
{
    [JsonPropertyName("event")]
    public string Event { get; set; } = string.Empty;

    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }
}