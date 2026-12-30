using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using Avalonia.ReactiveUI;
using Editor.ViewModels;
using Editor.Views.Events;
using ReactiveUI;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Editor.Views;

// ReSharper disable once PartialTypeWithSinglePart
public partial class RsiItemView : ReactiveUserControl<RsiItemViewModel>
{
    public RsiItemView()
    {
        InitializeComponent();

        this.WhenActivated(d =>
        {
            d.Add(this.WhenAnyValue(x => x.ViewModel)
                .Subscribe(new AnonymousObserver<RsiItemViewModel?>(vm =>
                {
                    if (vm != null)
                    {
                        d.Add(vm.ImportImageInteraction.RegisterHandler(ImportImage));
                        d.Add(vm.ExportPngInteraction.RegisterHandler(ExportPng));
                        d.Add(vm.ErrorDialog.RegisterHandler(ShowError));
                        d.Add(vm.CloseInteraction.RegisterHandler(Close));
                        d.Add(vm.VisibleStates.Subscribe(new AnonymousObserver<RsiStateViewModel>(s => d.Add(s.Image.Preview))));
                        d.Add(vm);
                    }
                })));
        });
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void ShowError(IInteractionContext<ErrorWindowViewModel, Unit> interaction)
    {
        var args = new ShowErrorEvent(interaction.Input) {RoutedEvent = MainWindow.ShowErrorEvent};
        RaiseEvent(args);

        interaction.SetOutput(Unit.Default);
    }

    private async Task ImportImage(IInteractionContext<Unit, string> interaction)
    {
        var options = new FilePickerOpenOptions()
        {
            AllowMultiple = false,
            FileTypeFilter = new List<FilePickerFileType>
            {
                new("Image Files")
                {
                    Patterns = RsiItemViewModel.ValidPatterns
                }
            }
        };
        TaskCompletionSource tcs = new();
        var args = new OpenFileDialogEvent(options, tcs) {RoutedEvent = MainWindow.OpenFileEvent};
        RaiseEvent(args);
        
        await tcs.Task;
        interaction.SetOutput(args.Files.FirstOrDefault() ?? string.Empty);
    }

    private async Task ExportPng(IInteractionContext<Image<Rgba32>, Unit> interaction)
    {
        if (ViewModel is null)
        {
            return;
        }

        var options = new FilePickerSaveOptions()
        {
            DefaultExtension = ".png",
            SuggestedFileType = FilePickerFileTypes.ImagePng,
            SuggestedFileName = ViewModel?.SelectedStates[0].Image.State.Name ?? string.Empty,
            FileTypeChoices = [FilePickerFileTypes.ImageAll]
        };

        TaskCompletionSource tcs = new();
        var args = new SaveFileDialogEvent(options, interaction.Input, tcs) { RoutedEvent = MainWindow.SaveFileEvent };
        RaiseEvent(args);

        await tcs.Task;
        interaction.SetOutput(Unit.Default);
    }

    private void Close(IInteractionContext<RsiItemViewModel, Unit> interaction)
    {
        var args = new CloseRsiEvent(interaction.Input) {RoutedEvent = MainWindow.CloseRsiEvent};
        RaiseEvent(args);

        interaction.SetOutput(Unit.Default);
    }
}
