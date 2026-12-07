using CommunityToolkit.Mvvm.ComponentModel;

namespace InventoryManager.ViewModels;

public partial class PlaceholderViewModel(string title, string description, string icon) : ViewModelBase
{
    public string Title { get; } = title;
    public string Description { get; } = description;
    public string Icon { get; } = icon;
    public string Status => "Planned — this module is a UI placeholder in Phase 02.";
}
