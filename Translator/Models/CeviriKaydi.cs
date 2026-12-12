namespace Translator.Models
{
    /// <summary>
    /// Yapılmış bir çeviriyi geçmişte saklamak için kullanılan kayıt.
    /// Dil kodlarını saklıyoruz; adlar gerektiğinde DilListesi'nden bulunur.
    /// </summary>
    public record CeviriKaydi(DateTime Tarih, string KaynakDil, string HedefDil, string Metin, string Ceviri)
    {
        // ListBox'ta görünecek kısa özet. Uzun metinleri 30 karakterde kesiyoruz.
        public override string ToString()
        {
            string ozet = Metin.Length > 30 ? Metin[..30] + "..." : Metin;
            ozet = ozet.Replace(Environment.NewLine, " ");
            return $"{Tarih:HH:mm} {KaynakDil}→{HedefDil}: {ozet}";
        }
    }
}
