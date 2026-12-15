namespace BudgetBuddy.Services;

/// <summary>
/// Shows a green or red status message in a Label.
/// </summary>
public static class StatusMessage
{
    private static readonly Color ErrorColor = Color.FromArgb("#DC2626");
    private static readonly Color SuccessColor = Color.FromArgb("#059669");

    public static void Show(Label label, string message, bool isError)
    {
        label.Text = message;
        label.TextColor = isError ? ErrorColor : SuccessColor;
        label.IsVisible = true;
    }
}
