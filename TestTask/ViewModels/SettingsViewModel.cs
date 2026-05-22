using TestTask.Services;
using TestTask.ViewModels.Base;

namespace TestTask.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private readonly StorageManager _storage = StorageManager.Instance;

    private string _lastSessionDate = string.Empty;
    public string LastSessionDate
    {
        get => _lastSessionDate;
        set => SetProperty(ref _lastSessionDate, value);
    }

    private bool _isSqlite;
    public bool IsSqlite
    {
        get => _isSqlite;
        set
        {
            if (SetProperty(ref _isSqlite, value) && value)
                SwitchStorage(StorageType.Sqlite);
        }
    }

    private bool _isJson;
    public bool IsJson
    {
        get => _isJson;
        set
        {
            if (SetProperty(ref _isJson, value) && value)
                SwitchStorage(StorageType.Json);
        }
    }

    private string _storageStatus = string.Empty;
    public string StorageStatus
    {
        get => _storageStatus;
        set => SetProperty(ref _storageStatus, value);
    }

    public SettingsViewModel()
    {
        var saved = LocalStorageService.Instance.GetLastSessionDate();
        LastSessionDate = string.IsNullOrEmpty(saved) ? "Первый запуск" : saved;

        var current = _storage.ActiveType;
        _isSqlite = current == StorageType.Sqlite;
        _isJson   = current == StorageType.Json;
        StorageStatus = $"Активное хранилище: {(current == StorageType.Json ? "JSON" : "SQLite")}";
    }

    private void SwitchStorage(StorageType type)
    {
        _storage.SwitchTo(type);
        StorageStatus = $"Активное хранилище: {(type == StorageType.Json ? "JSON" : "SQLite")}";
    }
}
