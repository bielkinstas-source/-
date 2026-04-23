using System;
using System.Threading.Tasks;
namespace KP
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("ПРОТОТИП API ЦИТАТ\n");
            QuoteApiService apiService = new QuoteApiService();
            QuoteModel quote = await apiService.GetRandomQuoteAsync();
            Console.WriteLine("\nРЕЗУЛЬТАТ");
            if (quote != null)
            {
                Console.WriteLine($"Цитата:\"{quote.Text}\"");
                Console.WriteLine($"Автор:{quote.Author}");
            }
            else
            {
                Console.WriteLine("Не вдалося отримати мотивацію.");
            }
            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}