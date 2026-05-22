using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using TestTask.Models;
using TestTask.Services;
using TestTask.ViewModels.Base;

namespace TestTask.ViewModels;

public class CurrencyListViewModel : ViewModelBase
{
    private readonly StorageManager _storage = StorageManager.Instance;
    private readonly CurrencyApiService _api = CurrencyApiService.Instance;

    public ObservableCollection<Currency> Currencies { get; } = new();

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    private string _statusMessage = string.Empty;
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    private bool _hasError;
    public bool HasError
    {
        get => _hasError;
        set => SetProperty(ref _hasError, value);
    }

    public ICommand RefreshCommand { get; }
    public ICommand DeleteCommand { get; }

    public CurrencyListViewModel()
    {
        RefreshCommand = new RelayCommand(async () => await RefreshAsync(), () => !IsLoading);
        DeleteCommand  = new RelayCommand<Currency>(DeleteCurrency);
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        IsLoading = true;
        HasError = false;

        if (_storage.HasData())
        {
            LoadFromStorage();
            StatusMessage = $"Загружено из кэша · {DateTime.Now:HH:mm}";
        }
        else
        {
            await RefreshAsync();
        }

        IsLoading = false;
    }

    private async Task RefreshAsync()
    {
        IsLoading = true;
        HasError = false;
        StatusMessage = "Обновление...";

        var apiData = await _api.FetchCurrenciesAsync();

        if (apiData is not null)
        {
            _storage.UpsertApiCurrencies(apiData);
            LoadFromStorage();
            StatusMessage = $"Обновлено с сервера · {DateTime.Now:HH:mm}";
        }
        else
        {
            LoadFromStorage();
            HasError = true;
            StatusMessage = "Нет подключения. Показаны локальные данные.";
        }

        IsLoading = false;
    }

    private void LoadFromStorage()
    {
        var items = _storage.GetAll();
        Application.Current.Dispatcher.Invoke(() =>
        {
            Currencies.Clear();
            foreach (var c in items)
                Currencies.Add(c);
        });
    }

    private void DeleteCurrency(Currency? currency)
    {
        if (currency is null) return;

        var result = MessageBox.Show(
            $"Удалить валюту «{currency.Name}» ({currency.CharCode})?",
            "Подтверждение",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        _storage.Delete(currency.ID);
        Currencies.Remove(currency);
        StatusMessage = $"Валюта «{currency.CharCode}» удалена.";
    }
}
