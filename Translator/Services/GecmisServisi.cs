using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// Çeviri geçmişini bellekte tutar ve JSON dosyasına kaydeder.
    /// Varsayılan dosya: %AppData%\YMH219-Translator\gecmis.json
    /// (Kullanıcı verisi proje klasörüne değil AppData'ya yazılır; bu yüzden repoya da girmez.)
    /// </summary>
    public class GecmisServisi
    {
        public const int AzamiKayit = 100;

        private static readonly JsonSerializerOptions _jsonAyar = new()
        {
            WriteIndented = true,
            // Türkçe karakterleri ş gibi kaçış kodlarına çevirmeden, okunur şekilde yazar.
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly string _dosyaYolu;
        private readonly List<CeviriKaydi> _kayitlar = new();

        // Dışarıya sadece okunabilir liste veriyoruz: ekleme/silme bu sınıfın metotlarıyla yapılmalı (kapsülleme).
        public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

        public GecmisServisi()
            : this(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-Translator", "gecmis.json"))
        { }

        public GecmisServisi(string dosyaYolu)
        {
            _dosyaYolu = dosyaYolu;
        }

        /// <summary>Uygulama açılırken önceki geçmişi dosyadan okur.</summary>
        public async Task YukleAsync()
        {
            _kayitlar.Clear();
            if (!File.Exists(_dosyaYolu))
                return;

            try
            {
                await using FileStream akis = File.OpenRead(_dosyaYolu);
                var okunan = await JsonSerializer.DeserializeAsync<List<CeviriKaydi>>(akis, _jsonAyar);
                if (okunan != null)
                    _kayitlar.AddRange(okunan.Take(AzamiKayit));
            }
            catch (JsonException)
            {
                // Dosya bozulmuşsa uygulamayı çökertmek yerine boş geçmişle devam ediyoruz.
                _kayitlar.Clear();
            }
        }

        /// <summary>Yeni kaydı listenin başına ekler ve dosyaya yazar.</summary>
        public async Task EkleAsync(CeviriKaydi kayit)
        {
            _kayitlar.Insert(0, kayit);
            if (_kayitlar.Count > AzamiKayit)
                _kayitlar.RemoveRange(AzamiKayit, _kayitlar.Count - AzamiKayit);
            await KaydetAsync();
        }

        public async Task TemizleAsync()
        {
            _kayitlar.Clear();
            await KaydetAsync();
        }

        /// <summary>Geçmişi kullanıcının seçtiği yere okunabilir bir .txt dosyası olarak yazar.</summary>
        public async Task MetinOlarakDisaAktarAsync(string hedefYol)
        {
            var sb = new StringBuilder();
            sb.AppendLine("YMH219 Çeviri - Çeviri Geçmişi");
            sb.AppendLine(new string('=', 40));
            foreach (var k in _kayitlar)
            {
                sb.AppendLine($"[{k.Tarih:dd.MM.yyyy HH:mm}] {k.KaynakDil} → {k.HedefDil}");
                sb.AppendLine($"Metin : {k.Metin}");
                sb.AppendLine($"Çeviri: {k.Ceviri}");
                sb.AppendLine();
            }
            await File.WriteAllTextAsync(hedefYol, sb.ToString(), Encoding.UTF8);
        }

        private async Task KaydetAsync()
        {
            // Klasör yoksa oluştur (varsa bir şey yapmaz).
            Directory.CreateDirectory(Path.GetDirectoryName(_dosyaYolu)!);
            await using FileStream akis = File.Create(_dosyaYolu);
            await JsonSerializer.SerializeAsync(akis, _kayitlar, _jsonAyar);
        }
    }
}
