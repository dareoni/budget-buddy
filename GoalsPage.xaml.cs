using System.Globalization;
using BudgetBuddy.Models;
using BudgetBuddy.Services;

namespace BudgetBuddy.Views;

/// <summary>
/// Create and track savings goals. Goals are stored in the Goal table of the SQLite database.
/// </summary>
public partial class GoalsPage : ContentPage
{
    public GoalsPage()
    {
        InitializeComponent();
        NavigationHelper.AddHomeButton(this);
        TargetDatePicker.Date = DateTime.Today.AddMonths(3);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadGoalsAsync();
    }

    /// <summary>Reads the Goal table and shows the rows on the page.</summary>
    private async Task LoadGoalsAsync()
    {
        List<Goal> goals = await DatabaseService.GetGoalsAsync();
        BindableLayout.SetItemsSource(GoalsLayout, goals);
        EmptyLabel.IsVisible = goals.Count == 0;
    }

    private async void OnSaveGoalClicked(object? sender, EventArgs e)
    {
        string name = GoalNameEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            StatusMessage.Show(StatusLabel, "Please enter a goal name.", isError: true);
            return;
        }

        if (!decimal.TryParse(TargetAmountEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal target)
            || target <= 0)
        {
            StatusMessage.Show(StatusLabel, "Please enter a target amount greater than zero.", isError: true);
            return;
        }

        var goal = new Goal
        {
            Name = name,
            TargetAmount = target,
            TargetDate = TargetDatePicker.Date is DateTime pickedDate ? pickedDate : DateTime.Today,
            Motivation = MotivationEditor.Text?.Trim() ?? string.Empty,
            Achieved = AlreadyAchievedCheckBox.IsChecked
        };

        // Insert a new row into the Goal table.
        if (!await DatabaseService.AddGoalAsync(goal))
        {
            StatusMessage.Show(StatusLabel, "Could not save the goal. Please try again.", isError: true);
            return;
        }

        StatusMessage.Show(StatusLabel, $"Goal saved: {name}.", isError: false);
        GoalNameEntry.Text = string.Empty;
        TargetAmountEntry.Text = string.Empty;
        TargetDatePicker.Date = DateTime.Today.AddMonths(3);
        MotivationEditor.Text = string.Empty;
        AlreadyAchievedCheckBox.IsChecked = false;
        await LoadGoalsAsync();
    }

    // Raised when the user ticks or unticks "Achieved" on a saved goal.
    private async void OnAchievedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is not CheckBox { BindingContext: Goal goal } || goal.Achieved == e.Value)
        {
            // The event also fires when the list is first drawn; nothing changed then.
            return;
        }

        // Update the existing row in the Goal table.
        goal.Achieved = e.Value;
        await DatabaseService.UpdateGoalAsync(goal);
    }

    private async void OnDeleteGoalClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: Goal goal })
        {
            return;
        }

        bool confirmed = await DisplayAlert("Delete goal", $"Delete \"{goal.Name}\"?", "Delete", "Cancel");
        if (!confirmed)
        {
            return;
        }

        if (!await DatabaseService.DeleteGoalAsync(goal))
        {
            await DisplayAlert("Error", "The goal could not be deleted.", "OK");
            return;
        }

        await LoadGoalsAsync();
    }
}
