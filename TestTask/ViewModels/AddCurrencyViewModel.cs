using System.Windows.Input;
using TestTask.Models;
using TestTask.Services;
using TestTask.ViewModels.Base;

namespace TestTask.ViewModels;

public class AddCurrencyViewModel : ViewModelBase {
    private readonly StorageManager _storage = StorageManager.Instance;


    private string _charCode = string.Empty;
    public string CharCode {
        get => _charCode;
        set => SetProperty(ref _charCode, value.ToUpper());
    }

    private string _name = string.Empty;
    public string Name {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    private string _numCode = string.Empty;
    public string NumCode {
        get => _numCode;
        set => SetProperty(ref _numCode, value);
    }

    private string _nominalText = "1";
    public string NominalText {
        get => _nominalText;
        set => SetProperty(ref _nominalText, value);
    }

    private string _valueText = string.Empty;
    public string ValueText {
        get => _valueText;
        set => SetProperty(ref _valueText, value);
    }

    private string _previousText = "0";
    public string PreviousText {
        get => _previousText;
        set => SetProperty(ref _previousText, value);
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }


    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action? SavedSuccessfully;
    public event Action? Cancelled;

    public AddCurrencyViewModel() {
        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(() => Cancelled?.Invoke());
    }

    private void Save() {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(CharCode)) {
            ErrorMessage = "Введите буквенный код валюты (например, XYZ).";
            return;
        }
        if (CharCode.Length > 10) {
            ErrorMessage = "Код не должен превышать 10 символов.";
            return;
        }
        if (string.IsNullOrWhiteSpace(Name)) {
            ErrorMessage = "Введите название валюты.";
            return;
        }
        if (!decimal.TryParse(ValueText.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var value) || value < 0) {
            ErrorMessage = "Введите корректный курс (число ≥ 0).";
            return;
        }

        int nominal = 1;
        if (!string.IsNullOrWhiteSpace(NominalText) &&
            (!int.TryParse(NominalText, out nominal) || nominal <= 0)) {
            ErrorMessage = "Номинал должен быть целым числом > 0.";
            return;
        }

        decimal.TryParse(PreviousText.Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture,
            out var previous);

        var currency = new Currency {
            ID = $"USER_{CharCode}_{Guid.NewGuid():N}",
            CharCode = CharCode.Trim(),
            Name = Name.Trim(),
            NumCode = NumCode.Trim(),
            Nominal = nominal,
            Value = value,
            Previous = previous,
            IsUserDefined = true
        };

        try {
            _storage.InsertUserCurrency(currency);
            SavedSuccessfully?.Invoke();
        }
        catch (Exception ex) {
            ErrorMessage = $"Ошибка сохранения: {ex.Message}";
        }
    }
}
