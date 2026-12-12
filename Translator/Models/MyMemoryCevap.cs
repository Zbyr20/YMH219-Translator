using System.Text.Json.Serialization;

namespace Translator.Models
{
    /// <summary>
    /// MyMemory API'sinin döndürdüğü JSON'un C# karşılığı (DTO: Data Transfer Object).
    /// Örnek cevap:
    /// {
    ///   "responseData": { "translatedText": "Merhaba dünya", "match": 1 },
    ///   "quotaFinished": false,
    ///   "responseDetails": "",
    ///   "responseStatus": 200
    /// }
    /// Sadece ihtiyacımız olan alanları yazıyoruz; diğerlerini System.Text.Json yok sayar.
    /// </summary>
    public class MyMemoryCevap
    {
        [JsonPropertyName("responseData")]
        public MyMemoryVeri? ResponseData { get; set; }

        [JsonPropertyName("quotaFinished")]
        public bool? QuotaFinished { get; set; }

        [JsonPropertyName("responseDetails")]
        public string? ResponseDetails { get; set; }

        // Servis bu alanı bazen sayı (200), bazen metin ("403") olarak gönderiyor.
        // AllowReadingFromString ikisini de int olarak okumamızı sağlar.
        [JsonPropertyName("responseStatus")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public int ResponseStatus { get; set; }
    }

    public class MyMemoryVeri
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; set; }

        [JsonPropertyName("match")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public double? Match { get; set; }
    }
}
