namespace BudgetBuddy;

/// <summary>
/// Application entry point. The window hosts the AppShell (tab bar).
/// </summary>
public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
