using System.Text;
using Translator.Models;
using Translator.Services;

namespace Translator
{
    /// <summary>
    /// Ana pencere. Sadece arayüzle ilgilenir: kullanıcıdan veriyi alır, servise verir, sonucu gösterir.
    /// İnternete nasıl gidildiğini bilmez; o iş ICeviriServisi'nin.
    /// </summary>
    public partial class AnaForm : Form
    {
        private readonly ICeviriServisi _ceviriServisi;
        private readonly GecmisServisi _gecmisServisi;

        // Designer parametresiz kurucu ister; o da gerçek servisleri kullanır.
        public AnaForm() : this(new CeviriServisi(), new GecmisServisi()) { }

        // Servisleri dışarıdan almak (dependency injection) test ederken sahte servis vermeyi mümkün kılar.
        public AnaForm(ICeviriServisi ceviriServisi, GecmisServisi gecmisServisi)
        {
            InitializeComponent();
            _ceviriServisi = ceviriServisi;
            _gecmisServisi = gecmisServisi;
            DilleriYukle();
        }

        private async void AnaForm_Load(object? sender, EventArgs e)
        {
            try
            {
                await _gecmisServisi.YukleAsync();
                GecmisiGoster();
            }
            catch (Exception ex)
            {
                DurumYaz("Geçmiş yüklenemedi: " + ex.Message);
            }
        }

        private void DilleriYukle()
        {
            // Aynı listeyi iki ComboBox'a ayrı ayrı veriyoruz (ToArray ile kopya),
            // yoksa biri değişince diğeri de değişir (aynı veri kaynağını paylaşırlar).
            cmbKaynak.DataSource = DilListesi.Tumu.ToArray();
            cmbHedef.DataSource = DilListesi.Tumu.ToArray();

            cmbKaynak.SelectedIndex = 1; // İngilizce
            cmbHedef.SelectedIndex = 0;  // Türkçe
        }

        // async void sadece olay (event) metotlarında kullanılır; diğer yerlerde async Task tercih edilir.
        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            await CeviriYapAsync();
        }

