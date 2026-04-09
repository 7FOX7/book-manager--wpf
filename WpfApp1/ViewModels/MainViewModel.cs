using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.ViewModels
{
    // acts as a source of truth - sets (returns) a current view model
    public partial class MainViewModel : ObservableObject
    {
        // will be storing a view model that will be mapped against a certain view => LoginViewModel - LoginView
        [ObservableProperty]
        private ObservableObject currentViewModel;

        private readonly LoginViewModel loginViewModel;
        private readonly RegisterViewModel registerViewModel; 
        private readonly HomeViewModel homeViewModel;
        private readonly AddEditBookViewModel addEditBookViewModel;
        private readonly SearchBookOnlineViewModel searchBookOnlineViewModel;
        private readonly ShellViewModel shellViewModel; 

        public MainViewModel(LoginViewModel loginViewModel, RegisterViewModel registerViewModel, HomeViewModel homeViewModel, AddEditBookViewModel addEditBookViewModel, SearchBookOnlineViewModel searchBookOnlineViewModel, ShellViewModel shellViewModel)
        {
            this.loginViewModel = loginViewModel;
            this.registerViewModel = registerViewModel;
            this.homeViewModel = homeViewModel;
            this.addEditBookViewModel = addEditBookViewModel;
            this.searchBookOnlineViewModel = searchBookOnlineViewModel;
            this.shellViewModel = shellViewModel;

            // will always be listening for the event to fire. when fires - set current page to a certain view model => change the actual view
            this.loginViewModel.RegisterRequested += () => CurrentViewModel = this.registerViewModel;
            this.loginViewModel.LoginSuccess += () =>
            {
                CurrentViewModel = this.shellViewModel;
                this.shellViewModel.Show(); 
            }; 

            this.registerViewModel.LoginRequested += () => CurrentViewModel = this.loginViewModel;
            this.registerViewModel.RegisterSuccess += () =>
            {
                CurrentViewModel = this.shellViewModel;
                this.shellViewModel.Show();
            };

            this.shellViewModel.AddBookRequested += (isEdit) =>
            {
                CurrentViewModel = this.addEditBookViewModel;
                this.addEditBookViewModel.PopulateFields(isEdit); 
            }; 

            this.homeViewModel.EditBookRequested += (isEdit, book) =>
            {
                CurrentViewModel = this.addEditBookViewModel;
                // will populate fields on the current instance
                this.addEditBookViewModel.PopulateFields(isEdit, book);
            };

            this.addEditBookViewModel.CancelRequested += () =>
            {
                CurrentViewModel = this.shellViewModel;
                // refresh books
                this.shellViewModel.Show();
            };

            this.addEditBookViewModel.SearchBookOnlineRequested += () =>
            {
                CurrentViewModel = this.searchBookOnlineViewModel;
            };

            this.searchBookOnlineViewModel.CancelRequested += () =>
            {
                CurrentViewModel = this.addEditBookViewModel;
            }; 

            // set a default view
            CurrentViewModel = this.loginViewModel;
        }
    }
}
