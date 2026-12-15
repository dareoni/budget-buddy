namespace BudgetBuddy.Services;

/// <summary>
/// Navigation shortcuts shared by every page.
/// Route names match the Route values in AppShell.xaml.
/// </summary>
public static class NavigationHelper
{
    public const string Home = "HomePage";
    public const string AddExpense = "AddExpensePage";
    public const string ExpenseList = "ExpenseListPage";
    public const string Goals = "GoalsPage";
    public const string Profile = "ProfilePage";
    public const string About = "AboutPage";

    /// <summary>Jumps to a page by route name (for example NavigationHelper.Goals).</summary>
    public static Task GoToAsync(string route) => Shell.Current.GoToAsync($"//{route}");

    /// <summary>
    /// Adds a "Home" button to the top bar of a page, so Home can be reached
    /// from every page (the flyout menu also lists Home).
    /// </summary>
    public static void AddHomeButton(ContentPage page)
    {
        var homeItem = new ToolbarItem { Text = "Home" };
        homeItem.Clicked += async (_, _) => await GoToAsync(Home);
        page.ToolbarItems.Add(homeItem);
    }
}
