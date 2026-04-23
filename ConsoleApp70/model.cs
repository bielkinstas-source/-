using System.Text.Json.Serialization;
namespace KP
{
    public class QuoteModel
    {
        //"q" = властивості Text
        [JsonPropertyName("q")]
        public string Text { get; set; }
        //"a" = Author
        [JsonPropertyName("a")]
        public string Author { get; set; }
    }
}