using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.ViewModels
{
    public partial class ShellViewModel : ObservableObject
    {
        // will be storing a view model that will be mapped against a certain view => LoginViewModel - LoginView (this view model will be displayed with the sidebar)
        [ObservableProperty]
        private ObservableObject currentViewModel;

        private readonly HomeViewModel homeViewModel;
        private readonly DashboardViewModel dashboardViewModel;

        // will be invoked when a user clicks 'Add Book' button
        // when invoked - will show a user 'AddEdit' View
        public event Action<bool>? AddBookRequested;

        public ShellViewModel(HomeViewModel homeViewModel, DashboardViewModel dashboardViewModel)
        {
            this.homeViewModel = homeViewModel;
            this.dashboardViewModel = dashboardViewModel;

            // set a default view
            CurrentViewModel = this.homeViewModel;
        }

        [RelayCommand]
        private void NavigateToMyBooks()
        {
            CurrentViewModel = homeViewModel;
            homeViewModel.LoadBooks(); 
        }

        [RelayCommand]
        private void NavigateToDashboard()
        {
            CurrentViewModel = dashboardViewModel;
            // call a method to make calculations for showing the total books, favorite genre, etc.
        }

        [RelayCommand]
        private void NavigateToAddBook()
        {
            AddBookRequested?.Invoke(false); 
        }

        // will be called every time we want to see a view with a sidebar
        public void Show()
        {
            NavigateToMyBooks(); 
        }
    }
}
