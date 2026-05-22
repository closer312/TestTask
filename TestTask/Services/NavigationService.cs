using System.Windows.Controls;

namespace TestTask.Services;

public class NavigationService {
    private static NavigationService? _instance;
    public static NavigationService Instance => _instance ??= new NavigationService();

    private Frame? _frame;

    private NavigationService() { }

    public void Initialize(Frame frame) {
        _frame = frame;
    }

    public void Navigate(Page page) {
        _frame?.Navigate(page);
    }

    public void GoBack() {
        if (_frame?.CanGoBack == true)
            _frame.GoBack();
    }

    public bool CanGoBack => _frame?.CanGoBack ?? false;
}
