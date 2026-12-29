using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using ReactiveUI;

namespace Editor.Models;

/// <summary>
///     An RSI, or a folder that contains RSIs at any depth.
/// </summary>
public sealed class RsiFolder : ReactiveObject
{
    private int _rsiCount;

    public RsiFolder(string path, bool isRsi)
    {
        Path = path;
        IsRsi = isRsi;
        _rsiCount = isRsi ? 1 : 0;
        Name = System.IO.Path.GetFileName(System.IO.Path.TrimEndingDirectorySeparator(path));
    }

    public string Path { get; }

    public string Name { get; }

    public bool IsRsi { get; }

    public bool IsFolder => !IsRsi;

    public ObservableCollection<RsiFolder> Children { get; } = new();

    public int RsiCount
    {
        get => _rsiCount;
        private set => this.RaiseAndSetIfChanged(ref _rsiCount, value);
    }

    public static RsiFolder Scan(string path)
    {
        var folder = new RsiFolder(path, false);
        foreach (var child in GetFolders(path))
        {
            if (child.EndsWith(".rsi", StringComparison.OrdinalIgnoreCase))
            {
                folder.Children.Add(new RsiFolder(child, true));
                continue;
            }

            var scanned = Scan(child);
            if (scanned.Children.Count > 0)
                folder.Children.Add(scanned);
        }

        folder.RsiCount = folder.Children.Sum(c => c.RsiCount);
        return folder;
    }

    /// <summary>
    ///     Updates the children to match a newer scan. Children in both keep their object, so the tree keeps them
    ///     expanded and selected.
    /// </summary>
    public void Update(RsiFolder scanned)
    {
        for (var i = 0; i < scanned.Children.Count; i++)
        {
            var child = scanned.Children[i];
            var old = i;
            while (old < Children.Count && (Children[old].Path != child.Path || Children[old].IsRsi != child.IsRsi))
            {
                old++;
            }

            if (old == Children.Count)
            {
                Children.Insert(i, child);
                continue;
            }

            // Both lists have the same order, so the children before this one were deleted
            for (; old > i; old--)
            {
                Children.RemoveAt(i);
            }

            Children[i].Update(child);
        }

        while (Children.Count > scanned.Children.Count)
        {
            Children.RemoveAt(Children.Count - 1);
        }

        RsiCount = scanned.RsiCount;
    }

    /// <summary>
    ///     Returns the textures folder of an SS14 repository, or the given folder if it is not one.
    ///     Scanning a whole repository is slow and may find copies of the textures in its build output.
    /// </summary>
    public static string FindTextures(string path)
    {
        var textures = System.IO.Path.Combine(path, "Resources", "Textures");
        return Directory.Exists(textures) ? textures : path;
    }

    public IEnumerable<RsiFolder> GetRsis()
    {
        return IsRsi ? new[] { this } : Children.SelectMany(c => c.GetRsis());
    }

    private static IEnumerable<string> GetFolders(string path)
    {
        // Skips hidden folders, and links because they may loop
        var options = new EnumerationOptions
        {
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint
        };

        return Directory.EnumerateDirectories(path, "*", options)
            .Where(f => !System.IO.Path.GetFileName(f).StartsWith('.'))
            .OrderBy(f => f.EndsWith(".rsi", StringComparison.OrdinalIgnoreCase))
            .ThenBy(f => f, StringComparer.OrdinalIgnoreCase);
    }
}
