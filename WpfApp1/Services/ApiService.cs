using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient httpClient; 

        // don't forget to register a httpclient
        public ApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<List<BookSearchResult>> SearchBooksByTitle(string title)
        {
            string url = $"https://openlibrary.org/search.json?title={Uri.EscapeDataString(title)}&fields=title,author_name,cover_i&limit=11";

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            List<Doc>? docs = JsonSerializer.Deserialize<SearchResponse>(json)?.Docs;

            if (docs is null || !docs.Any())
            {
                return [];
            }

            return [.. docs.Select(doc => new BookSearchResult
            {
                Title = doc.Title ?? string.Empty,
                Author = doc.AuthorName?.FirstOrDefault() ?? string.Empty,
                CoverUrl = doc.CoverId.HasValue ? $"https://covers.openlibrary.org/b/id/{doc.CoverId}-M.jpg" : null
            })]; 
        }
    }

    class SearchResponse
    {
        [JsonPropertyName("docs")]
        public List<Doc>? Docs { get; set; }
    }

    class Doc
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("author_name")]
        public List<string>? AuthorName { get; set; }

        [JsonPropertyName("cover_i")]
        public int? CoverId { get; set; }
    }
}
