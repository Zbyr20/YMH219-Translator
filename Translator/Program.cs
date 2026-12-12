namespace Translator
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Yüksek DPI, varsayılan yazı tipi gibi WinForms ayarlarını uygular.
            ApplicationConfiguration.Initialize();
            Application.Run(new AnaForm());
        }
    }
}
