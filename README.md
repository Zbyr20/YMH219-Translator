# YMH219-Translator: Çok Dilli Sözlük ve Çeviri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi Ek Ödev 8 kapsamında geliştirilmiş bir Windows Forms uygulamasıdır. Kullanıcı kaynak ve hedef dili seçip bir metin yazar, uygulama metni **MyMemory** çeviri API'sine gönderir ve gelen çeviriyi ekranda gösterir. İstek sürerken arayüz donmaz.

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çatısı |
| Windows Forms | Masaüstü arayüz |
| `HttpClient` | Web API'ye HTTP GET isteği |
| `async` / `await` | Arayüzü bloklamadan beklemek |
| `System.Text.Json` | JSON cevabını C# nesnelerine çevirmek, geçmişi kaydetmek |
| [MyMemory API](https://mymemory.translated.net/doc/spec.php) | Ücretsiz çeviri servisi |

Ek bir **NuGet paketi kullanılmamıştır**; hepsi .NET'in içinde gelir.

### API tercihi

**MyMemory** seçildi çünkü ücretsizdir ve **API anahtarı gerektirmez**. Bu sayede repoya gizli bir anahtar yüklenme riski yoktur. İstek biçimi:

```
GET https://api.mymemory.translated.net/get?q=Hello%20world&langpair=en|tr
```

Örnek cevap (kısaltılmış):

```json
{
  "responseData": { "translatedText": "Merhaba dünya", "match": 1 },
  "quotaFinished": false,
  "responseDetails": "",
  "responseStatus": 200
}
```

## Kurulum ve Çalıştırma

1. Visual Studio 2026'yı **".NET masaüstü geliştirme"** iş yüküyle kurun (.NET 10 SDK gerekir).
2. Repoyu klonlayın:
   ```
   git clone https://github.com/Zbyr20/YMH219-Translator.git
   ```
3. `YMH219-Translator.sln` dosyasını Visual Studio ile açın.
4. **F5** ile çalıştırın. (Komut satırından: `dotnet run --project Translator`)

Uygulama internet bağlantısı gerektirir.

## Temel Özellikler

- Hazır dil listesinden (10 dil) kaynak ve hedef dil seçimi
- **⇄** butonu ile dilleri ve metinleri yer değiştirme
- Asenkron çeviri: istek sürerken butonlar kapanır, ilerleme çubuğu döner, form donmaz
- **Ctrl+Enter** ile hızlı çeviri, anlık bayt sayacı (servis sınırı 500 bayt)
- Çeviriyi panoya kopyalama
- Hata yönetimi: internet yok, zaman aşımı, servis hatası, kota dolması, boş metin ve aynı dil seçimi durumlarında anlaşılır mesaj; uygulama kapanmaz
- **Çeviri geçmişi** (isteğe bağlı geliştirme): son 100 çeviri listelenir, tıklanınca tekrar ekrana gelir, uygulama kapanıp açılsa da korunur (`%AppData%\YMH219-Translator\gecmis.json`)
- **Geçmişi dosyaya kaydetme** (isteğe bağlı geliştirme): geçmiş `.txt` olarak dışa aktarılabilir

## Proje Yapısı

```
Translator/
├── Models/
│   ├── Dil.cs               # Dil kaydı + hazır dil listesi
│   ├── MyMemoryCevap.cs     # API'nin JSON cevabının C# karşılığı
│   └── CeviriKaydi.cs       # Geçmişteki bir çeviri
├── Services/
│   ├── ICeviriServisi.cs    # Çeviri sözleşmesi (interface)
│   ├── CeviriServisi.cs     # HttpClient ile MyMemory çağrısı
│   ├── CeviriHatasiException.cs
│   └── GecmisServisi.cs     # Geçmişi tutma ve JSON'a kaydetme
├── AnaForm.cs               # Arayüz olayları
└── Program.cs
```

**Tasarım fikri:** Form sadece arayüzle ilgilenir. İnternete gitme işi `CeviriServisi` sınıfında kapsüllenmiştir ve form ona `ICeviriServisi` arayüzü üzerinden ulaşır. Servis teknik hataları (`HttpRequestException`, `JsonException`, zaman aşımı) yakalayıp kullanıcıya gösterilebilecek tek bir `CeviriHatasiException` türüne çevirir.

## Ekran Görüntüleri

**Başarılı çeviri ve geçmiş listesi**

![Ana ekran](docs/ekran-goruntuleri/ana-ekran.png)

**İnternet bağlantısı yokken hata mesajı**

![Hata mesajı](docs/ekran-goruntuleri/hata-mesaji.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- MyMemory tek istekte en fazla **500 bayt** metin kabul eder (Türkçe karakterler 2 bayt sayılır).
- Anahtarsız kullanımda günlük ücretsiz kota sınırlıdır; dolduğunda uygulama bunu mesajla bildirir.
- Çeviri kalitesi servisin çeviri belleğine bağlıdır; bazı ifadeler birebir çevrilebilir.
- Otomatik dil algılama yoktur, kaynak dil elle seçilir.
- İleride eklenebilecekler: çevrilen metni sesli okutma (`System.Speech`), otomatik dil algılama, farklı API seçeneği.

## Öğrenci Bilgileri

- **Ad Soyad:** _Adınızı yazın_
- **Öğrenci No:** _Numaranızı yazın_
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
