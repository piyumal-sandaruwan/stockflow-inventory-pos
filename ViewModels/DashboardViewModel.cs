using System.Collections.ObjectModel;
using System.Collections.Generic;
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using InventoryManager.Models;

namespace InventoryManager.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    public string TotalProducts => "1,248";
    public string TotalStock => "8,540";
    public string LowStockProducts => "18";
    public string OutOfStockProducts => "6";
    public string TodaySales => "LKR 245,000";
    public string GrossProfit => "LKR 68,400";
    public ObservableCollection<ProductRow> Products { get; } =
    [
        new("PRD-1048", "Wireless Mouse M720", "Electronics", "LKR 8,950", 124, "In Stock"),
        new("PRD-1047", "Ceramic Coffee Mug", "Home & Living", "LKR 1,250", 8, "Low Stock"),
        new("PRD-1046", "Cotton T-Shirt — Navy", "Apparel", "LKR 3,200", 56, "In Stock"),
        new("PRD-1045", "Notebook A5 Dotted", "Stationery", "LKR 850", 0, "Out of Stock"),
        new("PRD-1044", "Desk Organizer Set", "Office Supplies", "LKR 4,750", 17, "Low Stock")
    ];

    public ObservableCollection<ActivityItem> Activities { get; } =
    [
        new("AM", "Product registered", "Atlas Marker Pen · SF000001", "10 min ago", "#2563EB"),
        new("BC", "Barcode labels prepared", "Wireless Mouse M720 · 24 labels", "22 min ago", "#7C3AED"),
        new("SK", "Stock updated", "Wireless Mouse M720 · +24 units", "35 min ago", "#059669"),
        new("SL", "Sale completed", "Order #S-2841 · LKR 12,450", "1 hour ago", "#7C3AED"),
        new("MS", "Mobile scanner connected", "Front Counter Phone", "1 hour ago", "#0891B2"),
        new("LS", "Low stock detected", "Ceramic Coffee Mug · 8 units left", "2 hours ago", "#D97706")
    ];

    public IReadOnlyList<ChartPoint> BestSellers { get; } =
    [ new("Mouse M720", 92), new("Coffee Mug", 76), new("Atlas Pen", 64), new("Notebook", 51) ];

    public IReadOnlyList<string> LowStockAlerts { get; } =
    [ "Ceramic Coffee Mug · 8 left · reorder at 12", "Desk Organizer Set · 17 left · reorder at 20", "USB-C Cable 1m · 4 left · reorder at 15" ];

    public IReadOnlyList<string> RecentSales { get; } =
    [ "INV-2841 · 10:42 AM · 3 items · LKR 12,450 · Cash", "INV-2840 · 10:18 AM · 1 item · LKR 8,950 · Card", "INV-2839 · 9:54 AM · 5 items · LKR 4,200 · Cash" ];

    public IReadOnlyList<ChartPoint> WeeklyStock { get; } =
    [
        new("Mon", 62), new("Tue", 78), new("Wed", 54), new("Thu", 88),
        new("Fri", 71), new("Sat", 96), new("Sun", 66)
    ];

    public IReadOnlyList<ChartPoint> MonthlySales { get; } =
    [
        new("Jan", 42), new("Feb", 56), new("Mar", 48), new("Apr", 72),
        new("May", 64), new("Jun", 86), new("Jul", 72), new("Aug", 96),
        new("Sep", 80), new("Oct", 108), new("Nov", 92), new("Dec", 118)
    ];

    public IReadOnlyList<CategorySlice> Categories { get; } =
    [
        new("Electronics", 34, "#2563EB"),
        new("Apparel", 26, "#7C3AED"),
        new("Home & Living", 21, "#06B6D4"),
        new("Other", 19, "#CBD5E1")
    ];

    public string WelcomeMessage => $"Here's what's happening with your store today, {DateTime.Now:dddd, MMMM d}.";
}
