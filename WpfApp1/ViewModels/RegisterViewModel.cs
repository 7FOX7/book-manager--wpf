using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly IAuthService authService;

        // will be invoked when a user clicks 'Login' button
        public event Action? LoginRequested;

        // will be invoked when register is successful
        public event Action? RegisterSuccess;

        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string confirmPassword = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        // pass an interface instead of a class for better abstraction
        public RegisterViewModel(IAuthService authService)
        {
            this.authService = authService;
        }

        private void Reset()
        {
            Username = string.Empty;
            Password = string.Empty;
            ConfirmPassword = string.Empty;
            ErrorMessage = string.Empty;
        }

        [RelayCommand]
        private void Register()
        {
            try
            {
                ErrorMessage = string.Empty;

                // if either field is empty
                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    ErrorMessage = "Failure. Make sure there are no empty fields.";
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    ErrorMessage = "Failure. Passwords don't match.";
                    return;
                }

                bool isNewUser = authService.Register(Username, Password);

                if (!isNewUser)
                {
                    ErrorMessage = "Failure. User already exists.";
                    return;
                }

                // trigger an event
                RegisterSuccess?.Invoke();
            }
            catch (Exception)
            {
                ErrorMessage = "An unexpected error occurred. Please try again.";
            }
        }

        [RelayCommand]
        private void GoToLogin()
        {
            // make sure to empty fields before changing the view
            Reset();
            LoginRequested?.Invoke();
        }
    }
}
