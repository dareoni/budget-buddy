using SQLite;

namespace BudgetBuddy.Models;

/// <summary>
/// The user's profile and settings. The "UserProfile" table only ever holds one row (Id = 1).
/// </summary>
public class UserProfile
{
    /// <summary>Primary key. It is always 1 because the app has a single profile.</summary>
    [PrimaryKey]
    public int Id { get; set; } = 1;

    public string DisplayName { get; set; } = string.Empty;
    public decimal MonthlyBudget { get; set; } = 1000m;
    public string Bio { get; set; } = string.Empty;
    public DateTime TrackingStartDate { get; set; } = DateTime.Today;
    public bool WeeklyReminder { get; set; } = true;

    /// <summary>File name (inside the app data folder) of the chosen profile photo.</summary>
    public string PhotoFileName { get; set; } = string.Empty;
}
