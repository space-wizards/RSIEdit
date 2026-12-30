using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Editor.Views.Events;

public class SaveFileDialogEvent : RoutedEventArgs
{
    public SaveFileDialogEvent(FilePickerSaveOptions dialogOptions, Image<Rgba32> png, TaskCompletionSource tcs)
    {
        DialogOptions = dialogOptions;
        Png = png;
        Tcs = tcs;
    }

    public TaskCompletionSource Tcs { get; }
    public FilePickerSaveOptions DialogOptions { get; }
    public Image<Rgba32> Png { get; }
}
