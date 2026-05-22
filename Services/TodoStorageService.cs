using System.IO;
using System.Text.Json;
using TodoDesktop.Models;

namespace TodoDesktop.Services;

public sealed class TodoStorageService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public TodoStorageService()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TodoDesktop");

        _filePath = Path.Combine(folder, "todos.json");
    }

    public IReadOnlyList<TodoItem> Load()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<TodoItem>>(json, SerializerOptions) ?? [];
    }

    public void Save(IEnumerable<TodoItem> items)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(items, SerializerOptions);
        File.WriteAllText(_filePath, json);
    }
}
