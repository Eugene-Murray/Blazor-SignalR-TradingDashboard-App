namespace Blazor_SignalR_TradingDashboard_App.Client.Models;

/// <summary>
/// Represents a real-time stock price update.
/// </summary>
public class StockUpdate
{
    /// <summary>
    /// The stock ticker symbol (e.g., "AAPL", "GOOGL", "MSFT").
    /// </summary>
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// The company name or full name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The current price of the stock.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// The price change from previous close (absolute value).
    /// </summary>
    public decimal Change { get; set; }

    /// <summary>
    /// The percentage change from previous close.
    /// </summary>
    public decimal ChangePercent { get; set; }

    /// <summary>
    /// The timestamp of the last update.
    /// </summary>
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Determines if the change is positive or negative.
    /// </summary>
    public bool IsPositive => Change >= 0;
}
