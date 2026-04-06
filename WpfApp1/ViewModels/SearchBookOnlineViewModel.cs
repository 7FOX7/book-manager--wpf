using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using WpfApp1.Models;
using WpfApp1.Enums;
using System.Windows;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public partial class SearchBookOnlineViewModel : ObservableObject
    {
        private readonly IApiService apiService; 

        private readonly IBookService bookService;

        private readonly IAuthService authService;

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private SearchStatusType? searchStatus;

        [ObservableProperty]
        private ObservableCollection<BookSearchResult> bookResults = [];

        [ObservableProperty]
        private BookSearchResult? selectedBook;

        // when invoked - will navigate back to previous view
        public event Action? CancelRequested; 

        public SearchBookOnlineViewModel(IApiService apiService, IBookService bookService, IAuthService authService)
        {
            this.apiService = apiService; 
            this.bookService = bookService;
            this.authService = authService;
        }

        private void Reset()
        {
            SearchText = string.Empty; 
            SearchStatus = null;
            BookResults = [];
            SelectedBook = null; 
        }

        [RelayCommand]
        private async Task SearchBook()
        {
            try
            {
                BookResults = []; 
                string title = SearchText.Trim();

                if (string.IsNullOrWhiteSpace(title))
                {
                    SearchStatus = SearchStatusType.NoResults;
                    return;
                }

                // change the status
                SearchStatus = SearchStatusType.Loading;

                // get books based on the searched title
                List<BookSearchResult> bookSearchResults = await apiService.SearchBooksByTitle(title);

                BookResults = new ObservableCollection<BookSearchResult>(bookSearchResults);
                // if no books were found based on the search - change the search status, otherwise, hide it
                SearchStatus = !BookResults.Any() ? SearchStatusType.NoResults : null;
            }
            catch (Exception ex)
            {
                SearchStatus = SearchStatusType.Error;

                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            Reset(); 
            CancelRequested?.Invoke(); 
        }

        [RelayCommand]
        private async Task AddToCollection()
        {
            if (SelectedBook is not null)
            {
                // if there's already a book in a collection, then don't add it
                if (bookService.GetBookByTitleAndAuthor(SelectedBook.Title, SelectedBook.Author) != null)
                {
                    MessageBox.Show("You already have the book in your collection", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);

                    return;
                }

                bookService.AddBook(new Book
                {
                    Title = SelectedBook.Title,
                    Author = SelectedBook.Author,
                    Genre = "[UNKNOWN]",
                    Status = StatusType.WantToRead, 
                    CoverUrl = SelectedBook.CoverUrl,
                    UserID = authService.CurrentUser!.ID
                }); 

                MessageBox.Show("The book has been added to your collection", "Note", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
