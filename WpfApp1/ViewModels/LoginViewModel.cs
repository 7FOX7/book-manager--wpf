using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IAuthService authService;

        // will be invoked when a user clicks 'Register' button
        public event Action? RegisterRequested;

        // will be invoked when login is successful
        public event Action? LoginSuccess;

        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        // pass an interface instead of a class for better abstraction
        public LoginViewModel(IAuthService authService)
        {
            this.authService = authService;
        }

        private void Reset()
        {
            Username = string.Empty;
            Password = string.Empty;
            ErrorMessage = string.Empty;
        }

        [RelayCommand]
        private void Login()
        {
            try
            {
                ErrorMessage = string.Empty;

                // if either field is empty
                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Failure. Make sure there are no empty fields.";

                    return;
                }

                User? user = authService.Login(Username, Password);

                if (user == null)
                {
                    ErrorMessage = "Failure. No user with the given credentials was found.";
                    
                    return;
                }

                // trigger an event
                LoginSuccess?.Invoke();
            }
            catch (Exception)
            {
                ErrorMessage = "An unexpected error occurred. Please try again.";
            }
        }

        [RelayCommand]
        private void GoToRegister()
        {
            // make sure to empty fields before changing the view
            Reset();
            RegisterRequested?.Invoke();
        }
    }
}
