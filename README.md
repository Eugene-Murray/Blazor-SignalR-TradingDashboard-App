# Stock Market Dashboard with SignalR

<img width="1167" height="702" alt="image" src="https://github.com/user-attachments/assets/03bddbf3-e8a1-47d5-a3ac-f5da6343f08e" />


A real-time stock market dashboard built with Blazor and SignalR for live stock price updates.

## 📊 Features

- **Real-Time Updates**: WebSocket-based real-time stock price updates using SignalR
- **Live Dashboard**: Comprehensive stock market dashboard displaying multiple stocks
- **Price Change Indicators**: Color-coded indicators for price gains (green) and losses (red)
- **Market Statistics**: Real-time market stats showing gainers, losers, and connection status
- **Responsive Design**: Mobile-friendly responsive layout using Bootstrap 5
- **Automatic Reconnection**: Built-in reconnection logic with exponential backoff
- **Simulated Data**: Uses simulated realistic stock price movements (±2% per update)

## 🏗️ Architecture

### Server-Side (ASP.NET Core)
- **StockHub**: SignalR hub managing client connections and broadcasts
- **StockService**: Background service that simulates stock price changes
- **Program.cs**: Configures SignalR, response compression, and hosted services

### Client-Side (Blazor WebAssembly)
- **Dashboard.razor**: Main dashboard component with real-time updates
- **StockUpdate.cs**: Data model for stock information
- **dashboard.css**: Comprehensive styling and animations

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK or later
- Visual Studio 2022 Community (or Visual Studio Code with C# Dev Kit)
- A modern web browser (Chrome, Edge, Firefox)

### Running the Application

#### With Visual Studio
1. Open the solution file: `Blazor-SignalR-TradingDashboard-App.slnx`
2. Set the server project as the startup project
3. Press **F5** to run with debugging or **Ctrl+F5** without debugging
4. The dashboard will open at `https://localhost:7001/dashboard` (or similar port)

#### With .NET CLI
```PowerShell
# Navigate to the solution root
cd C:\Users\eugen\source\repos\Hacking\DotNet\blazor\Blazor-SignalR-TradingDashboard-App

# Run the server project
dotnet watch run --project "Blazor-SignalR-TradingDashboard-App"
```

#### Testing in Multiple Tabs/Browsers
1. Copy the dashboard URL from the address bar
2. Open new browser tabs/windows
3. Paste the URL in each to see synchronized real-time updates across all clients

## 📡 How SignalR Works in This App

### Connection Flow
```
Client connects → Dashboard.razor OnInitializedAsync()
    ↓
HubConnectionBuilder creates connection to /stockhub
    ↓
Connection established (WebSocket)
    ↓
Client subscribes to: "ReceiveStockUpdate" messages
    ↓
StockService broadcasts updates every 2-3 seconds
    ↓
All connected clients receive updates in real-time
```

### Key SignalR Methods

**Server-Side (StockHub)**:
- `NotifyStockUpdate(StockUpdate)` - Broadcasts a stock update to all clients
- `SendInitialStocks(List<StockUpdate>)` - Sends initial data to newly connected client

**Client-Side (Dashboard.razor)**:
- `hubConnection.On<StockUpdate>("ReceiveStockUpdate", ...)` - Listens for stock updates
- `hubConnection.StartAsync()` - Initiates connection
- `hubConnection.DisposeAsync()` - Closes connection on component disposal

## 📂 File Structure

```
Blazor-SignalR-TradingDashboard-App/
├── Hubs/
│   └── StockHub.cs                 # SignalR hub for stock updates
├── Services/
│   └── StockService.cs             # Background service simulating prices
├── Models/
│   └── StockUpdate.cs              # Server-side data model
└── Program.cs                       # Server configuration

Blazor-SignalR-TradingDashboard-App.Client/
├── Pages/
│   └── Dashboard.razor             # Main dashboard component
├── Models/
│   └── StockUpdate.cs              # Client-side data model
├── css/
│   └── dashboard.css               # Dashboard styling
└── Program.cs                       # Client configuration
```

## 🎨 Dashboard Features

### Main Table
- **Symbol**: Stock ticker (AAPL, MSFT, GOOGL, etc.)
- **Company Name**: Full company names
- **Price**: Current stock price in USD
- **Change**: Absolute price change with indicator icon
- **Change %**: Percentage change from previous price
- **Status**: Visual indicator (Up/Down badge)

### Color Coding
- **Green (Success)**: Stock price increased
- **Red (Danger)**: Stock price decreased

### Status Section
- **Total Stocks**: Number of stocks being tracked
- **Gainers**: Number of stocks with positive change
- **Losers**: Number of stocks with negative change
- **Connection Status**: Real-time connection indicator

## 🔧 Customization

### Add More Stocks
Edit `StockService.cs` and add more stocks to the `stocks` list:

```csharp
new StockUpdate { 
    Symbol = "NEW", 
    Name = "New Company", 
    Price = 100.00m, 
    Change = 0, 
    ChangePercent = 0, 
    LastUpdated = DateTime.UtcNow 
}
```

### Adjust Update Frequency
In `StockService.cs`, modify the delay in `ExecuteAsync()`:

```csharp
// Current: 2-3 seconds
await Task.Delay(random.Next(2000, 3000), stoppingToken);

// Change to: 1-2 seconds (faster)
await Task.Delay(random.Next(1000, 2000), stoppingToken);
```

### Integrate Real Stock Data
Replace the simulated price generation with actual API calls:
1. Use a stock API (Alpha Vantage, IEX Cloud, Polygon.io, etc.)
2. Modify `UpdateStockPrices()` method in `StockService.cs`
3. Keep the SignalR broadcast mechanism unchanged

## 📊 Sample Data

The dashboard includes these sample stocks:
- AAPL - Apple Inc. ($229.50)
- MSFT - Microsoft Corporation ($416.75)
- GOOGL - Alphabet Inc. ($173.45)
- AMZN - Amazon.com Inc. ($195.80)
- NVDA - NVIDIA Corporation ($139.25)
- META - Meta Platforms Inc. ($598.50)
- TSLA - Tesla Inc. ($248.95)
- NFLX - Netflix Inc. ($279.35)

## 🌐 Technology Stack

- **Frontend**: Blazor WebAssembly, Bootstrap 5
- **Backend**: ASP.NET Core 10, C# 13
- **Real-Time Communication**: SignalR with WebSocket
- **Build & Deployment**: .NET CLI, Visual Studio
- **Browser APIs**: HTML5, CSS3, JavaScript Interop

## 🔐 Performance Considerations

1. **Response Compression**: Enabled for WebSocket messages
2. **Update Throttling**: Limited to 2-3 second intervals
3. **Client-Side Rendering**: Uses WebAssembly for better performance
4. **Efficient DOM Updates**: Only updates changed properties

## 🐛 Troubleshooting

### Connection Issues
- Ensure HTTPS is enabled
- Check firewall settings for WebSocket connections
- Verify `/stockhub` endpoint is properly mapped

### No Real-Time Updates
- Check browser console (F12) for errors
- Verify SignalR connection status in the dashboard
- Ensure StockService is properly registered in Program.cs

### Build Errors
- Clean and rebuild: `dotnet clean && dotnet build`
- Delete bin/obj folders if needed
- Restore NuGet packages: `dotnet restore`

## 📚 References

- [ASP.NET Core SignalR Tutorial](https://learn.microsoft.com/en-us/aspnet/core/signalr/get-started)
- [Blazor Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [SignalR Client API Reference](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.signalr.client)
- [Bootstrap 5 Documentation](https://getbootstrap.com/docs/5.0/)

## 📝 License

This project is provided as-is for educational and demonstration purposes.

## 🎓 Learning Points

This implementation demonstrates:
- SignalR real-time communication patterns
- Blazor WebAssembly component lifecycle
- ASP.NET Core hosted services
- BackgroundService implementation
- Response compression for WebSocket
- Reactive UI updates with SignalR

---

**Happy Trading! 📈**
