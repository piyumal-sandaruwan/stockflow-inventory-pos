using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System;

namespace InventoryManager.ViewModels;

public partial class CartLine(string name, decimal unitPrice, int quantity) : ObservableObject
{
    public string Name { get; } = name;
    public decimal UnitPrice { get; } = unitPrice;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    private int _quantity = quantity;
    public decimal LineTotal => UnitPrice * Quantity;
    public string UnitPriceText => UnitPrice.ToString("C2", CultureInfo.GetCultureInfo("en-LK"));
    public string LineTotalText => LineTotal.ToString("C2", CultureInfo.GetCultureInfo("en-LK"));
    partial void OnQuantityChanged(int value) => OnPropertyChanged(nameof(LineTotalText));
}

public partial class PosViewModel : ViewModelBase
{
    public ObservableCollection<CartLine> Cart { get; } = [new("Wireless Mouse M720", 8950m, 1), new("Ceramic Coffee Mug", 1250m, 2)];
    public ObservableCollection<string> Products { get; } = ["Wireless Mouse M720 · LKR 8,950", "Ceramic Coffee Mug · LKR 1,250", "Atlas Marker Pen · LKR 120"];
    [ObservableProperty] private string _barcodeInput = string.Empty;
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private decimal _discount;
    [ObservableProperty] private decimal _amountReceived = 15000m;
    [ObservableProperty] private string _paymentMethod = "Cash";
    public decimal Subtotal => Cart.Sum(x => x.LineTotal);
    public decimal Total => Math.Max(0, Subtotal - Discount);
    public decimal Change => Math.Max(0, AmountReceived - Total);
    public string SubtotalText => Subtotal.ToString("C2", CultureInfo.GetCultureInfo("en-LK"));
    public string TotalText => Total.ToString("C2", CultureInfo.GetCultureInfo("en-LK"));
    public string ChangeText => Change.ToString("C2", CultureInfo.GetCultureInfo("en-LK"));
    partial void OnDiscountChanged(decimal value) => RefreshTotals();
    partial void OnAmountReceivedChanged(decimal value) => OnPropertyChanged(nameof(ChangeText));
    private void RefreshTotals() { OnPropertyChanged(nameof(SubtotalText)); OnPropertyChanged(nameof(TotalText)); OnPropertyChanged(nameof(ChangeText)); }
    [RelayCommand] private void AddMouse() { Cart.Add(new("Wireless Mouse M720", 8950m, 1)); RefreshTotals(); }
    [RelayCommand] private void AddMarker() { Cart.Add(new("Atlas Marker Pen", 120m, 1)); RefreshTotals(); }
    [RelayCommand] private void Increase(CartLine? line) { if (line is null) return; line.Quantity++; RefreshTotals(); }
    [RelayCommand] private void Decrease(CartLine? line) { if (line is null) return; if (line.Quantity > 1) line.Quantity--; else Cart.Remove(line); RefreshTotals(); }
    [RelayCommand] private void Remove(CartLine? line) { if (line is not null) Cart.Remove(line); RefreshTotals(); }
    [RelayCommand] private void Scan() { if (BarcodeInput.StartsWith("SF", StringComparison.OrdinalIgnoreCase)) AddMarker(); else if (!string.IsNullOrWhiteSpace(BarcodeInput)) AddMouse(); BarcodeInput = string.Empty; }
    [RelayCommand] private void CompleteSale() { if (AmountReceived < Total && PaymentMethod == "Cash") { ScanMessage = "Amount received is below the total."; return; } ScanMessage = "Demo checkout complete. No sale was saved and stock was not changed."; }
    [RelayCommand] private void CancelSale() { Cart.Clear(); RefreshTotals(); ScanMessage = "Demo cart cleared."; }
    [ObservableProperty] private string _scanMessage = "Demo cart only — inventory is not deducted.";
}
