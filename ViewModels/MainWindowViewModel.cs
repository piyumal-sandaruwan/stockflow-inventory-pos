using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Linq;
using System;

namespace InventoryManager.ViewModels;

public partial class NavigationItem(string section, string title, string icon, string description, bool isSectionStart) : ObservableObject
{
    public string Section { get; } = section;
    public string Title { get; } = title;
    public string Icon { get; } = icon;
    public string Description { get; } = description;
    public bool IsSectionStart { get; } = isSectionStart;
    [ObservableProperty] private bool _isSelected;
    [ObservableProperty] private bool _isLabelVisible = true;
    public string LabelForeground => IsSelected ? "White" : "#CBD5E1";

    partial void OnIsSelectedChanged(bool value) => OnPropertyChanged(nameof(LabelForeground));
}

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel() => NavigationItems[0].IsSelected = true;

    public ObservableCollection<NavigationItem> NavigationItems { get; } =
    [
        new("OVERVIEW", "Dashboard", "⌂", "Store performance and inventory overview.", true),
        new("INVENTORY", "Products", "▣", "Browse and manage your product catalogue.", true),
        new("INVENTORY", "Categories", "▦", "Organize products into clear categories.", false),
        new("INVENTORY", "Stock Management", "⇅", "Review stock levels and movement history.", false),
        new("INVENTORY", "Suppliers", "▤", "Manage supplier records and contacts.", false),
        new("INVENTORY", "Purchases", "＋", "Review incoming stock and purchase orders.", false),
        new("SALES", "Point of Sale (POS)", "▣", "Create a checkout with the local demo cart.", true),
        new("SALES", "Sales History", "◷", "Review previous sales and invoices.", false),
        new("SALES", "Returns", "↶", "Review returns and adjustments.", false),
        new("TOOLS", "Barcode Generator", "▥", "Prepare product barcode details.", true),
        new("TOOLS", "Barcode Printing", "▤", "Preview barcode label layouts.", false),
        new("TOOLS", "Mobile Scanner", "⌁", "Pair a smartphone scanner in a future phase.", false),
        new("TOOLS", "Connected Devices", "⌘", "Review paired scanner devices.", false),
        new("INSIGHTS", "Reports", "▤", "Explore operational report areas.", true),
        new("INSIGHTS", "Analytics", "↗", "View sales and profit insights.", false),
        new("SYSTEM", "User Management", "♙", "Manage staff access in a future phase.", true),
        new("SYSTEM", "Settings", "⚙", "Configure StockFlow preferences.", false),
        new("SYSTEM", "Backup & Restore", "⤒", "Plan local backup and restoration workflows.", false)
    ];

    [ObservableProperty] private string _currentPageTitle = "Dashboard";
    [ObservableProperty] private object _currentPage = new DashboardViewModel();
    [ObservableProperty] private bool _isSidebarCollapsed;
    [ObservableProperty] private bool _isScannerConnected;
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private string _selectedPageTitle = "Dashboard";
    public string WelcomeMessage => $"Welcome back, Alex · {DateTime.Now:dddd, MMMM d}";

    public string SidebarWidth => IsSidebarCollapsed ? "76" : "258";
    public bool IsSidebarExpanded => !IsSidebarCollapsed;
    public string ScannerStatus => IsScannerConnected ? "Scanner connected" : "Scanner disconnected";
    public string ScannerAccent => IsScannerConnected ? "#059669" : "#64748B";

    partial void OnIsSidebarCollapsedChanged(bool value)
    {
        OnPropertyChanged(nameof(SidebarWidth));
        OnPropertyChanged(nameof(IsSidebarExpanded));
        foreach (var item in NavigationItems) item.IsLabelVisible = !value;
    }
    partial void OnIsScannerConnectedChanged(bool value)
    {
        OnPropertyChanged(nameof(ScannerStatus));
        OnPropertyChanged(nameof(ScannerAccent));
    }

    [RelayCommand]
    private void Navigate(NavigationItem? item)
    {
        if (item is null) return;
        foreach (var navigationItem in NavigationItems) navigationItem.IsSelected = navigationItem.Title == item.Title;
        if (item.Title == "Add Product")
            NavigationItems.First(x => x.Title == "Products").IsSelected = true;
        OnPropertyChanged(nameof(NavigationItems));
        CurrentPageTitle = item.Title;
        SelectedPageTitle = item.Title;
        CurrentPage = item.Title switch
        {
            "Dashboard" => new DashboardViewModel(),
            "Products" => new ProductsViewModel(OpenAddProduct),
            "Add Product" => new ProductFormViewModel(() => Navigate(NavigationItems.First(x => x.Title == "Products"))),
            "Barcode Printing" or "Barcode Generator" => new BarcodeManagementViewModel(),
            "Point of Sale (POS)" => new PosViewModel(),
            "Mobile Scanner" or "Connected Devices" => new MobileScannerViewModel(),
            _ => new PlaceholderViewModel(item.Title, item.Description, item.Icon)
        };
    }

    [RelayCommand]
    private void ToggleSidebar() => IsSidebarCollapsed = !IsSidebarCollapsed;

    [RelayCommand]
    private void ToggleScanner() => IsScannerConnected = !IsScannerConnected;

    [RelayCommand]
    private void AddProduct() => OpenAddProduct();

    [RelayCommand]
    private void OpenAddProduct()
    {
        Navigate(new NavigationItem("INVENTORY", "Add Product", "＋", "Register an item in your catalogue.", false));
    }
}
