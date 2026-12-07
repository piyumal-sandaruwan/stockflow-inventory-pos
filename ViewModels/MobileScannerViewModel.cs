using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace InventoryManager.ViewModels;

public sealed record DeviceRow(string Name, string LastConnected);

public partial class MobileScannerViewModel : ViewModelBase
{
    public ObservableCollection<DeviceRow> Devices { get; } = [new("Front Counter Phone", "Today, 9:42 AM")];
    public ObservableCollection<string> ScanHistory { get; } = ["SF000048 · Wireless Mouse M720 · 10:02 AM", "SF000001 · Atlas Marker Pen · 9:58 AM"];
    [ObservableProperty] private string _pairingMessage = "Pairing code is a mock preview; no network connection is active.";
    [ObservableProperty] private string _testBarcode = string.Empty;
    [ObservableProperty] private string _connectionStatus = "Scanner disconnected";
    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void GeneratePairingCode() => PairingMessage = "Demo pairing code: SF-4821. QR pairing is not active.";
    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void TestScan() { if (!string.IsNullOrWhiteSpace(TestBarcode)) { ScanHistory.Insert(0, $"{TestBarcode} · Demo product · just now"); TestBarcode = string.Empty; } }
    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void Disconnect() => ConnectionStatus = "Scanner disconnected";
}
