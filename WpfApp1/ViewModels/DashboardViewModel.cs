using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using WpfApp1.Models;
using WpfApp1.Services;
using SkiaSharp;
using WpfApp1.Enums;

namespace WpfApp1.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IAuthService authService;

        private readonly IBookService bookService;

        private static readonly string FAVORITE_GENRE = "[FAVORITE GENRE]"; 

        [ObservableProperty]
        private int totalBooks;

        [ObservableProperty]
        private string favoriteGenre = FAVORITE_GENRE;

        [ObservableProperty]
        private ISeries[] statusSeries = [];

        public DashboardViewModel(IAuthService authService, IBookService bookService)
        {
            this.authService = authService;
            this.bookService = bookService;
        }

        public void LoadData()
        {
            List<Book> allBooks = this.authService.CurrentUser is not null
                ? new(this.bookService.GetBooksById(this.authService.CurrentUser.ID))
                : [];

            TotalBooks = allBooks.Count; 
            
            int finishedBooks = allBooks.Count(b => b.Status == StatusType.Finished);

            int currentReadingBooks = allBooks.Count(b => b.Status == StatusType.CurrentlyReading); 

            int wantToReadBooks = allBooks.Count(b => b.Status == StatusType.WantToRead);

            FavoriteGenre = allBooks
                .GroupBy(b => b.Genre)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? FAVORITE_GENRE;

            StatusSeries =
            [
                new PieSeries<int>
                {
                    Name = "Finished",
                    Values = [finishedBooks],
                    Fill = new SolidColorPaint(SKColor.Parse("#228b22"))
                },

                new PieSeries<int>
                {
                    Name = "Currently Reading", 
                    Values = [currentReadingBooks], 
                    Fill = new SolidColorPaint(SKColor.Parse("#e86100"))
                },

                new PieSeries<int>
                {
                    Name = "Want to Read",
                    Values = [wantToReadBooks],
                    Fill = new SolidColorPaint(SKColor.Parse("#00bfff"))
                }
            ];
        }
    }
}
