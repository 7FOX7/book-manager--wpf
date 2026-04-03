using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        // will be invoked when a user clicks 'Register' button
        // when invoked - will show a user 'AddEdit' View
        public event Action? AddEditBookRequested; 
        
        [RelayCommand]
        private void AddBook()
        {
            AddEditBookRequested?.Invoke();
        }
    }
}
