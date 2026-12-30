using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace Editor.Views.Events;

public class OpenFileDialogEvent : RoutedEventArgs
{
    public OpenFileDialogEvent(FilePickerOpenOptions options, TaskCompletionSource tcs)
    {
        DialogOptions = options;
        Tcs = tcs;
    }


    public TaskCompletionSource Tcs { get; }
    public FilePickerOpenOptions DialogOptions { get; }

    public string[] Files { get; set; } = new string[0];
}