using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using MaterialDesign3.Controls;

namespace MaterialDesign3.Demo;

public static class DemoShellServices
{
    public static M3SnackbarHost? SnackbarHost { get; set; }
    public static M3DialogHost? DialogHost { get; set; }
    public static M3BottomSheet? BottomSheet { get; set; }
    public static M3SideSheet? SideSheet { get; set; }
    public static M3FabMenu? FabMenu { get; set; }
    public static Action<int>? NavigateToSection { get; set; }

    public static void ShowToast(string message, string? actionLabel = null, Action? onAction = null, bool showClose = false)
        => SnackbarHost?.Show(message, actionLabel, onAction, showClose);

    public static Task<bool> ShowDialogAsync(M3DialogRequest request)
        => DialogHost is not null ? DialogHost.ShowAsync(request) : Task.FromResult(false);

    public static void OpenBottomSheet(string header, Control content, bool isModal = true)
    {
        if (BottomSheet is null) return;
        BottomSheet.Header = header;
        BottomSheet.IsModal = isModal;
        BottomSheet.Content = content;
        BottomSheet.IsOpen = true;
    }

    public static void OpenSideSheet(string title, Control content, M3SideSheetPlacement placement = M3SideSheetPlacement.Right, bool isModal = true, Control? footer = null)
    {
        if (SideSheet is null) return;
        SideSheet.Title = title;
        SideSheet.Placement = placement;
        SideSheet.IsModal = isModal;
        SideSheet.Content = content;
        SideSheet.Footer = footer;
        SideSheet.IsOpen = true;
    }
}
