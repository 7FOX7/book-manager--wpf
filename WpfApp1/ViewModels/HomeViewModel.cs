using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using WpfApp1.Enums;
using WpfApp1.Helpers;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly IAuthService authService; 

        private readonly IBookService bookService;

        // will be invoked when a user clicks 'Edit' button for a certain book
        // when invoked - will use info from the clicked book to fill the form
        public event Action<bool, Book>? EditBookRequested;

        private List<Book> allBooks = [];

        [ObservableProperty]
        private ObservableCollection<Book> filteredBooks = [];

        [ObservableProperty]
        private ObservableCollection<string> genreOptions = [];

        [ObservableProperty]
        private string selectedGenre = "All";

        [ObservableProperty]
        private IEnumerable<string> statusOptions = EnumHelper.MergeEnumAndCustom<StatusType>(["All"]);

        [ObservableProperty]
        private string? selectedStatus = "All";

        [ObservableProperty]
        private string searchText = string.Empty;

        public HomeViewModel(IAuthService authService, IBookService bookService)
        {
            this.authService = authService;
            this.bookService = bookService;
        }

        partial void OnSearchTextChanged(string value) => ApplyFilters();

        partial void OnSelectedGenreChanged(string? oldValue, string newValue) => ApplyFilters();

        partial void OnSelectedStatusChanged(string? oldValue, string? newValue) => ApplyFilters();

        private void ApplyFilters()
        {
            List<Book> filtered = allBooks;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(b => b.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(SelectedGenre) && SelectedGenre != GenreOptions[0])
            {
                filtered = filtered.Where(b => b.Genre == SelectedGenre).ToList();
            }

            // Convert the selected display-name string back to a StatusType for comparison
            if (!string.IsNullOrEmpty(SelectedStatus) && SelectedStatus != "All")
            {
                StatusType? statusEnum = EnumHelper.GetEnumFromDisplayName<StatusType>(SelectedStatus);
                if (statusEnum.HasValue)
                {
                    filtered = filtered.Where(b => b.Status == statusEnum.Value).ToList();
                }
            }

            FilteredBooks = new ObservableCollection<Book>(filtered);
        }

        public void LoadBooks()
        {
            allBooks = this.authService.CurrentUser is not null
                ? new(this.bookService.GetBooksById(this.authService.CurrentUser.ID))
                : [];

            GenreOptions = new ObservableCollection<string>(new[] { "All" }.Concat(allBooks.Select(b => b.Genre).Distinct()));

            // make sure the fields are empty/default when navigating to Home View
            SearchText = string.Empty;
            SelectedGenre = GenreOptions[0];
            SelectedStatus = "All";

            // will be showing all books when first navigated
            FilteredBooks = new ObservableCollection<Book>(allBooks);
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

            MessageBoxResult result = MessageBox.Show($"Are you sure you want to permanently delete \"{book.Title}\"?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);

            if (result != MessageBoxResult.Yes) return;

            bool success = bookService.DeleteBook(book.ID);

            if (!success)
            {
                MessageBox.Show("An unexpected error occurred while deleting the book. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadBooks();
        }
    }
}
