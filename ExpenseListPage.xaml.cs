using BudgetBuddy.Models;
using BudgetBuddy.Services;

namespace BudgetBuddy.Views;

/// <summary>
/// Shows every expense stored in the SQLite database and lets the user delete rows.
/// </summary>
public partial class ExpenseListPage : ContentPage
{
    private List<Expense> _expenses = new();

    public ExpenseListPage()
    {
        InitializeComponent();
        NavigationHelper.AddHomeButton(this);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadExpensesAsync();
    }

    /// <summary>Reads the Expense table and shows the rows on the page.</summary>
    private async Task LoadExpensesAsync()
    {
        _expenses = await DatabaseService.GetExpensesAsync();
        BindableLayout.SetItemsSource(ExpensesLayout, _expenses);

        EmptyLabel.IsVisible = _expenses.Count == 0;
        TotalLabel.Text = $"{_expenses.Count} expense(s), total {_expenses.Sum(e => e.Amount):C}";
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: Expense expense })
        {
            return;
        }

        bool confirmed = await DisplayAlert(
            "Delete expense", $"Delete \"{expense.Description}\"?", "Delete", "Cancel");
        if (!confirmed)
        {
            return;
        }

        if (!await DatabaseService.DeleteExpenseAsync(expense))
        {
            await DisplayAlert("Error", "The expense could not be deleted.", "OK");
            return;
        }

        await LoadExpensesAsync();
    }

    private async void OnAddExpenseClicked(object? sender, EventArgs e) =>
        await NavigationHelper.GoToAsync(NavigationHelper.AddExpense);
}
