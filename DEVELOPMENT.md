# Development Setup & Configuration Guide

## Environment Setup

### System Requirements
- ✅ Windows 10/11, macOS, or Linux
- ✅ .NET 10 SDK or later
- ✅ Visual Studio 2022 Community (latest) OR VS Code + C# Dev Kit
- ✅ Modern web browser (Chrome, Edge, Firefox, Safari)
- ✅ 500MB free disk space

### Verify Installation

```PowerShell
# Check .NET version
dotnet --version
# Expected: 10.0.x or later

# Check available SDKs
dotnet --list-sdks
```

## Project Structure Details

### Server Project: `Blazor-SignalR-TradingDashboard-App`
**Purpose**: ASP.NET Core backend with SignalR hub and business logic

**Key Components**:
```
Program.cs
├── Registers SignalR services
├── Configures response compression
├── Registers StockService as hosted service
└── Maps StockHub to /stockhub endpoint

Hubs/
└── StockHub.cs
    ├── Inherits from Hub
    ├── Manages client connections
    ├── Broadcasts updates to all clients
    └── Public methods called by StockService

Services/
└── StockService.cs
    ├── Inherits from BackgroundService
    ├── Runs continuously in background
    ├── Keeps List<StockUpdate> in memory
    ├── Updates prices every 2-3 seconds
    └── Broadcasts via HubContext

Models/
└── StockUpdate.cs
    ├── Data transfer object (DTO)
    ├── Serializable to/from JSON
    └── Contains all stock information
```

### Client Project: `Blazor-SignalR-TradingDashboard-App.Client`
**Purpose**: Blazor WebAssembly frontend for interactive dashboard

**Key Components**:
```
Pages/
└── Dashboard.razor
    ├── Routed to /dashboard
    ├── Interactive WebAssembly component
    ├── Creates HubConnection to server
    ├── Listens to "ReceiveStockUpdate" messages
    ├── Renders responsive stock table
    └── Updates UI in real-time

Models/
└── StockUpdate.cs
    ├── Client-side model (mirrors server)
    ├── Used for type safety
    └── Aids in JSON deserialization

css/
└── dashboard.css
    ├── Bootstrap 5 integration
    ├── Custom dashboard styling
    ├── Responsive breakpoints
    ├── Color-coded indicators
    └── Smooth animations
```

## Configuration Files

### Server Config: `Program.cs`

```csharp
// SignalR Configuration
builder.Services.AddSignalR();

// Response Compression (important for WebSocket)
builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes
        .Concat(["application/octet-stream"]);
});

// Background Service
builder.Services.AddHostedService<StockService>();

// Middleware
app.UseResponseCompression();
app.MapHub<StockHub>("/stockhub");
```

### Launch Configuration

**HTTPS Port**: `7001` (via `launchSettings.json`)

To change port:
1. Right-click server project → Properties → Debug
2. Modify "https" port under "Profiles"
3. Update dashboard URL in `Dashboard.razor` if needed

## Customization Checklist

### ✅ Add More Stocks
**File**: `Services/StockService.cs`

```csharp
stocks = new()
{
    // ... existing stocks ...
    new StockUpdate { 
        Symbol = "IBM",
        Name = "IBM Corporation",
        Price = 180.00m,
        Change = 0,
        ChangePercent = 0
    }
};
```

### ✅ Change Update Frequency
**File**: `Services/StockService.cs` → `ExecuteAsync()` method

```csharp
// Slower updates (5 seconds)
await Task.Delay(random.Next(5000, 6000), stoppingToken);

// Faster updates (1 second)
await Task.Delay(random.Next(1000, 1500), stoppingToken);
```

### ✅ Adjust Price Volatility
**File**: `Services/StockService.cs` → `UpdateStockPrices()` method

```csharp
// More volatile (±5% per update)
decimal changePercent = (decimal)(random.NextDouble() * 0.10 - 0.05);

// More stable (±0.5% per update)
decimal changePercent = (decimal)(random.NextDouble() * 0.01 - 0.005);
```

### ✅ Customize Dashboard Colors
**File**: `css/dashboard.css`

```css
:root {
    --primary-color: #0d6efd;    /* Blue */
    --success-color: #198754;    /* Green for gains */
    --danger-color: #dc3545;     /* Red for losses */
}
```

