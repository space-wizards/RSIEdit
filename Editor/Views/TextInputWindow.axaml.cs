using System.Reactive;
using Avalonia;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Editor.ViewModels;
using ReactiveUI;

namespace Editor.Views;

public partial class TextInputWindow : ReactiveWindow<TextInputWindowViewModel>
{
    public TextInputWindow()
    {
        InitializeComponent();

        this.WhenActivated(d =>
        {
            d.Add(ViewModel!.ConfirmAction.RegisterHandler(Confirm));
            d.Add(ViewModel!.DeclineAction.RegisterHandler(Decline));
        });
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void Confirm(IInteractionContext<string, Unit> arg)
    {
        Close(true);
        arg.SetOutput(Unit.Default);
    }

    private void Decline(IInteractionContext<Unit, Unit> arg)
    {
        Close(false);
        arg.SetOutput(Unit.Default);
    }
}