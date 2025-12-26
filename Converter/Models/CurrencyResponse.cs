using System.Text.Json.Serialization;

namespace Converter.Models
{
    ///содержит информацию о дате и курсах валют
    public class CurrencyResponse
    {
        ///дата, на которую актуальны курсы валют
        [JsonPropertyName("Date")]
        public DateTime Date { get; set; }

        ///предыдущая дат, для которой были доступны курсы
        [JsonPropertyName("PreviousDate")]
        public DateTime PreviousDate { get; set; }

        ///предыдущий урл для получения курсов
        [JsonPropertyName("PreviousURL")]
        public string? PreviousURL { get; set; }

        ///временная метка (последнего обновления)
        [JsonPropertyName("Timestamp")]
        public DateTime Timestamp { get; set; }

        ///словарь валют( где ключ буквенный код валюты)
        [JsonPropertyName("Valute")]
        public Dictionary<string, Valute>? Valute { get; set; }
    }
}
