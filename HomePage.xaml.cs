using BudgetBuddy.Services;

namespace BudgetBuddy.Views;

/// <summary>
/// Home page: summary of the data stored in the SQLite database plus buttons that open the other pages.
/// </summary>
public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    // Query the database every time the page is shown so it is always up to date.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var profile = await DatabaseService.GetProfileAsync();
        var expenses = await DatabaseService.GetExpensesAsync();
        var goals = await DatabaseService.GetGoalsAsync();

        GreetingLabel.Text = string.IsNullOrWhiteSpace(profile.DisplayName)
            ? "Welcome to BudgetBuddy"
            : $"Hello, {profile.DisplayName}";

        // Only expenses dated in the current month count toward the budget.
        DateTime today = DateTime.Today;
        decimal spent = expenses
            .Where(e => e.Date.Year == today.Year && e.Date.Month == today.Month)
            .Sum(e => e.Amount);
        decimal left = profile.MonthlyBudget - spent;

        SpentLabel.Text = spent.ToString("C");
        LeftLabel.Text = left.ToString("C");
        BudgetLabel.Text = $"Monthly budget: {profile.MonthlyBudget:C0}";

        double fraction = profile.MonthlyBudget > 0
            ? (double)(spent / profile.MonthlyBudget)
            : 0;
        BudgetProgress.Progress = Math.Clamp(fraction, 0, 1);
        BudgetPercentLabel.Text = $"{fraction:P0} of your budget used";

        var recent = expenses.OrderByDescending(e => e.Date).Take(3).ToList();
        BindableLayout.SetItemsSource(RecentLayout, recent);
        NoExpensesLabel.IsVisible = recent.Count == 0;

        int achieved = goals.Count(g => g.Achieved);
        GoalsSummaryLabel.Text = goals.Count == 0
            ? "No goals yet. Set one on the Savings Goals page."
            : $"{goals.Count} goal(s), {achieved} achieved.";
    }

    private async void OnAddExpenseClicked(object? sender, EventArgs e) =>
        await NavigationHelper.GoToAsync(NavigationHelper.AddExpense);

    private async void OnAllExpensesClicked(object? sender, EventArgs e) =>
        await NavigationHelper.GoToAsync(NavigationHelper.ExpenseList);

    private async void OnGoalsClicked(object? sender, EventArgs e) =>
        await NavigationHelper.GoToAsync(NavigationHelper.Goals);

    private async void OnProfileClicked(object? sender, EventArgs e) =>
        await NavigationHelper.GoToAsync(NavigationHelper.Profile);

    private async void OnAboutClicked(object? sender, EventArgs e) =>
        await NavigationHelper.GoToAsync(NavigationHelper.About);
}
