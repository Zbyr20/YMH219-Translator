namespace Translator.Services
{
    /// <summary>
    /// Çeviri sırasında oluşan, kullanıcıya gösterilebilecek hataları temsil eder.
    /// Servis teknik hataları (HttpRequestException, JsonException...) yakalayıp
    /// bunu anlaşılır bir Türkçe mesajla fırlatır. Form sadece bu tek türü yakalar.
    /// </summary>
    public class CeviriHatasiException : Exception
    {
        public CeviriHatasiException(string mesaj) : base(mesaj) { }

        // innerException: asıl teknik hatayı kaybetmemek için içine saklarız (hata ayıklarken işe yarar).
        public CeviriHatasiException(string mesaj, Exception icHata) : base(mesaj, icHata) { }
    }
}
