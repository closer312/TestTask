using Newtonsoft.Json;
using System.IO;

namespace TestTask.Services;

public class LocalStorageService {
    private static LocalStorageService? _instance;
    public static LocalStorageService Instance => _instance ??= new LocalStorageService();

    private readonly string _settingsPath;

    private LocalStorageService() {
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appFolder = Path.Combine(folder, "CurrencyApp");
        Directory.CreateDirectory(appFolder);
        _settingsPath = Path.Combine(appFolder, "settings.json");
    }

    private Dictionary<string, string> Read() {
        if (!File.Exists(_settingsPath)) return new();
        try {
            var json = File.ReadAllText(_settingsPath);
            return JsonConvert.DeserializeObject<Dictionary<string, string>>(json) ?? new();
        }
        catch { return new(); }
    }

    private void Write(Dictionary<string, string> dict) {
        try { File.WriteAllText(_settingsPath, JsonConvert.SerializeObject(dict, Formatting.Indented)); }
        catch { }
    }

    public string? GetLastSessionDate() {
        return Read().GetValueOrDefault("LastSessionDate");
    }

    public void SaveLastSessionDate(string date) {
        var dict = Read();
        dict["LastSessionDate"] = date;
        Write(dict);
    }

    public StorageType GetStorageType() {
        var val = Read().GetValueOrDefault("StorageType", "SQLite");
        return val == "JSON" ? StorageType.Json : StorageType.Sqlite;
    }

    public void SaveStorageType(StorageType type) {
        var dict = Read();
        dict["StorageType"] = type == StorageType.Json ? "JSON" : "SQLite";
        Write(dict);
    }
}
