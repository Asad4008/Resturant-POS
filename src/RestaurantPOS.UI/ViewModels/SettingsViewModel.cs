using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Application.Interfaces.Repositories;
using RestaurantPOS.Application.Interfaces.Services;
using RestaurantPOS.Domain.Entities;
using RestaurantPOS.UI.Services;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantPOS.UI.ViewModels;

/// <summary>
/// Manages application-wide settings.
/// </summary>
public partial class SettingsViewModel : BaseViewModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDialogService _dialogService;
    private readonly ThemeService _themeService;

    [ObservableProperty] private AppSettings _settings = new();

    // Bound properties for editing
    [ObservableProperty] private string _restaurantName = string.Empty;
    [ObservableProperty] private string _address = string.Empty;
    [ObservableProperty] private string _phone = string.Empty;
    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _website = string.Empty;
    [ObservableProperty] private string _gstNumber = string.Empty;
    [ObservableProperty] private decimal _defaultGstPercent;
    [ObservableProperty] private decimal _defaultServiceChargePercent;
    [ObservableProperty] private bool _isTaxInclusive;
    [ObservableProperty] private string _themeMode = "Dark";

    public SettingsViewModel(
        IUnitOfWork unitOfWork,
        IDialogService dialogService,
        ThemeService themeService)
    {
        _unitOfWork = unitOfWork;
        _dialogService = dialogService;
        _themeService = themeService;
        PageTitle = "Application Settings";
    }

    public override async Task LoadAsync()
    {
        await ExecuteAsync(async () =>
        {
            var dbSettingsList = await _unitOfWork.Settings.GetAllAsync();
            var dbSettings = dbSettingsList.FirstOrDefault();

            if (dbSettings != null)
            {
                Settings = dbSettings;
                RestaurantName = Settings.RestaurantName;
                Address = Settings.Address ?? string.Empty;
                Phone = Settings.Phone ?? string.Empty;
                Email = Settings.Email ?? string.Empty;
                Website = Settings.Website ?? string.Empty;
                GstNumber = Settings.GstNumber ?? string.Empty;
                DefaultGstPercent = Settings.DefaultGstPercent;
                DefaultServiceChargePercent = Settings.DefaultServiceChargePercent;
                IsTaxInclusive = Settings.IsTaxInclusive;
                ThemeMode = Settings.ThemeMode;
            }
        }, "Failed to load settings");
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        if (string.IsNullOrWhiteSpace(RestaurantName))
        {
            _dialogService.ShowError("Validation Error", "Restaurant Name is required.");
            return;
        }

        await ExecuteAsync(async () =>
        {
            Settings.RestaurantName = RestaurantName;
            Settings.Address = Address;
            Settings.Phone = Phone;
            Settings.Email = Email;
            Settings.Website = Website;
            Settings.GstNumber = GstNumber;
            Settings.DefaultGstPercent = DefaultGstPercent;
            Settings.DefaultServiceChargePercent = DefaultServiceChargePercent;
            Settings.IsTaxInclusive = IsTaxInclusive;

            bool themeChanged = Settings.ThemeMode != ThemeMode;
            Settings.ThemeMode = ThemeMode;
            Settings.UpdatedAt = System.DateTime.UtcNow;

            _unitOfWork.Settings.Update(Settings);
            await _unitOfWork.SaveChangesAsync();

            _dialogService.ShowSnackbar("Settings saved successfully.");

            // Update Theme dynamically
            if (themeChanged)
            {
                _themeService.ApplyFromString(ThemeMode);
            }
        }, "Failed to save settings");
    }
}
