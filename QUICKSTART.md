# Quick Start Guide - Stock Market Dashboard

## 🚀 Running the Application (30 seconds)

### Option 1: Visual Studio (Recommended)
1. Open `Blazor-SignalR-TradingDashboard-App.slnx` in Visual Studio
2. Press **F5** or select **Debug → Start Debugging**
3. The dashboard opens automatically at `https://localhost:7001/dashboard`

### Option 2: Command Line
```PowerShell
# From the solution directory
dotnet run --project Blazor-SignalR-TradingDashboard-App
```

## 📺 What You'll See

1. **Dashboard loads** with 8 major tech stocks
2. **Prices update** every 2-3 seconds in real-time
3. **Color coding**: Green for gains, Red for losses
4. **Connection status** indicator in top-right corner
5. **Market stats** showing gainers vs losers

## 🔄 Test Real-Time Synchronization

1. Open the dashboard in **Tab 1**
2. Open the same URL in **Tab 2** (or different browser)
3. Watch as both tabs receive the **same updates simultaneously**
4. Try it in **3+ tabs** to see true multi-client broadcast

## 📊 Key Features to Try

| Feature | How to Use |
|---------|-----------|
| **Real-time updates** | Watch prices change every 2-3 seconds |
| **Color indicators** | Green = up, Red = down |
| **Market stats** | Check gainers/losers at bottom |
| **Connection status** | Top-right shows "Connected" when active |
| **Responsive design** | Resize browser - table adapts |

## ⚙️ Architecture at a Glance

```
Browser Tab 1          Browser Tab 2          Browser Tab 3
     ↓                      ↓                       ↓
[Dashboard.razor] → [SignalR Connection] ← [Dashboard.razor]
                             ↓
                        [StockHub]
                             ↑
                        [StockService]
                    (Generates price changes)
```

## 🔄 How SignalR Works Here

1. **Client connects** to `/stockhub` (WebSocket)
2. **Server broadcasts** stock updates every 2-3 seconds
3. **All clients receive** updates simultaneously
4. **UI updates** automatically with new prices

## 💡 Common Tasks

### Change Stock Update Speed
Edit `StockService.cs`, line 58:
```csharp
// Current: 2-3 seconds
await Task.Delay(random.Next(2000, 3000), stoppingToken);
```

### Add a New Stock
Edit `StockService.cs`, add to the `stocks` list:
```csharp
new StockUpdate 
{ 
    Symbol = "CRM", 
    Name = "Salesforce Inc.", 
    Price = 250.00m, 
    Change = 0, 
    ChangePercent = 0 
}
```

### Customize Dashboard Title
Edit `Dashboard.razor`, line 13:
```html
<h1><span class="bi bi-graph-up"></span> Your Custom Title</h1>
```

## 🎯 Learning Outcomes

After running this app, you'll understand:
- ✅ How SignalR enables real-time communication
- ✅ How Blazor components handle live data
- ✅ How background services broadcast updates
- ✅ How multiple clients stay synchronized

## 🆘 Troubleshooting

| Problem | Solution |
|---------|----------|
| Port already in use | Change port in `launchSettings.json` |
| HTTPS certificate error | Use `dotnet dev-certs https --trust` |
| Dashboard not loading | Check browser console (F12) for errors |
| Updates not appearing | Refresh page, check connection status |

## 📖 Next Steps

1. ✅ **Run the app** - See it in action
2. 📖 **Read README.md** - Full documentation
3. 🔧 **Customize** - Add more stocks or change speeds
4. 🚀 **Deploy** - Push to Azure or your hosting provider

---

**🎉 You're all set! Enjoy the real-time stock dashboard!**

For detailed information, see [README.md](README.md)
