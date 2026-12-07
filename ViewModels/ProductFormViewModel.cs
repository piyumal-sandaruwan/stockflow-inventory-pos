using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Globalization;

namespace InventoryManager.ViewModels;

public partial class ProductFormViewModel : ViewModelBase
{
    private readonly Action _close;
    private bool _labelQuantityEdited;
    public ProductFormViewModel(Action close)
    {
        _close = close;
        _labelQuantity = InitialStock;
    }

    [ObservableProperty] private string _name = "Atlas Marker Pen";
    [ObservableProperty] private string _brand = "Atlas";
    [ObservableProperty] private string _category = "Stationery";
    [ObservableProperty] private string _description = "";
    [ObservableProperty] private string _variant = "Black";
    [ObservableProperty] private string _unit = "Piece";
    [ObservableProperty] private decimal _purchasePrice = 80m;
    [ObservableProperty] private decimal _sellingPrice = 120m;
    [ObservableProperty] private decimal _discount;
    [ObservableProperty] private int _initialStock = 30;
    [ObservableProperty] private int _reorderLevel = 5;
    [ObservableProperty] private string _supplier = "Atlas Distributors";
    [ObservableProperty] private string _location = "Aisle 2 · Shelf B";
    [ObservableProperty] private int _labelQuantity = 30;
    [ObservableProperty] private string _labelSize = "50 × 25 mm";
    [ObservableProperty] private string _customLabelWidth = "50";
    [ObservableProperty] private string _customLabelHeight = "25";
    [ObservableProperty] private bool _generateBarcode = true;
    [ObservableProperty] private bool _useExistingBarcode;
    [ObservableProperty] private bool _generateLabelsAfterSave = true;
    [ObservableProperty] private string _existingBarcode = "";
    [ObservableProperty] private string _validationMessage = "";
    [ObservableProperty] private bool _showValidation;

    public ObservableCollection<string> Categories { get; } = ["Stationery", "Electronics", "Apparel", "Home & Living"];
    public ObservableCollection<string> Units { get; } = ["Piece", "Box", "Pack", "Kilogram", "Litre"];
    public ObservableCollection<string> LabelSizes { get; } = ["40 × 20 mm", "50 × 25 mm", "50 × 30 mm", "70 × 40 mm", "Custom size"];
    public string SkuPreview => "SF000001";
    public string BarcodePreview => UseExistingBarcode
        ? ExistingBarcode
        : GenerateBarcode ? SkuPreview : string.Empty;
    public string GrossProfit => (SellingPrice - PurchasePrice - Discount).ToString("C2", CultureInfo.GetCultureInfo("en-LK"));
    public string ProfitMargin => SellingPrice <= 0 ? "0.0%" : $"{(SellingPrice - PurchasePrice - Discount) / SellingPrice:P1}";
    public bool IsCustomLabelSize => LabelSize == "Custom size";
    partial void OnSellingPriceChanged(decimal value) { OnPropertyChanged(nameof(GrossProfit)); OnPropertyChanged(nameof(ProfitMargin)); }
    partial void OnPurchasePriceChanged(decimal value) { OnPropertyChanged(nameof(GrossProfit)); OnPropertyChanged(nameof(ProfitMargin)); }
    partial void OnDiscountChanged(decimal value) { OnPropertyChanged(nameof(GrossProfit)); OnPropertyChanged(nameof(ProfitMargin)); }
    partial void OnUseExistingBarcodeChanged(bool value) => OnPropertyChanged(nameof(BarcodePreview));
    partial void OnExistingBarcodeChanged(string value) => OnPropertyChanged(nameof(BarcodePreview));
    partial void OnGenerateBarcodeChanged(bool value) => OnPropertyChanged(nameof(BarcodePreview));
    partial void OnLabelSizeChanged(string value) => OnPropertyChanged(nameof(IsCustomLabelSize));
    partial void OnInitialStockChanged(int value)
    {
        if (_labelQuantityEdited) return;
        _labelQuantity = value;
        OnPropertyChanged(nameof(LabelQuantity));
    }
    partial void OnLabelQuantityChanged(int value) => _labelQuantityEdited = true;

    [RelayCommand]
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Name)) ValidationMessage = "Enter a product name to continue.";
        else if (PurchasePrice < 0 || SellingPrice < 0 || Discount < 0) ValidationMessage = "Prices and discount must be zero or more.";
        else if (SellingPrice < PurchasePrice + Discount) ValidationMessage = "Selling price must cover purchase price and discount.";
        else if (InitialStock < 0 || ReorderLevel < 0 || LabelQuantity < 0) ValidationMessage = "Stock, reorder level and label quantity cannot be negative.";
        else if (UseExistingBarcode && string.IsNullOrWhiteSpace(ExistingBarcode)) ValidationMessage = "Enter the existing barcode or choose automatic barcode preview.";
        else if (!UseExistingBarcode && !GenerateBarcode) ValidationMessage = "Choose automatic barcode generation or enter an existing barcode.";
        else { ShowValidation = false; _close(); return; }
        ShowValidation = true;
    }
    [RelayCommand] private void Cancel() => _close();
}

