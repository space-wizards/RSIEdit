using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Editor.Extensions;
using Editor.Models;
using Editor.ViewModels;
using Editor.Views.Events;
using ReactiveUI;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Splat;

namespace Editor.Views;

// ReSharper disable once PartialTypeWithSinglePart
public partial class RsiItemView : ReactiveUserControl<RsiItemViewModel>
{
    public static readonly FuncValueConverter<int, string> StateCount = new(n => n == 1 ? "1 state" : $"{n} states");

    public static readonly StyledProperty<double> ImageSizeProperty =
        AvaloniaProperty.Register<RsiItemView, double>(nameof(ImageSize), 96);

    public RsiItemView()
    {
        var preferences = Locator.Current.GetRequiredService<Preferences>();
        ImageSize = preferences.ImageSize;

        InitializeComponent();
        this.FindControl<ListBox>("States").PointerPressed += OnStatesPressed;

        this.WhenActivated(d =>
        {
            d.Add(this.GetObservable(ImageSizeProperty)
                .Skip(1)
                .Throttle(TimeSpan.FromMilliseconds(300), RxApp.MainThreadScheduler)
                .Subscribe(size =>
                {
                    preferences.ImageSize = size;
                    preferences.Save();
                }));

            d.Add(this.WhenAnyValue(x => x.ViewModel)
                .Subscribe(new AnonymousObserver<RsiItemViewModel?>(vm =>
                {
                    if (vm != null)
                    {
                        d.Add(vm.ImportImageInteraction.RegisterHandler(ImportImage));
                        d.Add(vm.ExportPngInteraction.RegisterHandler(ExportPng));
                        d.Add(vm.ErrorDialog.RegisterHandler(ShowError));
                        d.Add(vm.CloseInteraction.RegisterHandler(Close));
                    }
                })));
        });
    }

    public double ImageSize
    {
        get => GetValue(ImageSizeProperty);
        set => SetValue(ImageSizeProperty, value);
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnStatesPressed(object? sender, PointerPressedEventArgs e)
    {
        // Clicks on a state are already handled by the list
        if (e.KeyModifiers == KeyModifiers.None && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            ViewModel?.SelectedStates.Clear();
    }

    private void ShowError(InteractionContext<ErrorWindowViewModel, Unit> interaction)
    {
        var args = new ShowErrorEvent(interaction.Input) {RoutedEvent = MainWindow.ShowErrorEvent};
        RaiseEvent(args);

        interaction.SetOutput(Unit.Default);
    }

    private void ImportImage(InteractionContext<Unit, string> interaction)
    {
        var dialog = new OpenFileDialog
        {
            AllowMultiple = false,
            Filters = new List<FileDialogFilter>
            {
                new()
                {
                    Name = "Image Files",
                    Extensions = RsiItemViewModel.ValidExtensions,
                }
            }
        };
        var args = new OpenFileDialogEvent(dialog) {RoutedEvent = MainWindow.OpenFileEvent};
        RaiseEvent(args);

        interaction.SetOutput(args.Files.FirstOrDefault() ?? string.Empty);
    }

    private void ExportPng(InteractionContext<Image<Rgba32>, Unit> interaction)
    {
        if (ViewModel is null)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            DefaultExtension = "png",
            InitialFileName = ViewModel?.SelectedStates[0].Image.State.Name ?? string.Empty,
        };

        var args = new SaveFileDialogEvent(dialog, interaction.Input) { RoutedEvent = MainWindow.SaveFileEvent };
        RaiseEvent(args);

        interaction.SetOutput(Unit.Default);
    }

    private void Close(InteractionContext<RsiItemViewModel, Unit> interaction)
    {
        var args = new CloseRsiEvent(interaction.Input) {RoutedEvent = MainWindow.CloseRsiEvent};
        RaiseEvent(args);

        interaction.SetOutput(Unit.Default);
    }
}
