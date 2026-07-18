using Blazor_SignalR_TradingDashboard_App.Hubs;
using Blazor_SignalR_TradingDashboard_App.Models;
using Microsoft.AspNetCore.SignalR;

namespace Blazor_SignalR_TradingDashboard_App.Services;

/// <summary>
/// Service that manages stock data and simulates real-time price changes.
/// Broadcasts updates to all connected SignalR clients.
/// </summary>
public class StockService : BackgroundService
{
    private readonly IHubContext<StockHub> hubContext;
    private readonly ILogger<StockService> logger;
    private readonly Random random = new();

    // Sample stocks for the dashboard
    private readonly List<StockUpdate> stocks = new()
    {
        new StockUpdate { Symbol = "AAPL", Name = "Apple Inc.", Price = 229.50m, Change = 0, ChangePercent = 0, LastUpdated = DateTime.UtcNow },
        new StockUpdate { Symbol = "MSFT", Name = "Microsoft Corporation", Price = 416.75m, Change = 0, ChangePercent = 0, LastUpdated = DateTime.UtcNow },
        new StockUpdate { Symbol = "GOOGL", Name = "Alphabet Inc.", Price = 173.45m, Change = 0, ChangePercent = 0, LastUpdated = DateTime.UtcNow },
        new StockUpdate { Symbol = "AMZN", Name = "Amazon.com Inc.", Price = 195.80m, Change = 0, ChangePercent = 0, LastUpdated = DateTime.UtcNow },
        new StockUpdate { Symbol = "NVDA", Name = "NVIDIA Corporation", Price = 139.25m, Change = 0, ChangePercent = 0, LastUpdated = DateTime.UtcNow },
        new StockUpdate { Symbol = "META", Name = "Meta Platforms Inc.", Price = 598.50m, Change = 0, ChangePercent = 0, LastUpdated = DateTime.UtcNow },
        new StockUpdate { Symbol = "TSLA", Name = "Tesla Inc.", Price = 248.95m, Change = 0, ChangePercent = 0, LastUpdated = DateTime.UtcNow },
        new StockUpdate { Symbol = "NFLX", Name = "Netflix Inc.", Price = 279.35m, Change = 0, ChangePercent = 0, LastUpdated = DateTime.UtcNow }
    };

    public StockService(IHubContext<StockHub> hubContext, ILogger<StockService> logger)
    {
        this.hubContext = hubContext;
        this.logger = logger;
    }

    /// <summary>
    /// Gets the current stock watchlist.
    /// </summary>
    public List<StockUpdate> GetStocks() => new List<StockUpdate>(stocks);

    /// <summary>
    /// Executes the background service that continuously updates stock prices.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Stock Service started");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Update stock prices every 2-3 seconds
                UpdateStockPrices();

                // Broadcast the updated stock data to all connected clients
                foreach (var stock in stocks)
                {
                    await hubContext.Clients.All.SendAsync("ReceiveStockUpdate", stock, cancellationToken: stoppingToken);
                }

                // Wait before next update: random between 2-3 seconds to simulate market movement
                await Task.Delay(random.Next(2000, 3000), stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Stock Service is stopping");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred in Stock Service");
            throw;
        }
    }

    /// <summary>
    /// Simulates realistic stock price movements with random fluctuations.
    /// </summary>
    private void UpdateStockPrices()
    {
        foreach (var stock in stocks)
        {
            // Generate a random price movement between -2% and +2%
            decimal changePercent = (decimal)(random.NextDouble() * 0.04 - 0.02); // Between -0.02 and +0.02
            decimal previousPrice = stock.Price;

            // Calculate new price with the change percentage
            stock.Price = previousPrice * (1 + changePercent);

            // Round to 2 decimal places
            stock.Price = Math.Round(stock.Price, 2);

            // Calculate absolute change
            stock.Change = Math.Round(stock.Price - previousPrice, 2);

            // Calculate percentage change
            stock.ChangePercent = previousPrice != 0 ? Math.Round((stock.Change / previousPrice) * 100, 2) : 0;

            // Update the timestamp
            stock.LastUpdated = DateTime.UtcNow;

            logger.LogDebug($"Stock {stock.Symbol} updated: Price={stock.Price}, Change={stock.Change}, ChangePercent={stock.ChangePercent}%");
        }
    }
}
