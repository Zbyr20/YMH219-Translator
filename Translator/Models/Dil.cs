namespace Translator.Models
{
    /// <summary>
    /// Bir dili temsil eder. Ad kullanıcıya gösterilir, Kod API'ye gönderilir.
    /// record: sadece veri taşıyan, değişmeyen (immutable) küçük sınıflar için kısa yazım.
    /// </summary>
    public record Dil(string Ad, string Kod)
    {
        // ComboBox bir nesneyi listelerken ToString() sonucunu yazar.
        // Bunu ezerek (override) listede "Türkçe (tr)" görünmesini sağlıyoruz.
        public override string ToString() => $"{Ad} ({Kod})";
    }

    /// <summary>
    /// Uygulamada seçilebilecek hazır dil listesi.
    /// static: nesne oluşturmadan DilListesi.Tumu diye erişilir.
    /// </summary>
    public static class DilListesi
    {
        public static IReadOnlyList<Dil> Tumu { get; } = new List<Dil>
        {
            new("Türkçe", "tr"),
            new("İngilizce", "en"),
            new("Almanca", "de"),
            new("Fransızca", "fr"),
            new("İspanyolca", "es"),
            new("İtalyanca", "it"),
            new("Rusça", "ru"),
            new("Arapça", "ar"),
            new("Japonca", "ja"),
            new("Çince (Basitleştirilmiş)", "zh-CN"),
        };
    }
}
