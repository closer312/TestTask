using System.Windows.Controls;
using TestTask.ViewModels;
using AppNav = TestTask.Services.NavigationService;

namespace TestTask.Views;

public partial class AddCurrencyPage : Page
{
    public AddCurrencyPage()
    {
        InitializeComponent();

        var vm = new AddCurrencyViewModel();

        vm.SavedSuccessfully += () => AppNav.Instance.Navigate(new CurrencyListPage());
        vm.Cancelled         += () => AppNav.Instance.Navigate(new CurrencyListPage());

        DataContext = vm;
    }
}
