using System.Text.Json;

namespace MusaReport.Infrastructure.Storage;

public sealed class JsonFileStore
{
    private readonly string _basePath;

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public JsonFileStore(string basePath)
    {
        _basePath = basePath;
        Directory.CreateDirectory(_basePath);
    }

    private string FilePath(string fileName) => Path.Combine(_basePath, fileName);

    public async Task<List<T>> ReadListAsync<T>(string fileName, CancellationToken ct = default)
    {
        var path = FilePath(fileName);
        if (!File.Exists(path)) return new List<T>();

        await using var stream = File.OpenRead(path);
        return (await JsonSerializer.DeserializeAsync<List<T>>(stream, Options, ct)) ?? new List<T>();
    }

    public async Task WriteListAsync<T>(string fileName, List<T> items, CancellationToken ct = default)
    {
        var path = FilePath(fileName);
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, items, Options, ct);
    }
}