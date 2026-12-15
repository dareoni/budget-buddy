using SQLite;

namespace BudgetBuddy.Models;

/// <summary>
/// One saved expense. Each expense is one row in the "Expense" table of the SQLite database.
/// </summary>
public class Expense
{
    /// <summary>Unique row number, created automatically by SQLite.</summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public bool IsRecurring { get; set; }
    public string Notes { get; set; } = string.Empty;

    // Display helpers used by the XAML bindings.
    // They have no setter, so they are not stored as database columns.
    public string AmountText => Amount.ToString("C");

    public string DetailsText =>
        $"{Category} | {Date:d}" + (IsRecurring ? " | Recurring" : string.Empty);

    public bool HasNotes => !string.IsNullOrWhiteSpace(Notes);
}
