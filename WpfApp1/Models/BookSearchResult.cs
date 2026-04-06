using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.Models
{
    public class BookSearchResult
    {
        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string? CoverUrl { get; set; }
    }
}
