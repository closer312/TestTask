using System.Windows.Controls;
using TestTask.ViewModels;

namespace TestTask.Views;

public partial class CurrencyListPage : Page
{
    public CurrencyListPage()
    {
        InitializeComponent();
        DataContext = new CurrencyListViewModel();
    }
}
