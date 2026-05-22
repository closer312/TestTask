using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TestTask.Services;
using TestTask.Views;
using AppNav = TestTask.Services.NavigationService;

namespace TestTask;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        AppNav.Instance.Initialize(MainFrame);
        LocalStorageService.Instance.SaveLastSessionDate(
            DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
        AppNav.Instance.Navigate(new CurrencyListPage());
        SetActive(BtnCurrencyList);
    }

    private void SetActive(Button active)
    {
        foreach (var btn in new[] { BtnCurrencyList, BtnAddCurrency, BtnSettings })
        {
            btn.Background = Brushes.Transparent;
            btn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC"));
        }
        active.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3A3F4B"));
        active.Foreground = Brushes.White;
    }

    private void BtnCurrencyList_Click(object sender, RoutedEventArgs e)
    {
        AppNav.Instance.Navigate(new CurrencyListPage());
        SetActive(BtnCurrencyList);
    }

    private void BtnAddCurrency_Click(object sender, RoutedEventArgs e)
    {
        AppNav.Instance.Navigate(new AddCurrencyPage());
        SetActive(BtnAddCurrency);
    }

    private void BtnSettings_Click(object sender, RoutedEventArgs e)
    {
        AppNav.Instance.Navigate(new SettingsPage());
        SetActive(BtnSettings);
    }
}
