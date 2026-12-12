using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// MyMemory (https://mymemory.translated.net) ücretsiz ve anahtarsız çeviri API'sini kullanan servis.
    /// İstek örneği: GET https://api.mymemory.translated.net/get?q=Hello&amp;langpair=en|tr
    /// </summary>
    public class CeviriServisi : ICeviriServisi
    {
        // MyMemory tek istekte en fazla 500 bayt (UTF-8) metin kabul ediyor.
        public const int AzamiBayt = 500;

        // HttpClient'ı her istekte yeniden oluşturmak bağlantıları (soket) tüketir.
        // Bu yüzden tüm uygulama boyunca tek bir nesne paylaşıyoruz (static readonly).
        private static readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("https://api.mymemory.translated.net/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        public async Task<string> CevirAsync(string metin, string kaynakDilKodu, string hedefDilKodu,
                                             CancellationToken iptal = default)
        {
            // 1) Girdi kontrolü: hatalı veriyi internete hiç göndermeyelim.
            if (string.IsNullOrWhiteSpace(metin))
                throw new CeviriHatasiException("Çevrilecek metin boş olamaz.");

            if (Encoding.UTF8.GetByteCount(metin) > AzamiBayt)
                throw new CeviriHatasiException(
                    $"Metin çok uzun. Servis en fazla {AzamiBayt} bayt kabul ediyor (Türkçe karakterler 2 bayt sayılır).");

            if (kaynakDilKodu == hedefDilKodu)
                throw new CeviriHatasiException("Kaynak ve hedef dil aynı olamaz.");

            // 2) Adresi oluştur. Uri.EscapeDataString boşluk, ç, ş, & gibi karakterleri URL'ye uygun hale getirir.
            string adres = $"get?q={Uri.EscapeDataString(metin)}" +
                           $"&langpair={Uri.EscapeDataString(kaynakDilKodu + "|" + hedefDilKodu)}";

            MyMemoryCevap? cevap;
            try
            {
                // 3) İsteği gönder ve JSON'u doğrudan MyMemoryCevap nesnesine çevir.
                //    await: cevap gelene kadar arayüz iş parçacığını (UI thread) serbest bırakır, form donmaz.
                cevap = await _http.GetFromJsonAsync<MyMemoryCevap>(adres, iptal);
            }
            catch (HttpRequestException ex)
            {
                // İnternet yok, DNS çözülemedi veya sunucu 4xx/5xx döndü.
                throw new CeviriHatasiException(
                    "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                // Kullanıcı iptal etmediği halde görev iptal olduysa sebep zaman aşımıdır.
                throw new CeviriHatasiException("Servis zamanında cevap vermedi (zaman aşımı). Tekrar deneyin.", ex);
            }
            catch (JsonException ex)
            {
                throw new CeviriHatasiException("Servisten beklenmeyen bir cevap geldi.", ex);
            }

            // 4) Cevabın içeriğini kontrol et.
            if (cevap?.ResponseData?.TranslatedText is not string ceviri || string.IsNullOrWhiteSpace(ceviri))
                throw new CeviriHatasiException("Servis boş bir cevap döndürdü.");

            if (cevap.QuotaFinished == true)
                throw new CeviriHatasiException("Günlük ücretsiz çeviri kotası doldu. Daha sonra tekrar deneyin.");

            if (cevap.ResponseStatus != 200)
            {
                // Hata durumunda MyMemory açıklamayı responseDetails içinde gönderir.
                string detay = string.IsNullOrWhiteSpace(cevap.ResponseDetails) ? ceviri : cevap.ResponseDetails;
                throw new CeviriHatasiException($"Servis hata döndürdü ({cevap.ResponseStatus}): {detay}");
            }

            // Servis bazı karakterleri HTML olarak kodlayabiliyor (&#39; gibi); düz metne çeviriyoruz.
            return System.Net.WebUtility.HtmlDecode(ceviri);
        }
    }
}
