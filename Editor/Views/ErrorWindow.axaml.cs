using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Editor.Views;

// ReSharper disable once PartialTypeWithSinglePart
public partial class ErrorWindow : Window
{
    public ErrorWindow()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}