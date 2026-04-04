using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using WpfApp1.Models;

namespace WpfApp1.ViewModels
{
    public partial class AddEditBookViewModel : ObservableObject
    {
        [ObservableProperty]
        private string title = string.Empty;

        [ObservableProperty]
        private string author = string.Empty;

        [ObservableProperty]
        private string genre = string.Empty;

        [ObservableProperty]
        private StatusType selectedStatus;

        [ObservableProperty]
        private int? selectedRating;

        [ObservableProperty]
        private string? notes;

        [ObservableProperty]
        private string? coverUrl;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        public static IEnumerable<StatusType> StatusOptions => Enum.GetValues<StatusType>();

        public static List<int> RatingOptions => [ 1, 2, 3, 4, 5 ]; 

        public void PopulateFields(Book bookToEdit)
        {
            if (bookToEdit is not null)
            { 
                Title = bookToEdit.Title;
                Author = bookToEdit.Author;
                Genre = bookToEdit.Genre;
                SelectedStatus = bookToEdit.Status; 
                SelectedRating = bookToEdit.Rating;
                Notes = bookToEdit.Notes;
                CoverUrl = bookToEdit.CoverUrl;
            }
        }
    }
}
