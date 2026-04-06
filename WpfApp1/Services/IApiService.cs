using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public interface IApiService
    {
        public Task<List<BookSearchResult>> SearchBooksByTitle(string title); 
    }
}
