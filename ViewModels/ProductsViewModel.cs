using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using InventoryManager.Models;

namespace InventoryManager.ViewModels;

public partial class ProductsViewModel(Action openAddProduct) : ViewModelBase
{
    public ObservableCollection<ProductRow> Products { get; } =
    [
        new("SF000048", "Wireless Mouse M720", "Electronics", "LKR 8,950", 124, "In Stock"),
        new("SF000047", "Ceramic Coffee Mug", "Home & Living", "LKR 1,250", 8, "Low Stock"),
        new("SF000001", "Atlas Marker Pen", "Stationery", "LKR 120", 30, "In Stock"),
        new("SF000045", "Notebook A5 Dotted", "Stationery", "LKR 850", 0, "Out of Stock")
    ];
    [RelayCommand] private void AddProduct() => openAddProduct();
}

// Uses an action callback to request shell navigation.

