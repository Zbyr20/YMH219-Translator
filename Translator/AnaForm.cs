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

        // Designer parametresiz kurucu ister; o da gerçek servisi kullanır.
        public AnaForm() : this(new CeviriServisi()) { }

        // Servisi dışarıdan almak (dependency injection) test ederken sahte servis vermeyi mümkün kılar.
        public AnaForm(ICeviriServisi ceviriServisi)
        {
            InitializeComponent();
            _ceviriServisi = ceviriServisi;
            DilleriYukle();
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
    }
}
