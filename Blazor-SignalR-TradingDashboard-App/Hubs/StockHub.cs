using Microsoft.AspNetCore.SignalR;
using Blazor_SignalR_TradingDashboard_App.Models;

namespace Blazor_SignalR_TradingDashboard_App.Hubs;

/// <summary>
/// SignalR Hub for real-time stock price updates.
/// Clients connect to this hub to receive stock price notifications.
/// </summary>
public class StockHub : Hub
{
    private readonly ILogger<StockHub> logger;

    public StockHub(ILogger<StockHub> logger)
    {
        this.logger = logger;
    }

    /// <summary>
    /// Called when a client connects to the hub.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        logger.LogInformation($"Client connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Called when a client disconnects from the hub.
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        logger.LogInformation($"Client disconnected: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Notifies all connected clients about a stock price update.
    /// Called by the StockService.
    /// </summary>
    public async Task NotifyStockUpdate(StockUpdate stockUpdate)
    {
        await Clients.All.SendAsync("ReceiveStockUpdate", stockUpdate);
    }

    /// <summary>
    /// Notifies all connected clients about initial stock data (watchlist).
    /// </summary>
    public async Task SendInitialStocks(List<StockUpdate> stocks)
    {
        await Clients.Caller.SendAsync("ReceiveInitialStocks", stocks);
    }
}
