using Newtonsoft.Json;
using System.IO;
using TestTask.Models;

namespace TestTask.Services;

public class JsonCurrencyService : ICurrencyRepository {
    private static JsonCurrencyService? _instance;
    public static JsonCurrencyService Instance => _instance ??= new JsonCurrencyService();

    private readonly string _filePath;

    private JsonCurrencyService() {
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appFolder = Path.Combine(folder, "CurrencyApp");
        Directory.CreateDirectory(appFolder);
        _filePath = Path.Combine(appFolder, "currencies.json");
    }

    private List<Currency> ReadFile() {
        if (!File.Exists(_filePath)) return new();
        try {
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Currency>>(json) ?? new();
        }
        catch { return new(); }
    }

    private void WriteFile(List<Currency> currencies) {
        File.WriteAllText(_filePath, JsonConvert.SerializeObject(currencies, Formatting.Indented));
    }

    public List<Currency> GetAll() {
        return ReadFile()
            .OrderBy(c => c.IsUserDefined)
            .ThenBy(c => c.CharCode)
            .ToList();
    }

    public void UpsertApiCurrencies(IEnumerable<Currency> currencies) {
        var existing = ReadFile();
        foreach (var c in currencies) {
            var idx = existing.FindIndex(x => x.ID == c.ID && !x.IsUserDefined);
            if (idx >= 0)
                existing[idx] = c;
            else if (existing.All(x => x.ID != c.ID))
                existing.Add(c);
        }
        WriteFile(existing);
    }

    public void InsertUserCurrency(Currency currency) {
        var existing = ReadFile();
        var idx = existing.FindIndex(x => x.ID == currency.ID);
        if (idx >= 0)
            existing[idx] = currency;
        else
            existing.Add(currency);
        WriteFile(existing);
    }

    public void Delete(string id) {
        var existing = ReadFile();
        existing.RemoveAll(c => c.ID == id);
        WriteFile(existing);
    }

    public bool HasData() {
        return ReadFile().Any(c => !c.IsUserDefined);
    }
}
