using System.Globalization;
using BudgetBuddy.Models;
using BudgetBuddy.Services;

namespace BudgetBuddy.Views;

/// <summary>
/// Form that validates an expense and saves it as a new row in the SQLite database.
/// </summary>
public partial class AddExpensePage : ContentPage
{
    public AddExpensePage()
    {
        InitializeComponent();
        NavigationHelper.AddHomeButton(this);
        ExpenseDatePicker.Date = DateTime.Today;
    }

    private async void OnSaveExpenseClicked(object? sender, EventArgs e)
    {
        string description = DescriptionEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(description))
        {
            StatusMessage.Show(StatusLabel, "Please enter a description.", isError: true);
            return;
        }

        if (!decimal.TryParse(AmountEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount)
            || amount <= 0)
        {
            StatusMessage.Show(StatusLabel, "Please enter an amount greater than zero.", isError: true);
            return;
        }

        if (CategoryPicker.SelectedItem is not string category)
        {
            StatusMessage.Show(StatusLabel, "Please choose a category.", isError: true);
            return;
        }

        var expense = new Expense
        {
            Description = description,
            Amount = amount,
            Category = category,
            Date = ExpenseDatePicker.Date is DateTime pickedDate ? pickedDate : DateTime.Today,
            IsRecurring = RecurringCheckBox.IsChecked,
            Notes = NotesEditor.Text?.Trim() ?? string.Empty
        };

        // Insert a new row into the Expense table of the database.
        if (!await DatabaseService.AddExpenseAsync(expense))
        {
            StatusMessage.Show(StatusLabel, "Could not save the expense. Please try again.", isError: true);
            return;
        }

        StatusMessage.Show(StatusLabel, $"Saved: {description} ({amount:C}).", isError: false);

        DescriptionEntry.Text = string.Empty;
        AmountEntry.Text = string.Empty;
        CategoryPicker.SelectedIndex = -1;
        ExpenseDatePicker.Date = DateTime.Today;
        RecurringCheckBox.IsChecked = false;
        NotesEditor.Text = string.Empty;
    }

    private async void OnViewExpensesClicked(object? sender, EventArgs e) =>
        await NavigationHelper.GoToAsync(NavigationHelper.ExpenseList);
}
