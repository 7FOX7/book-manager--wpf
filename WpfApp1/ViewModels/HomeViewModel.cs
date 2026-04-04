using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Principal;
using System.Text;
using System.Windows;
using System.Windows.Controls.Primitives;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly IAuthService authService; 

        private readonly IBookService bookService;
        // will be invoked when a user clicks 'Add' button
        // when invoked - will show a user 'AddEdit' View
        public event Action<bool>? AddBookRequested;

        // will be invoked when a user clicks 'Edit' button for a certain book
        // when invoked - will use info from the clicked book to fill the form
        public event Action<bool, Book>? EditBookRequested; 

        [ObservableProperty]
        private ObservableCollection<Book> books = [];

        public HomeViewModel(IAuthService authService, IBookService bookService) 
        { 
            this.authService = authService;
            this.bookService = bookService;
        }

        public void LoadBooks()
        {
            // get all books for the current user(if there's a user) 
            Books = this.authService.CurrentUser is not null ? new(this.bookService.GetBooksById(this.authService.CurrentUser.ID)) : [];
        }

        [RelayCommand]
        private void AddBook()
        {
            AddBookRequested?.Invoke(false);
        }

        [RelayCommand]
        private void EditBook(Book book)
        {
            if (book is null) return;

            EditBookRequested?.Invoke(true, book);
        }

        [RelayCommand]
        private void DeleteBook(Book book)
        {
            if (book is null) return;

            MessageBoxResult result = MessageBox.Show("The book will permanently be deleted.", "Are you sure?", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                this.bookService.DeleteBook(book.ID);
                LoadBooks();
            }
        }
    }
}
