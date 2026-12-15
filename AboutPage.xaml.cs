using BudgetBuddy.Services;

namespace BudgetBuddy.Views;

/// <summary>
/// About screen with app information and live row counts read from the SQLite database.
/// </summary>
public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
        NavigationHelper.AddHomeButton(this);
        FolderLabel.Text = $"Location: {DatabaseService.DatabasePath}";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Ask the database how many rows each table holds.
        var (expenses, goals, profiles) = await DatabaseService.GetRowCountsAsync();
        ExpenseCountLabel.Text = $"Expense table: {expenses} row(s)";
        GoalCountLabel.Text = $"Goal table: {goals} row(s)";
        ProfileCountLabel.Text = $"UserProfile table: {profiles} row(s)";
    }

    private async void OnHomeClicked(object? sender, EventArgs e) =>
        await NavigationHelper.GoToAsync(NavigationHelper.Home);
}