### ✅ Connect Real Stock API
**File**: `Services/StockService.cs` → `UpdateStockPrices()` method

```csharp
private async Task UpdateStockPricesAsync()
{
    // Replace with real API call
    var response = await _httpClient.GetAsync("https://api.example.com/prices");
    var data = await response.Content.ReadAsAsync<StockPriceData>();

    foreach (var stock in stocks)
    {
        var realPrice = data.GetPrice(stock.Symbol);
        // Update stock data
    }
}
```

## Debugging Guide

### Enable Detailed Logging

**Server-Side**:
```csharp
// In Program.cs
var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.SetMinimumLevel(LogLevel.Debug);
});
```

**Client-Side**:
```csharp
// In Dashboard.razor
hubConnection = new HubConnectionBuilder()
    .WithUrl(Navigation.ToAbsoluteUri("/stockhub"))
    .ConfigureLogging(logging => logging.AddConsole())
    .Build();
```

### View SignalR Hub Logs
```PowerShell
# Run with verbose SignalR logging
# Set environment variable
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run
```

### Browser DevTools
1. Press **F12** to open Developer Tools
2. Go to **Console** tab
3. Look for connection logs and any JavaScript errors
4. Use **Network** tab to monitor WebSocket connections

## Performance Optimization Tips

### 1. Response Compression
✅ **Already enabled** in `Program.cs`
- Reduces WebSocket message size by ~80%
- Essential for frequent updates

### 2. Update Batching
Consider batching updates if message frequency increases:
```csharp
// Send multiple updates in one batch
var batch = stocks.Take(3).ToList();
await Clients.All.SendAsync("ReceiveStockUpdates", batch);
```

### 3. Client-Side Optimization
```csharp
// Only update if price actually changed
if (existingStock.Price != stockUpdate.Price)
{
    existingStock.Price = stockUpdate.Price;
    // ... update other fields
    StateHasChanged();
}
```

## Deployment Preparation

### Before Going to Production

- [ ] Switch to real stock data API
- [ ] Implement API rate limiting
- [ ] Add authentication/authorization
- [ ] Configure HTTPS certificates
- [ ] Set up monitoring and logging
- [ ] Database for historical data (optional)
- [ ] Cache frequently accessed data
- [ ] Load test with multiple clients

### Azure Deployment
```PowerShell
# Publish to Azure App Service
dotnet publish -c Release

# Use Azure resources:
# - App Service for hosting
# - SignalR Service for scale-out
# - Application Insights for monitoring
```

## Troubleshooting Common Issues

### Issue: "System.InvalidOperationException: SignalR requires HTTPS"
**Solution**: 
1. Ensure running on HTTPS localhost
2. Or disable HTTPS requirement in development:
   ```csharp
   app.UseHsts(); // Ensure this is in non-development environment
   ```

### Issue: "Cannot connect to /stockhub"
**Solution**:
1. Verify endpoint is mapped: `app.MapHub<StockHub>("/stockhub");`
2. Check server is running
3. Check network tab in browser DevTools
4. Ensure port matches (7001 or configured port)

### Issue: "UI not updating with new prices"
**Solution**:
1. Check browser console for errors
2. Verify connection status in dashboard
3. Check `StateHasChanged()` is called
4. Inspect network traffic in DevTools

### Issue: "Build fails with namespace not found"
**Solution**:
1. Clean solution: `dotnet clean`
2. Restore packages: `dotnet restore`
3. Rebuild: `dotnet build`
4. Check all `using` statements match actual namespaces

## Testing Checklist

- [ ] Single client dashboard displays all stocks
- [ ] Prices update every 2-3 seconds
- [ ] Green color for positive changes
- [ ] Red color for negative changes
- [ ] Multiple tabs show synchronized updates
- [ ] Connection status indicator works
- [ ] Dashboard stats (gainers/losers) are accurate
- [ ] Mobile responsive layout works
- [ ] No console JavaScript errors
- [ ] Component properly disposes connection

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2026 | Initial release with 8 sample stocks, simulated data |

## Support & References

- [SignalR Documentation](https://learn.microsoft.com/en-us/aspnet/core/signalr/)
- [Blazor Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [.NET 10 Release Notes](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10)
- [ASP.NET Core Performance](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/)

---

**Happy Developing! 🚀**
