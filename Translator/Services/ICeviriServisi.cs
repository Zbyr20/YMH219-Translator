namespace Translator.Services
{
    /// <summary>
    /// Çeviri yapan her sınıfın uyması gereken sözleşme (interface).
    /// Form sadece bu arayüzü tanır; arkada MyMemory mi, Google mı, sahte bir test servisi mi
    /// olduğunu bilmez. Böylece servisi değiştirmek için formu değiştirmek gerekmez.
    /// </summary>
    public interface ICeviriServisi
    {
        /// <param name="metin">Çevrilecek metin.</param>
        /// <param name="kaynakDilKodu">Örn. "en".</param>
        /// <param name="hedefDilKodu">Örn. "tr".</param>
        /// <returns>Çevrilmiş metin.</returns>
        /// <exception cref="CeviriHatasiException">Ağ, servis veya girdi hatasında.</exception>
        Task<string> CevirAsync(string metin, string kaynakDilKodu, string hedefDilKodu,
                                CancellationToken iptal = default);
    }
}
