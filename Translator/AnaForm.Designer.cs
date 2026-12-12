namespace Translator
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
            btnDegistir = new Button();
            lblHedef = new Label();
            cmbHedef = new ComboBox();
            lblMetin = new Label();
            txtKaynak = new TextBox();
            lblKarakter = new Label();
            btnTemizle = new Button();
            btnCevir = new Button();
            lblSonuc = new Label();
            txtSonuc = new TextBox();
            btnKopyala = new Button();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            pbDurum = new ToolStripProgressBar();
            grpGecmis = new GroupBox();
            lstGecmis = new ListBox();
            btnGecmisKaydet = new Button();
            btnGecmisTemizle = new Button();
            statusStrip.SuspendLayout();
            grpGecmis.SuspendLayout();
            SuspendLayout();
            // 
            // lblKaynak
            // 
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new Point(12, 15);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Size = new Size(65, 15);
            lblKaynak.TabIndex = 0;
            lblKaynak.Text = "Kaynak dil:";
            // 
            // cmbKaynak
            // 
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Location = new Point(12, 35);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(220, 23);
            cmbKaynak.TabIndex = 1;
            // 
            // btnDegistir
            // 
            btnDegistir.Location = new Point(245, 33);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(45, 27);
            btnDegistir.TabIndex = 2;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = true;
            btnDegistir.Click += btnDegistir_Click;
            // 
            // lblHedef
            // 
            lblHedef.AutoSize = true;
            lblHedef.Location = new Point(305, 15);
            lblHedef.Name = "lblHedef";
            lblHedef.Size = new Size(59, 15);
            lblHedef.TabIndex = 3;
            lblHedef.Text = "Hedef dil:";
            // 
            // cmbHedef
            // 
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.FormattingEnabled = true;
            cmbHedef.Location = new Point(305, 35);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(220, 23);
            cmbHedef.TabIndex = 4;
            // 
            // lblMetin
            // 
            lblMetin.AutoSize = true;
            lblMetin.Location = new Point(12, 72);
            lblMetin.Name = "lblMetin";
            lblMetin.Size = new Size(205, 15);
            lblMetin.TabIndex = 5;
            lblMetin.Text = "Çevrilecek metin (Ctrl+Enter = Çevir):";
            // 
            // txtKaynak
            // 
            txtKaynak.AcceptsReturn = true;
            txtKaynak.Location = new Point(12, 92);
            txtKaynak.MaxLength = 500;
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.Size = new Size(513, 120);
            txtKaynak.TabIndex = 6;
            txtKaynak.TextChanged += txtKaynak_TextChanged;
            txtKaynak.KeyDown += txtKaynak_KeyDown;
            // 
            // lblKarakter
            // 
            lblKarakter.AutoSize = true;
            lblKarakter.Location = new Point(12, 222);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Size = new Size(76, 15);
            lblKarakter.TabIndex = 7;
            lblKarakter.Text = "0 / 500 bayt";
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(279, 216);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(120, 32);
            btnTemizle.TabIndex = 8;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(405, 216);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(120, 32);
            btnCevir.TabIndex = 9;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(12, 258);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(42, 15);
            lblSonuc.TabIndex = 10;
            lblSonuc.Text = "Çeviri:";
            // 
            // txtSonuc
            // 
            txtSonuc.BackColor = SystemColors.Window;
            txtSonuc.Location = new Point(12, 278);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(513, 120);
            txtSonuc.TabIndex = 11;
            // 
            // btnKopyala
            // 
            btnKopyala.Location = new Point(405, 404);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(120, 30);
            btnKopyala.TabIndex = 12;
            btnKopyala.Text = "Kopyala";
            btnKopyala.UseVisualStyleBackColor = true;
            btnKopyala.Click += btnKopyala_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, pbDurum });
            statusStrip.Location = new Point(0, 448);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(790, 22);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 13;
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(673, 17);
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pbDurum
            // 
            pbDurum.MarqueeAnimationSpeed = 30;
            pbDurum.Name = "pbDurum";
            pbDurum.Size = new Size(100, 16);
            pbDurum.Style = ProgressBarStyle.Marquee;
            pbDurum.Visible = false;
            // 
            // grpGecmis
            // 
            grpGecmis.Controls.Add(lstGecmis);
            grpGecmis.Controls.Add(btnGecmisKaydet);
            grpGecmis.Controls.Add(btnGecmisTemizle);
            grpGecmis.Location = new Point(540, 10);
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Size = new Size(238, 428);
            grpGecmis.TabIndex = 14;
            grpGecmis.TabStop = false;
            grpGecmis.Text = "Çeviri Geçmişi";
            // 
            // lstGecmis
            // 
            lstGecmis.FormattingEnabled = true;
            lstGecmis.HorizontalScrollbar = true;
            lstGecmis.IntegralHeight = false;
            lstGecmis.ItemHeight = 15;
            lstGecmis.Location = new Point(10, 22);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(218, 330);
            lstGecmis.TabIndex = 0;
            lstGecmis.SelectedIndexChanged += lstGecmis_SelectedIndexChanged;
            // 
            // btnGecmisKaydet
            // 
            btnGecmisKaydet.Location = new Point(10, 358);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(218, 28);
            btnGecmisKaydet.TabIndex = 1;
            btnGecmisKaydet.Text = "Geçmişi Dosyaya Kaydet";
            btnGecmisKaydet.UseVisualStyleBackColor = true;
            btnGecmisKaydet.Click += btnGecmisKaydet_Click;
            // 
            // btnGecmisTemizle
            // 
            btnGecmisTemizle.Location = new Point(10, 390);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(218, 28);
            btnGecmisTemizle.TabIndex = 2;
            btnGecmisTemizle.Text = "Geçmişi Temizle";
            btnGecmisTemizle.UseVisualStyleBackColor = true;
            btnGecmisTemizle.Click += btnGecmisTemizle_Click;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 470);
            Controls.Add(lblKaynak);
            Controls.Add(cmbKaynak);
            Controls.Add(btnDegistir);
            Controls.Add(lblHedef);
            Controls.Add(cmbHedef);
            Controls.Add(lblMetin);
            Controls.Add(txtKaynak);
            Controls.Add(lblKarakter);
            Controls.Add(btnTemizle);
            Controls.Add(btnCevir);
            Controls.Add(lblSonuc);
            Controls.Add(txtSonuc);
            Controls.Add(btnKopyala);
            Controls.Add(grpGecmis);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Çeviri";
            Load += AnaForm_Load;
            statusStrip.ResumeLayout(false);
            grpGecmis.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private Button btnDegistir;
        private Label lblHedef;
        private ComboBox cmbHedef;
        private Label lblMetin;
        private TextBox txtKaynak;
        private Label lblKarakter;
        private Button btnTemizle;
        private Button btnCevir;
        private Label lblSonuc;
        private TextBox txtSonuc;
        private Button btnKopyala;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar pbDurum;
        private GroupBox grpGecmis;
        private ListBox lstGecmis;
        private Button btnGecmisKaydet;
        private Button btnGecmisTemizle;
    }
}
