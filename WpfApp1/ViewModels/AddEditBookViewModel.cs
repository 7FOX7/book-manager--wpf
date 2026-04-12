using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using WpfApp1.Enums;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public partial class AddEditBookViewModel : ObservableObject
    {
        private readonly IAuthService authService;

        private readonly IBookService bookService;

        [ObservableProperty]
        private int bookId = -1; 

        [ObservableProperty]
        private string title = string.Empty;

        [ObservableProperty]
        private string author = string.Empty;

        [ObservableProperty]
        private string genre = string.Empty;

        [ObservableProperty]
        private StatusType selectedStatus = StatusType.WantToRead;

        [ObservableProperty]
        private int? selectedRating;

        [ObservableProperty]
        private string? notes;

        [ObservableProperty]
        private string? coverUrl;

        // will be invoked when a user clicks 'Cancel' button
        // when invoked - will navigate a user back to Home View
        public event Action? CancelRequested;

        // will be invoked when a user clicks 'Search Book Online' button
        // when invoked - will navigate a user to SearchBookOnline View
        public event Action? SearchBookOnlineRequested;

        public static IEnumerable<StatusType> StatusOptions => Enum.GetValues<StatusType>();
        public static List<int> RatingOptions => [1, 2, 3, 4, 5];

        // if we're adding a new book, this value will be false. when editing - true
        private bool isEdit = false;

        public AddEditBookViewModel(IAuthService authService, IBookService bookService)
        {
            this.authService = authService;
            this.bookService = bookService;
        }

        public void PopulateFields(bool isEdit, Book? bookToEdit = null)
        {
            this.isEdit = isEdit;

            if (bookToEdit is not null)
            {
                BookId = bookToEdit.ID;
                Title = bookToEdit.Title;
                Author = bookToEdit.Author;
                Genre = bookToEdit.Genre;
                SelectedStatus = bookToEdit.Status;
                SelectedRating = bookToEdit.Rating;
                Notes = bookToEdit.Notes;
                CoverUrl = bookToEdit.CoverUrl;
            }
        }

        private void Reset()
        {
            BookId = -1;
            Title = string.Empty;
            Author = string.Empty;
            Genre = string.Empty;
            SelectedStatus = StatusType.WantToRead;
            SelectedRating = null;
            Notes = string.Empty;
            CoverUrl = string.Empty;
        }

        [RelayCommand]
        private void Cancel()
        {
            Reset();
            CancelRequested?.Invoke();
        }

        [RelayCommand]
        private void Save()
        {
            string errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Title.Trim()))
            {
                errorMessage += "Title is required.\n";
            }

            if (string.IsNullOrWhiteSpace(Author.Trim()))
            {
                errorMessage += "Author is required.\n";
            }

            if (string.IsNullOrWhiteSpace(Genre.Trim()))
            {
                errorMessage += "Genre is required.\n"; 
            }

            if (Genre.Trim().ToLower() == "all")
            {
                errorMessage += "Genre cannot be 'all'.\n";
            }

            if (bookService.GetBookByTitleAndAuthor(Title, Author) != null && bookService.GetBookByTitleAndAuthor(Title, Author)?.ID != BookId)
            {
                errorMessage += "You already have this book in your collection.\n";
            }

            // show an error message window
            if (!string.IsNullOrWhiteSpace(errorMessage))
            {
                MessageBox.Show(errorMessage, "Validation error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return; 
            }

            bool success = isEdit ? bookService.UpdateBook(
                new Book
                {
                    ID = BookId,
                    Title = Title.Trim(),
                    Author = Author.Trim(),
                    Genre = Genre.Trim(),
                    Status = SelectedStatus,
                    Rating = SelectedRating,
                    Notes = Notes,
                    CoverUrl = CoverUrl,
                    UserID = authService.CurrentUser!.ID
                }
            ) : bookService.AddBook(
                new Book
                {
                    Title = Title.Trim(),
                    Author = Author.Trim(),
                    Genre = Genre.Trim(),
                    Status = SelectedStatus,
                    Rating = SelectedRating,
                    Notes = Notes,
                    CoverUrl = CoverUrl,
                    UserID = authService.CurrentUser!.ID
                }
            );

            if (!success)
            {
                MessageBox.Show("An unexpected error occurred while saving the book. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Book details were saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            Reset();
            CancelRequested?.Invoke();
        }

        [RelayCommand]
        private void SearchBookOnline()
        {
            SearchBookOnlineRequested?.Invoke();
        }
    }
}
