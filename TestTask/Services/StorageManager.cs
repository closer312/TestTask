using TestTask.Models;

namespace TestTask.Services;

public enum StorageType { Sqlite, Json }

public class StorageManager
{
    private static StorageManager? _instance;
    public static StorageManager Instance => _instance ??= new StorageManager();

    private StorageType _activeType;

    private StorageManager()
    {
        _activeType = LocalStorageService.Instance.GetStorageType();
    }

    public StorageType ActiveType => _activeType;

    private ICurrencyRepository Active =>
        _activeType == StorageType.Json
            ? JsonCurrencyService.Instance
            : SqliteService.Instance;

    public void SwitchTo(StorageType type)
    {
        _activeType = type;
        LocalStorageService.Instance.SaveStorageType(type);
    }

    public List<Currency> GetAll() => Active.GetAll();

    public bool HasData() => Active.HasData();

    public void UpsertApiCurrencies(IEnumerable<Currency> currencies)
    {
        var list = currencies.ToList();
        SqliteService.Instance.UpsertApiCurrencies(list);
        JsonCurrencyService.Instance.UpsertApiCurrencies(list);
    }

    public void InsertUserCurrency(Currency currency)
    {
        SqliteService.Instance.InsertUserCurrency(currency);
        JsonCurrencyService.Instance.InsertUserCurrency(currency);
    }

    public void Delete(string id)
    {
        SqliteService.Instance.Delete(id);
        JsonCurrencyService.Instance.Delete(id);
    }
}
