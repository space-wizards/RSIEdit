using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Editor.Models;
using ReactiveUI;

namespace Editor.ViewModels;

public class RootFolderViewModel : ViewModelBase
{
    private RsiFolder? _selected;
    private IReadOnlyList<RootSearchResult> _results = Array.Empty<RootSearchResult>();
    private string? _search;
    private string? _status = "Looking for RSIs...";
    private int _scans;

    public RootFolderViewModel(string path)
    {
        Root = new RsiFolder(path, false);
    }

    public string Path => Root.Path;

    public string Name
    {
        get
        {
            var repository = System.IO.Path.GetFullPath(System.IO.Path.Combine(Path, "..", ".."));
            return System.IO.Path.GetFullPath(Path) == RsiFolder.FindTextures(repository) ? System.IO.Path.GetFileName(repository) : Root.Name;
        }
    }

    public RsiFolder Root { get; }

    public IReadOnlyList<RsiFolder> Folders => Root.Children;

    public RsiFolder? Selected
    {
        get => _selected;
        set => this.RaiseAndSetIfChanged(ref _selected, value);
    }

    public string? Search
    {
        get => _search;
        set
        {
            this.RaiseAndSetIfChanged(ref _search, value);
            this.RaisePropertyChanged(nameof(IsSearching));
            UpdateResults();
        }
    }

    public string SearchWatermark => Root.RsiCount == 0 ? "Search RSIs" : $"Search {Root.RsiCount:N0} RSIs";

    public bool IsSearching => !string.IsNullOrWhiteSpace(Search);

    public IReadOnlyList<RootSearchResult> Results
    {
        get => _results;
        private set => this.RaiseAndSetIfChanged(ref _results, value);
    }

    public string? Status
    {
        get => _status;
        private set => this.RaiseAndSetIfChanged(ref _status, value);
    }

    public string DialogFolder
    {
        get
        {
            var folder = Selected is { IsRsi: true } ? System.IO.Path.GetDirectoryName(Selected.Path) : Selected?.Path;

            return Directory.Exists(folder) ? folder : Path;
        }
    }

    public async Task Refresh()
    {
        var scan = ++_scans;
        var path = Path;

        try
        {
            var root = await Task.Run(() => RsiFolder.Scan(path));

            // A newer scan has started
            if (scan != _scans)
                return;

            Root.Update(root);
            this.RaisePropertyChanged(nameof(SearchWatermark));
            Status = root.Children.Count == 0 ? "There are no RSIs in this folder" : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Root.Update(new RsiFolder(path, false));
            this.RaisePropertyChanged(nameof(SearchWatermark));
            Status = e.Message;
        }

        UpdateResults();
    }

    private void UpdateResults()
    {
        if (!IsSearching)
        {
            Results = Array.Empty<RootSearchResult>();
            return;
        }

        var words = Search!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var results = Root.GetRsis()
            .Select(r => new RootSearchResult(r, System.IO.Path.GetRelativePath(Path, r.Path)))
            .Where(r => words.All(w => r.RelativePath.Contains(w, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        // Replacing the list would clear its selection
        if (!results.SequenceEqual(Results))
            Results = results;
    }
}

public sealed record RootSearchResult(RsiFolder Rsi, string RelativePath)
{
    public string Name => Rsi.Name;

    public string Folder => Path.GetDirectoryName(RelativePath) ?? string.Empty;
}