        private async Task CeviriYapAsync()
        {
            string metin = txtKaynak.Text.Trim();

            // Basit kontrolleri arayüzde yapıp kullanıcıyı hemen uyarıyoruz.
            if (metin.Length == 0)
            {
                MessageBox.Show("Lütfen çevrilecek bir metin yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKaynak.Focus();
                return;
            }

            if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef)
                return;

            if (kaynak.Kod == hedef.Kod)
            {
                MessageBox.Show("Kaynak ve hedef dil aynı olamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MesgulModu(true);
            try
            {
                // await sırasında form donmaz: pencere taşınabilir, ilerleme çubuğu döner.
                string ceviri = await _ceviriServisi.CevirAsync(metin, kaynak.Kod, hedef.Kod);
                txtSonuc.Text = ceviri;
                DurumYaz($"Çeviri tamamlandı ({kaynak.Ad} → {hedef.Ad}).");
                await GecmiseEkleAsync(new CeviriKaydi(DateTime.Now, kaynak.Kod, hedef.Kod, metin, ceviri));
            }
            catch (CeviriHatasiException ex)
            {
                // Beklenen hatalar: internet yok, servis hatası, kota vb.
                txtSonuc.Clear();
                DurumYaz("Çeviri yapılamadı.");
                MessageBox.Show(ex.Message, "Çeviri yapılamadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Beklenmeyen bir hata olsa bile uygulama kapanmasın.
                txtSonuc.Clear();
                DurumYaz("Beklenmeyen hata.");
                MessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // finally her durumda çalışır: hata olsa da olmasa da arayüzü eski haline getiririz.
                MesgulModu(false);
            }
        }

        /// <summary>
        /// İstek sürerken butonları kapatır ve kullanıcıya beklendiğini gösterir.
        /// Böylece kullanıcı aynı isteği art arda gönderemez.
        /// </summary>
        private void MesgulModu(bool mesgul)
        {
            btnCevir.Enabled = !mesgul;
            btnDegistir.Enabled = !mesgul;
            btnTemizle.Enabled = !mesgul;
            cmbKaynak.Enabled = !mesgul;
            cmbHedef.Enabled = !mesgul;
            pbDurum.Visible = mesgul;
            UseWaitCursor = mesgul;
            btnCevir.Text = mesgul ? "Çevriliyor..." : "Çevir";
            if (mesgul) DurumYaz("Çevriliyor...");
        }

        private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;

        private void btnDegistir_Click(object? sender, EventArgs e)
        {
            // Dilleri ve metinleri yer değiştir: çeviriyi tersine çevirmeyi kolaylaştırır.
            int kaynakIndex = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = kaynakIndex;

            if (txtSonuc.TextLength > 0)
            {
                txtKaynak.Text = txtSonuc.Text;
                txtSonuc.Clear();
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtKaynak.Clear();
            txtSonuc.Clear();
            DurumYaz("Hazır");
            txtKaynak.Focus();
        }

        private void btnKopyala_Click(object? sender, EventArgs e)
        {
            if (txtSonuc.TextLength == 0)
            {
                DurumYaz("Kopyalanacak çeviri yok.");
                return;
            }
            Clipboard.SetText(txtSonuc.Text);
            DurumYaz("Çeviri panoya kopyalandı.");
        }

        private void txtKaynak_TextChanged(object? sender, EventArgs e)
        {
            // Servis bayt sınırı koyduğu için karakter değil bayt sayıyoruz (ş, ğ gibi harfler 2 bayt).
            int bayt = Encoding.UTF8.GetByteCount(txtKaynak.Text);
            lblKarakter.Text = $"{bayt} / {CeviriServisi.AzamiBayt} bayt";
            lblKarakter.ForeColor = bayt > CeviriServisi.AzamiBayt ? Color.Red : SystemColors.ControlText;
        }

        private async void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
        {
            // Çok satırlı kutuda Enter yeni satır demek; bu yüzden kısayol olarak Ctrl+Enter kullanıyoruz.
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (btnCevir.Enabled)
                    await CeviriYapAsync();
            }
        }

        // ---------------- Çeviri geçmişi ----------------

        private async Task GecmiseEkleAsync(CeviriKaydi kayit)
        {
            try
            {
                await _gecmisServisi.EkleAsync(kayit);
            }
            catch (IOException ex)
            {
                // Kayıt dosyaya yazılamasa bile çeviri başarılı; sadece kullanıcıyı bilgilendiriyoruz.
                DurumYaz("Çeviri yapıldı ama geçmiş kaydedilemedi: " + ex.Message);
            }
            GecmisiGoster();
        }

        private void GecmisiGoster()
        {
            // DataSource'u önce null yapıp tekrar vermek, ListBox'ın listeyi yeniden çizmesini sağlar.
            lstGecmis.SelectedIndexChanged -= lstGecmis_SelectedIndexChanged;
            lstGecmis.DataSource = null;
            lstGecmis.DataSource = _gecmisServisi.Kayitlar.ToList();
            lstGecmis.ClearSelected();
            lstGecmis.SelectedIndexChanged += lstGecmis_SelectedIndexChanged;
        }

        private void lstGecmis_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Geçmişten bir kayda tıklanınca o çeviriyi tekrar ekrana getir.
            if (lstGecmis.SelectedItem is not CeviriKaydi kayit)
                return;

            DiliSec(cmbKaynak, kayit.KaynakDil);
            DiliSec(cmbHedef, kayit.HedefDil);
            txtKaynak.Text = kayit.Metin;
            txtSonuc.Text = kayit.Ceviri;
            DurumYaz($"Geçmişten yüklendi ({kayit.Tarih:dd.MM.yyyy HH:mm}).");
        }

        private static void DiliSec(ComboBox kutu, string kod)
        {
            for (int i = 0; i < kutu.Items.Count; i++)
            {
                if (kutu.Items[i] is Dil d && d.Kod == kod)
                {
                    kutu.SelectedIndex = i;
                    return;
                }
            }
        }

        private async void btnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (_gecmisServisi.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // using: diyalog işi bitince bellekten temizlenir (Dispose).
            using var diyalog = new SaveFileDialog
            {
                Title = "Çeviri geçmişini kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"ceviri-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}.txt"
            };

            if (diyalog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                await _gecmisServisi.MetinOlarakDisaAktarAsync(diyalog.FileName);
                DurumYaz("Geçmiş kaydedildi: " + diyalog.FileName);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnGecmisTemizle_Click(object? sender, EventArgs e)
        {
            if (_gecmisServisi.Kayitlar.Count == 0)
                return;

            var onay = MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
                return;

            try
            {
                await _gecmisServisi.TemizleAsync();
                DurumYaz("Geçmiş temizlendi.");
            }
            catch (IOException ex)
            {
                DurumYaz("Geçmiş dosyası silinemedi: " + ex.Message);
            }
            GecmisiGoster();
        }
    }
}
