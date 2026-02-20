namespace DataManagement.Desktop.Services.Implementations;

public class NavigationService : INavigationService
{
    private readonly Stack<(string ViewName, object? Parameter)> _navigationStack = new();

    public bool CanGoBack => _navigationStack.Count > 1;

    public event EventHandler<NavigationEventArgs>? Navigated;

    public void NavigateTo(string viewName, object? parameter = null)
    {
        _navigationStack.Push((viewName, parameter));
        Navigated?.Invoke(this, new NavigationEventArgs
        {
            ViewName = viewName,
            ViewSubtitle = GetViewSubtitle(viewName),
            Parameter = parameter
        });
    }

    public void GoBack()
    {
        if (_navigationStack.Count > 1)
        {
            _navigationStack.Pop(); // Remove current
            var (viewName, parameter) = _navigationStack.Peek();
            Navigated?.Invoke(this, new NavigationEventArgs
            {
                ViewName = viewName,
                ViewSubtitle = GetViewSubtitle(viewName),
                Parameter = parameter
            });
        }
    }

    private string GetViewSubtitle(string viewName)
    {
        return viewName switch
        {
            "Dashboard" => "Manage your data efficiently with modern tools",
            "Receipts" => "Manage your receipts and track expenses",
            "Stores" => "Manage store information and locations",
            "Products" => "Manage your product inventory and information",
            "Categories" => "Organize your product categories",
            "Tags" => "Create a new tag for organizing items",
            "Analytics" => "Visualize insights from your data",
            "UserProfile" => "Manage your account and preferences",
            "Settings" => "Configure application settings",
            "Login" => "Sign in to access your account",
            _ => "Navigate through your data management system"
        };
    }
}