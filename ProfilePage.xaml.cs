using System.Globalization;
using BudgetBuddy.Models;
using BudgetBuddy.Services;

namespace BudgetBuddy.Views;

/// <summary>
/// Profile and settings. Text, date, checkbox and photo file name are saved in the
/// UserProfile table of the SQLite database; the chosen photo itself is copied into the app data folder.
/// </summary>
public partial class ProfilePage : ContentPage
{
    private UserProfile _profile = new();

    public ProfilePage()
    {
        InitializeComponent();
        NavigationHelper.AddHomeButton(this);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _profile = await DatabaseService.GetProfileAsync();

        NameEntry.Text = _profile.DisplayName;
        BudgetEntry.Text = _profile.MonthlyBudget.ToString(CultureInfo.CurrentCulture);
        BioEditor.Text = _profile.Bio;
        StartDatePicker.Date = _profile.TrackingStartDate;
        ReminderCheckBox.IsChecked = _profile.WeeklyReminder;
        ShowSavedPhoto();
    }

    private void ShowSavedPhoto()
    {
        if (string.IsNullOrEmpty(_profile.PhotoFileName))
        {
            return;
        }

        string path = Path.Combine(DatabaseService.DataFolder, _profile.PhotoFileName);
        if (File.Exists(path))
        {
            ProfileImage.Source = ImageSource.FromFile(path);
        }
    }

    private async void OnChoosePhotoClicked(object? sender, EventArgs e)
    {
        try
        {
            FileResult? picked = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Choose a profile photo",
                FileTypes = FilePickerFileType.Images
            });

            if (picked is null)
            {
                return; // The user cancelled the picker.
            }

            // Copy the photo into the app's own folder so it is still there next time.
            string extension = Path.GetExtension(picked.FileName);
            string newFileName = $"profile_photo_{DateTime.Now.Ticks}{extension}";
            string newPath = Path.Combine(DatabaseService.DataFolder, newFileName);

            await using (Stream source = await picked.OpenReadAsync())
            await using (FileStream target = File.Create(newPath))
            {
                await source.CopyToAsync(target);
            }

            // Remove the previous photo, then remember the new one.
            if (!string.IsNullOrEmpty(_profile.PhotoFileName))
            {
                string oldPath = Path.Combine(DatabaseService.DataFolder, _profile.PhotoFileName);
                if (File.Exists(oldPath))
                {
                    File.Delete(oldPath);
                }
            }

            _profile.PhotoFileName = newFileName;
            ShowSavedPhoto();
            await DatabaseService.SaveProfileAsync(_profile);
            StatusMessage.Show(StatusLabel, "Photo saved.", isError: false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or PermissionException)
        {
            StatusMessage.Show(StatusLabel, "Could not use that photo. Please try another one.", isError: true);
        }
    }

    private async void OnSaveProfileClicked(object? sender, EventArgs e)
    {
        if (!decimal.TryParse(BudgetEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal budget)
            || budget <= 0)
        {
            StatusMessage.Show(StatusLabel, "Please enter a monthly budget greater than zero.", isError: true);
            return;
        }

        _profile.DisplayName = NameEntry.Text?.Trim() ?? string.Empty;
        _profile.MonthlyBudget = budget;
        _profile.Bio = BioEditor.Text?.Trim() ?? string.Empty;
        _profile.TrackingStartDate = StartDatePicker.Date is DateTime pickedDate ? pickedDate : DateTime.Today;
        _profile.WeeklyReminder = ReminderCheckBox.IsChecked;

        if (await DatabaseService.SaveProfileAsync(_profile))
        {
            StatusMessage.Show(StatusLabel, "Profile saved.", isError: false);
        }
        else
        {
            StatusMessage.Show(StatusLabel, "Could not save the profile. Please try again.", isError: true);
        }
    }
}
