using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;

namespace InventoryManager.ViewModels;

public partial class BarcodeManagementViewModel : ViewModelBase
{
    public ObservableCollection<string> Products { get; } = ["Atlas Marker Pen · SF000001", "Wireless Mouse M720 · SF000048", "Ceramic Coffee Mug · SF000047"];
    public ObservableCollection<string> LabelSizes { get; } = ["40 × 20 mm", "50 × 25 mm", "50 × 30 mm", "70 × 40 mm", "Custom size"];
    [ObservableProperty] private string _selectedProduct = "Atlas Marker Pen · SF000001";
    public string SelectedBarcode => SelectedProduct.Split('·').Last().Trim();
    public string SelectedProductName => SelectedProduct.Split('·')[0].Trim();
    public string SelectedProductPrice => SelectedBarcode switch
    {
        "SF000048" => "LKR 8,950.00",
        "SF000047" => "LKR 1,250.00",
        _ => "LKR 120.00"
    };
    partial void OnSelectedProductChanged(string value)
    {
        OnPropertyChanged(nameof(SelectedBarcode));
        OnPropertyChanged(nameof(SelectedProductName));
        OnPropertyChanged(nameof(SelectedProductPrice));
    }
    [ObservableProperty] private string _selectedSize = "50 × 25 mm";
    [ObservableProperty] private string _customWidth = "50";
    [ObservableProperty] private string _customHeight = "25";
    public bool IsCustomSize => SelectedSize == "Custom size";
    partial void OnSelectedSizeChanged(string value) => OnPropertyChanged(nameof(IsCustomSize));
    [ObservableProperty] private int _labelQuantity = 30;
    [ObservableProperty] private bool _includeProductName = true;
    [ObservableProperty] private bool _includePrice = true;
    [ObservableProperty] private bool _isA4Layout = true;
    [ObservableProperty] private string _message = "Code 128 barcode is generated locally for the selected demo product.";
    [RelayCommand] private void Preview() => Message = $"Code 128 preview generated for {SelectedBarcode}.";
    [RelayCommand] private void Print() => Message = "Printing is planned; no printer was contacted.";
    [RelayCommand] private void Export() => Message = "PDF export is planned; no file was created.";
    [RelayCommand] private void Reprint() => Message = "Reprint is planned; no labels were sent to a printer.";
}
