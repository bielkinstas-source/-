using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
namespace KP
{
    public class QuoteApiService
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly string _apiUrl = "https://zenquotes.io/api/random";
        public async Task<QuoteModel> GetRandomQuoteAsync()
        {
            try
            {
                Console.WriteLine("Відправляємо запит до ZenQuotes API...");
                //отримуємо JSON з сервера
                string responseJson = await _httpClient.GetStringAsync(_apiUrl);
                var quotes = JsonSerializer.Deserialize<List<QuoteModel>>(responseJson);

                if (quotes != null && quotes.Count > 0)
                {
                    return quotes[0];
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Помилка мережі]: {ex.Message}");
                return null;
            }
        }
    }
}