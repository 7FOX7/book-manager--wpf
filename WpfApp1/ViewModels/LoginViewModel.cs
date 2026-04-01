using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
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

        [RelayCommand]
        private void Login()
        {
            ErrorMessage = string.Empty;

            User? user = authService.Login(Username, Password);

            if (user == null)
            {
                ErrorMessage += "Invalid credentials. Login Failed.";
                return;
            }

            // trigger an event; 
            LoginSuccess?.Invoke();
        }

        [RelayCommand]
        private void GoToRegister()
        {
            RegisterRequested?.Invoke(); 
        }
    }
}
