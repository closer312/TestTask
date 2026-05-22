using System.Windows.Controls;
using TestTask.ViewModels;

namespace TestTask.Views;

public partial class SettingsPage : Page
{
    public SettingsPage()
    {
        InitializeComponent();
        DataContext = new SettingsViewModel();
    }
}
