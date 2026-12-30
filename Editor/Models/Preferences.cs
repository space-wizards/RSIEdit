using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia.Logging;

namespace Editor.Models;

public sealed class Preferences
{
    private const int CurrentVersion = 1;

    [JsonPropertyName("version")]
    public int Version { get; set; } = CurrentVersion;

    [JsonPropertyName("defaultLicense")]
    public string? DefaultLicense { get; set; }

    [JsonPropertyName("defaultCopyright")]
    public string? DefaultCopyright { get; set; }

    [JsonPropertyName("githubToken")]
    public string? GitHubToken { get; set; }

    [JsonPropertyName("minifyJson")]
    public bool MinifyJson { get; set; }

    [JsonPropertyName("easterEggs")]
    public bool EasterEggs { get; set; }

    [JsonPropertyName("indentation")]
    public int Indentation { get; set; } = 4;

    [JsonPropertyName("defaultImportRepository")]
    public string? DefaultImportRepository { get; set; }

    [JsonPropertyName("rootFolder")]
    public string? RootFolder { get; set; }

    [JsonPropertyName("rootFolderCollapsed")]
    public bool RootFolderCollapsed { get; set; }

    [JsonPropertyName("imageSize")]
    public double ImageSize { get; set; } = 96;

    public void Save()
    {
        try
        {
            File.WriteAllBytes("preferences.json", JsonSerializer.SerializeToUtf8Bytes(this, PreferencesJsonContext.Default.Preferences));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Logger.Sink?.Log(LogEventLevel.Error, "MAIN", null, e.ToString());
        }
    }
}

[JsonSourceGenerationOptions]
[JsonSerializable(typeof(Preferences))]
internal sealed partial class PreferencesJsonContext : JsonSerializerContext;
