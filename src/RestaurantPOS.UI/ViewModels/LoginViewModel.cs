using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Application.Interfaces.Repositories;
using RestaurantPOS.Application.Interfaces.Services;
using RestaurantPOS.Shared.Constants;
using RestaurantPOS.Shared.Helpers;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantPOS.UI.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDialogService _dialogService;
    private readonly ShellViewModel _shellViewModel;

    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _pin = string.Empty;

    partial void OnPinChanged(string value)
    {
        OnPropertyChanged(nameof(MaskedPin));
    }

    public string MaskedPin => string.Join("  ", _pin.Select(_ => "●").Concat(Enumerable.Range(0, 4 - _pin.Length).Select(_ => "○")));
    [ObservableProperty] private bool _isPinMode = true;

    public LoginViewModel(
        INavigationService navigation,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IDialogService dialogService,
        ShellViewModel shellViewModel)
    {
        _navigation = navigation;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _dialogService = dialogService;
        _shellViewModel = shellViewModel;
        PageTitle = "Login";
    }

    [RelayCommand]
    private void ToggleMode()
    {
        IsPinMode = !IsPinMode;
        Pin = string.Empty;
        Username = string.Empty;
        Password = string.Empty;
        ClearError();
    }

    [RelayCommand]
    private async Task PinDigit(string digit)
    {
        if (Pin.Length >= 4) return;
        
        Pin += digit;
        ClearError();

        // Auto-login when 4-digit PIN is entered
        if (Pin.Length == 4)
        {
            await LoginAsync();
        }
    }

    [RelayCommand]
    private void PinBackspace()
    {
        if (Pin.Length > 0)
        {
            Pin = Pin[..^1];
        }
    }

    [RelayCommand]
    private void PinClear()
    {
        Pin = string.Empty;
        ClearError();
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        await ExecuteAsync(async () =>
        {
            if (IsPinMode)
            {
                if (string.IsNullOrEmpty(Pin) || Pin.Length < 4)
                {
                    SetError("Please enter a valid 4-digit PIN.");
                    return;
                }

                // Verify PIN
                var user = (await _unitOfWork.Users.FindAsync(u => u.Pin == Pin && u.IsActive))
                    .FirstOrDefault();

                if (user == null)
                {
                    SetError("Invalid PIN.");
                    Pin = string.Empty;
                    return;
                }

                PerformSessionLogin(user);
            }
            else
            {
                if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                {
                    SetError("Please enter username and password.");
                    return;
                }

                // Verify username and password hash
                var user = (await _unitOfWork.Users.FindAsync(u => u.Username == Username && u.IsActive))
                    .FirstOrDefault();

                if (user == null || !PasswordHasher.VerifyPassword(Password, user.PasswordHash))
                {
                    SetError("Invalid username or password.");
                    return;
                }

                PerformSessionLogin(user);
            }
        }, "Login Failed");
    }

    private void PerformSessionLogin(RestaurantPOS.Domain.Entities.User user)
    {
        if (_currentUserService is Services.CurrentUserService service)
        {
            service.SetUser(user.Id, user.Username, user.FullName, user.Role.ToString());
            _shellViewModel.UpdateUserStatus();
            _dialogService.ShowSnackbar($"Welcome back, {user.FullName}!", isSuccess: true);
            _navigation.NavigateTo(AppConstants.Routes.Dashboard);
        }
    }
}
