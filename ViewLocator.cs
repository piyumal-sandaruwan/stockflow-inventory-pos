using Avalonia.Controls;
using Avalonia.Controls.Templates;
using System;
using InventoryManager.ViewModels;

namespace InventoryManager;

/// <summary>
/// Given a view model, returns the corresponding view if possible.
/// </summary>
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        var viewTypeName = param switch
        {
            DashboardViewModel => "InventoryManager.Views.DashboardView",
            ProductsViewModel => "InventoryManager.Views.ProductsView",
            ProductFormViewModel => "InventoryManager.Views.ProductFormView",
            BarcodeManagementViewModel => "InventoryManager.Views.BarcodeManagementView",
            PosViewModel => "InventoryManager.Views.PosView",
            MobileScannerViewModel => "InventoryManager.Views.MobileScannerView",
            PlaceholderViewModel => "InventoryManager.Views.PlaceholderView",
            _ => null
        };

        var type = viewTypeName is null ? null : Type.GetType(viewTypeName);
        return type is null
            ? new TextBlock { Text = "Page unavailable" }
            : (Control)Activator.CreateInstance(type)!;
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}
