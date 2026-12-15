using SQLite;

namespace BudgetBuddy.Models;

/// <summary>
/// One savings goal. Each goal is one row in the "Goal" table of the SQLite database.
/// </summary>
public class Goal
{
    /// <summary>Unique row number, created automatically by SQLite.</summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public DateTime TargetDate { get; set; } = DateTime.Today;
    public string Motivation { get; set; } = string.Empty;
    public bool Achieved { get; set; }

    // Display helpers (no setter, so they are not stored as database columns).
    public string TargetText => $"{TargetAmount:C} by {TargetDate:d}";

    public bool HasMotivation => !string.IsNullOrWhiteSpace(Motivation);
}
