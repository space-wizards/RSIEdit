using System;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Editor.Models;
using Editor.ViewModels;

namespace Editor.Views;

// ReSharper disable once PartialTypeWithSinglePart
public partial class RootFolderView : UserControl
{
    public RootFolderView()
    {
        InitializeComponent();
        this.FindControl<Button>("Close").Click += (_, _) => Closed?.Invoke();

        foreach (var name in new[] { "Tree", "Results" })
        {
            var list = this.FindControl<Control>(name);
            list.AddHandler(PointerPressedEvent, OnPressed, handledEventsToo: true);
            list.AddHandler(KeyDownEvent, (_, e) =>
            {
                if (e.Key == Key.Enter)
                    e.Handled = ToggleFolder(e) || TryOpen(e, false);
            }, RoutingStrategies.Tunnel);

            // Waits for the key to be released, so holding it does not open every RSI it passes
            list.AddHandler(KeyUpEvent, (_, e) =>
            {
                if (e.Key is Key.Up or Key.Down or Key.PageUp or Key.PageDown or Key.Home or Key.End)
                    TryOpen(e, true);
            }, handledEventsToo: true);
        }
    }

    public event Action<string, bool>? OpenRsi;

    public event Action? Closed;

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        // The arrow toggles the folder itself
        if ((e.Source as IVisual)?.FindAncestorOfType<ToggleButton>(true) != null)
            return;

        // Folders ignore ClickCount, because quick single clicks count as double clicks
        if (!ToggleFolder(e) && e.ClickCount <= 2)
            TryOpen(e, e.ClickCount == 1);
    }

    private static bool ToggleFolder(RoutedEventArgs e)
    {
        var item = (e.Source as IVisual)?.FindAncestorOfType<TreeViewItem>(true);
        if (item?.DataContext is not RsiFolder { IsFolder: true })
            return false;

        item.IsExpanded = !item.IsExpanded;
        return true;
    }

    private bool TryOpen(RoutedEventArgs e, bool preview)
    {
        var source = e.Source as IVisual;
        var item = source?.FindAncestorOfType<TreeViewItem>(true)?.DataContext ?? source?.FindAncestorOfType<ListBoxItem>(true)?.DataContext;

        var folder = item as RsiFolder ?? (item as RootSearchResult)?.Rsi;
        if (folder is not { IsRsi: true })
            return false;

        OpenRsi?.Invoke(folder.Path, preview);
        return true;
    }
}
