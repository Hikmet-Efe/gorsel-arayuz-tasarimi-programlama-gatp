using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    partial class FrmGorevlendirmeler
    {
        /// <summary>
        /// Tasarımcı bileşen konteyneri.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Kullanılan kaynakları temizler.
        /// </summary>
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
            this.components = new Container();
            DataGridViewCellStyle alternatingStyle = new DataGridViewCellStyle();

            this.pnlForm = new Panel();
            this.grpAtama = new GroupBox();
            this.tlpAtama = new TableLayoutPanel();
            this.lblOlay = new Label();
            this.cmbOlay = new ComboBox();
            this.lblEkip = new Label();
            this.cmbEkip = new ComboBox();
            this.lblKaynak = new Label();
            this.cmbKaynak = new ComboBox();
            this.lblVerilenMiktar = new Label();
            this.nudVerilenMiktar = new NumericUpDown();
            this.lblKaynakStokBilgi = new Label();

            this.grpGorevDetay = new GroupBox();
            this.tlpGorevDetay = new TableLayoutPanel();
            this.lblGorevTarihi = new Label();
            this.dtpGorevTarihi = new DateTimePicker();
            this.lblOncelik = new Label();
            this.cmbOncelik = new ComboBox();
            this.lblGorevDurum = new Label();
            this.cmbGorevDurum = new ComboBox();
            this.lblNotlar = new Label();
            this.txtNotlar = new TextBox();

            this.lblIpucu = new Label();
            this.flpButonlar = new FlowLayoutPanel();
            this.btnEkle = new Button();
            this.btnGuncelle = new Button();
            this.btnSil = new Button();
            this.btnTemizle = new Button();
            this.btnCsv = new Button();
            this.btnKapat = new Button();

            this.pnlListe = new Panel();
            this.pnlFiltre = new Panel();
            this.txtAra = new TextBox();
            this.cmbFiltreDurum = new ComboBox();
            this.cmbFiltreOncelik = new ComboBox();
            this.dgvGorevlendirmeler = new DataGridView();

            this.stsDurum = new StatusStrip();
            this.lblDurum = new ToolStripStatusLabel();
            this.lblSayi = new ToolStripStatusLabel();

            this.errDogrulama = new ErrorProvider(this.components);
            this.toolTip1 = new ToolTip(this.components);

            this.pnlForm.SuspendLayout();
            this.grpAtama.SuspendLayout();
            this.tlpAtama.SuspendLayout();
            ((ISupportInitialize)(this.nudVerilenMiktar)).BeginInit();
            this.grpGorevDetay.SuspendLayout();
            this.tlpGorevDetay.SuspendLayout();
            this.flpButonlar.SuspendLayout();
            this.pnlListe.SuspendLayout();
            this.pnlFiltre.SuspendLayout();
            ((ISupportInitialize)(this.dgvGorevlendirmeler)).BeginInit();
            this.stsDurum.SuspendLayout();
            ((ISupportInitialize)(this.errDogrulama)).BeginInit();
            this.SuspendLayout();

            // 
            // errDogrulama
            // 
            this.errDogrulama.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            this.errDogrulama.ContainerControl = this;

            // 
            // toolTip1
            // 
            this.toolTip1.AutoPopDelay = 5000;
            this.toolTip1.InitialDelay = 500;
            this.toolTip1.IsBalloon = true;
            this.toolTip1.ReshowDelay = 200;
            this.toolTip1.ShowAlways = true;
            this.toolTip1.ToolTipIcon = ToolTipIcon.Info;
            this.toolTip1.ToolTipTitle = "İpucu";

            // 
            // grpAtama
            // 
            this.grpAtama.Controls.Add(this.tlpAtama);
            this.grpAtama.Controls.Add(this.lblKaynakStokBilgi);
            this.grpAtama.Dock = DockStyle.Top;
            this.grpAtama.Location = new Point(12, 12);
            this.grpAtama.Name = "grpAtama";
            this.grpAtama.Padding = new Padding(8);
            this.grpAtama.Size = new Size(391, 204);
            this.grpAtama.TabIndex = 0;
            this.grpAtama.TabStop = false;
            this.grpAtama.Text = "Olay, Ekip ve Kaynak Eşleştirme";

            // 
            // tlpAtama
            // 
            this.tlpAtama.ColumnCount = 2;
            this.tlpAtama.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            this.tlpAtama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpAtama.Controls.Add(this.lblOlay, 0, 0);
            this.tlpAtama.Controls.Add(this.cmbOlay, 1, 0);
            this.tlpAtama.Controls.Add(this.lblEkip, 0, 1);
            this.tlpAtama.Controls.Add(this.cmbEkip, 1, 1);
            this.tlpAtama.Controls.Add(this.lblKaynak, 0, 2);
            this.tlpAtama.Controls.Add(this.cmbKaynak, 1, 2);
            this.tlpAtama.Controls.Add(this.lblVerilenMiktar, 0, 3);
            this.tlpAtama.Controls.Add(this.nudVerilenMiktar, 1, 3);
            this.tlpAtama.Dock = DockStyle.Top;
            this.tlpAtama.Location = new Point(8, 24);
            this.tlpAtama.Name = "tlpAtama";
            this.tlpAtama.RowCount = 4;
            this.tlpAtama.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpAtama.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpAtama.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpAtama.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpAtama.Size = new Size(375, 132);
            this.tlpAtama.TabIndex = 0;

            // 
            // lblOlay
            // 
            this.lblOlay.Anchor = AnchorStyles.Left;
            this.lblOlay.AutoSize = true;
            this.lblOlay.Location = new Point(3, 7);
            this.lblOlay.Name = "lblOlay";
            this.lblOlay.Size = new Size(71, 17);
            this.lblOlay.TabIndex = 0;
            this.lblOlay.Text = "Afet &Olayı:";

            // 
            // cmbOlay
            // 
            this.cmbOlay.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbOlay.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbOlay.FormattingEnabled = true;
            this.cmbOlay.Location = new Point(115, 3);
            this.cmbOlay.Margin = new Padding(3, 3, 20, 3);
            this.cmbOlay.Name = "cmbOlay";
            this.cmbOlay.Size = new Size(240, 25);
            this.cmbOlay.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cmbOlay, "Görevlendirmenin bağlı olduğu afet olayını seçin.");
            this.cmbOlay.SelectedIndexChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblEkip
            // 
            this.lblEkip.Anchor = AnchorStyles.Left;
            this.lblEkip.AutoSize = true;
            this.lblEkip.Location = new Point(3, 39);
            this.lblEkip.Name = "lblEkip";
            this.lblEkip.Size = new Size(102, 17);
            this.lblEkip.TabIndex = 2;
            this.lblEkip.Text = "Müdahale &Ekibi:";

            // 
            // cmbEkip
            // 
            this.cmbEkip.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbEkip.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEkip.FormattingEnabled = true;
            this.cmbEkip.Location = new Point(115, 35);
            this.cmbEkip.Margin = new Padding(3, 3, 20, 3);
            this.cmbEkip.Name = "cmbEkip";
            this.cmbEkip.Size = new Size(240, 25);
            this.cmbEkip.TabIndex = 3;
            this.toolTip1.SetToolTip(this.cmbEkip, "Görevlendirilecek müdahale ekibini seçin.");
            this.cmbEkip.SelectedIndexChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblKaynak
            // 
            this.lblKaynak.Anchor = AnchorStyles.Left;
            this.lblKaynak.AutoSize = true;
            this.lblKaynak.Location = new Point(3, 71);
            this.lblKaynak.Name = "lblKaynak";
            this.lblKaynak.Size = new Size(55, 17);
            this.lblKaynak.TabIndex = 4;
            this.lblKaynak.Text = "&Kaynak:";

            // 
            // cmbKaynak
            // 
            this.cmbKaynak.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKaynak.FormattingEnabled = true;
            this.cmbKaynak.Location = new Point(115, 67);
            this.cmbKaynak.Margin = new Padding(3, 3, 20, 3);
            this.cmbKaynak.Name = "cmbKaynak";
            this.cmbKaynak.Size = new Size(240, 25);
            this.cmbKaynak.TabIndex = 5;
            this.toolTip1.SetToolTip(this.cmbKaynak, "İsteğe bağlı olarak sevk edilecek yardım kaynağını seçin.");
            this.cmbKaynak.SelectedIndexChanged += new EventHandler(this.cmbKaynak_SelectedIndexChanged);

            // 
            // lblVerilenMiktar
            // 
            this.lblVerilenMiktar.Anchor = AnchorStyles.Left;
            this.lblVerilenMiktar.AutoSize = true;
            this.lblVerilenMiktar.Location = new Point(3, 103);
            this.lblVerilenMiktar.Name = "lblVerilenMiktar";
            this.lblVerilenMiktar.Size = new Size(92, 17);
            this.lblVerilenMiktar.TabIndex = 6;
            this.lblVerilenMiktar.Text = "Verilen &Miktar:";

            // 
            // nudVerilenMiktar
            // 
            this.nudVerilenMiktar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.nudVerilenMiktar.Location = new Point(115, 99);
            this.nudVerilenMiktar.Margin = new Padding(3, 3, 20, 3);
            this.nudVerilenMiktar.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudVerilenMiktar.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudVerilenMiktar.Name = "nudVerilenMiktar";
            this.nudVerilenMiktar.Size = new Size(240, 25);
            this.nudVerilenMiktar.TabIndex = 7;
            this.nudVerilenMiktar.ThousandsSeparator = true;
            this.nudVerilenMiktar.Value = new decimal(new int[] { 0, 0, 0, 0 });
            this.toolTip1.SetToolTip(this.nudVerilenMiktar, "Seçilen kaynaktan verilecek miktarı girin (stoktan düşülür).");
            this.nudVerilenMiktar.ValueChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblKaynakStokBilgi
            // 
            this.lblKaynakStokBilgi.AutoSize = false;
            this.lblKaynakStokBilgi.Dock = DockStyle.Bottom;
            this.lblKaynakStokBilgi.ForeColor = Color.DimGray;
            this.lblKaynakStokBilgi.Location = new Point(8, 166);
            this.lblKaynakStokBilgi.Name = "lblKaynakStokBilgi";
            this.lblKaynakStokBilgi.Size = new Size(375, 26);
            this.lblKaynakStokBilgi.TabIndex = 1;
            this.lblKaynakStokBilgi.Text = "";
            this.lblKaynakStokBilgi.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // grpGorevDetay
            // 
            this.grpGorevDetay.Controls.Add(this.tlpGorevDetay);
            this.grpGorevDetay.Dock = DockStyle.Top;
            this.grpGorevDetay.Location = new Point(12, 212);
            this.grpGorevDetay.Name = "grpGorevDetay";
            this.grpGorevDetay.Padding = new Padding(8);
            this.grpGorevDetay.Size = new Size(391, 225);
            this.grpGorevDetay.TabIndex = 1;
            this.grpGorevDetay.TabStop = false;
            this.grpGorevDetay.Text = "Görev Detayları";

            // 
            // tlpGorevDetay
            // 
            this.tlpGorevDetay.ColumnCount = 2;
            this.tlpGorevDetay.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            this.tlpGorevDetay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpGorevDetay.Controls.Add(this.lblGorevTarihi, 0, 0);
            this.tlpGorevDetay.Controls.Add(this.dtpGorevTarihi, 1, 0);
            this.tlpGorevDetay.Controls.Add(this.lblOncelik, 0, 1);
            this.tlpGorevDetay.Controls.Add(this.cmbOncelik, 1, 1);
            this.tlpGorevDetay.Controls.Add(this.lblGorevDurum, 0, 2);
            this.tlpGorevDetay.Controls.Add(this.cmbGorevDurum, 1, 2);
            this.tlpGorevDetay.Controls.Add(this.lblNotlar, 0, 3);
            this.tlpGorevDetay.Controls.Add(this.txtNotlar, 1, 3);
            this.tlpGorevDetay.Dock = DockStyle.Fill;
            this.tlpGorevDetay.Location = new Point(8, 24);
            this.tlpGorevDetay.Name = "tlpGorevDetay";
            this.tlpGorevDetay.RowCount = 4;
            this.tlpGorevDetay.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpGorevDetay.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpGorevDetay.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpGorevDetay.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpGorevDetay.Size = new Size(375, 193);
            this.tlpGorevDetay.TabIndex = 0;

            // 
            // lblGorevTarihi
            // 
            this.lblGorevTarihi.Anchor = AnchorStyles.Left;
            this.lblGorevTarihi.AutoSize = true;
            this.lblGorevTarihi.Location = new Point(3, 7);
            this.lblGorevTarihi.Name = "lblGorevTarihi";
            this.lblGorevTarihi.Size = new Size(83, 17);
            this.lblGorevTarihi.TabIndex = 0;
            this.lblGorevTarihi.Text = "Görev Ta&rihi:";

            // 
            // dtpGorevTarihi
            // 
            this.dtpGorevTarihi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.dtpGorevTarihi.Format = DateTimePickerFormat.Short;
            this.dtpGorevTarihi.Location = new Point(115, 3);
            this.dtpGorevTarihi.Margin = new Padding(3, 3, 20, 3);
            this.dtpGorevTarihi.Name = "dtpGorevTarihi";
            this.dtpGorevTarihi.Size = new Size(240, 25);
            this.dtpGorevTarihi.TabIndex = 1;
            this.dtpGorevTarihi.ValueChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblOncelik
            // 
            this.lblOncelik.Anchor = AnchorStyles.Left;
            this.lblOncelik.AutoSize = true;
            this.lblOncelik.Location = new Point(3, 39);
            this.lblOncelik.Name = "lblOncelik";
            this.lblOncelik.Size = new Size(56, 17);
            this.lblOncelik.TabIndex = 2;
            this.lblOncelik.Text = "Ö&ncelik:";

            // 
            // cmbOncelik
            // 
            this.cmbOncelik.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbOncelik.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbOncelik.FormattingEnabled = true;
            this.cmbOncelik.Items.AddRange(new object[]
            {
                "Kritik",
                "Yüksek",
                "Normal"
            });
            this.cmbOncelik.Location = new Point(115, 35);
            this.cmbOncelik.Margin = new Padding(3, 3, 20, 3);
            this.cmbOncelik.Name = "cmbOncelik";
            this.cmbOncelik.Size = new Size(240, 25);
            this.cmbOncelik.TabIndex = 3;
            this.cmbOncelik.SelectedIndexChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblGorevDurum
            // 
            this.lblGorevDurum.Anchor = AnchorStyles.Left;
            this.lblGorevDurum.AutoSize = true;
            this.lblGorevDurum.Location = new Point(3, 71);
            this.lblGorevDurum.Name = "lblGorevDurum";
            this.lblGorevDurum.Size = new Size(49, 17);
            this.lblGorevDurum.TabIndex = 4;
            this.lblGorevDurum.Text = "&Durum:";

            // 
            // cmbGorevDurum
            // 
            this.cmbGorevDurum.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbGorevDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbGorevDurum.FormattingEnabled = true;
            this.cmbGorevDurum.Items.AddRange(new object[]
            {
                "Görevde",
                "Yolda",
                "Tamamlandı",
                "İptal"
            });
            this.cmbGorevDurum.Location = new Point(115, 67);
            this.cmbGorevDurum.Margin = new Padding(3, 3, 20, 3);
            this.cmbGorevDurum.Name = "cmbGorevDurum";
            this.cmbGorevDurum.Size = new Size(240, 25);
            this.cmbGorevDurum.TabIndex = 5;
            this.toolTip1.SetToolTip(this.cmbGorevDurum, "Durum değişikliği ekibin müsaitlik bilgisini otomatik günceller.");
            this.cmbGorevDurum.SelectedIndexChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblNotlar
            // 
            this.lblNotlar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Location = new Point(3, 102);
            this.lblNotlar.Margin = new Padding(3, 6, 3, 0);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new Size(47, 17);
            this.lblNotlar.TabIndex = 6;
            this.lblNotlar.Text = "Notlar:";

            // 
            // txtNotlar
            // 
            this.txtNotlar.Dock = DockStyle.Fill;
            this.txtNotlar.Location = new Point(115, 99);
            this.txtNotlar.Margin = new Padding(3, 3, 20, 3);
            this.txtNotlar.MaxLength = 250;
            this.txtNotlar.Multiline = true;
            this.txtNotlar.Name = "txtNotlar";
            this.txtNotlar.PlaceholderText = "Saha görevlendirme talimatı...";
            this.txtNotlar.ScrollBars = ScrollBars.Vertical;
            this.txtNotlar.Size = new Size(240, 91);
            this.txtNotlar.TabIndex = 7;
            this.txtNotlar.TextChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblIpucu
            // 
            this.lblIpucu.AutoSize = false;
            this.lblIpucu.Dock = DockStyle.Top;
            this.lblIpucu.ForeColor = Color.DimGray;
            this.lblIpucu.Location = new Point(12, 437);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Padding = new Padding(2, 6, 2, 2);
            this.lblIpucu.Size = new Size(391, 38);
            this.lblIpucu.TabIndex = 2;
            this.lblIpucu.Text = "Yeni görevlendirme için olay ve ekip seçin.";

            // 
            // flpButonlar
            // 
            this.flpButonlar.Controls.Add(this.btnEkle);
            this.flpButonlar.Controls.Add(this.btnGuncelle);
            this.flpButonlar.Controls.Add(this.btnSil);
            this.flpButonlar.Controls.Add(this.btnTemizle);
            this.flpButonlar.Controls.Add(this.btnCsv);
            this.flpButonlar.Controls.Add(this.btnKapat);
            this.flpButonlar.Dock = DockStyle.Top;
            this.flpButonlar.FlowDirection = FlowDirection.LeftToRight;
            this.flpButonlar.Location = new Point(12, 475);
            this.flpButonlar.Name = "flpButonlar";
            this.flpButonlar.Padding = new Padding(0, 4, 0, 0);
            this.flpButonlar.Size = new Size(391, 86);
            this.flpButonlar.TabIndex = 3;
            this.flpButonlar.WrapContents = true;

            // 
            // btnEkle
            // 
            this.btnEkle.Location = new Point(3, 7);
            this.btnEkle.Margin = new Padding(3, 3, 6, 4);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new Size(90, 32);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "&Ekle";
            this.toolTip1.SetToolTip(this.btnEkle, "Yeni görevlendirme kaydı ekler (Enter).");
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new EventHandler(this.btnEkle_Click);

            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Enabled = false;
            this.btnGuncelle.Location = new Point(102, 7);
            this.btnGuncelle.Margin = new Padding(3, 3, 6, 4);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new Size(90, 32);
            this.btnGuncelle.TabIndex = 1;
            this.btnGuncelle.Text = "&Güncelle";
            this.toolTip1.SetToolTip(this.btnGuncelle, "Seçili görevlendirmeyi günceller ve stok farkını yansıtır.");
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new EventHandler(this.btnGuncelle_Click);

            // 
            // btnSil
            // 
            this.btnSil.Enabled = false;
            this.btnSil.Location = new Point(201, 7);
            this.btnSil.Margin = new Padding(3, 3, 6, 4);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new Size(90, 32);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "&Sil";
            this.toolTip1.SetToolTip(this.btnSil, "Seçili görevlendirmeyi siler ve verilen kaynağı stoğa iade eder.");
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new EventHandler(this.btnSil_Click);

            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new Point(300, 7);
            this.btnTemizle.Margin = new Padding(3, 3, 6, 4);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new Size(90, 32);
            this.btnTemizle.TabIndex = 3;
            this.btnTemizle.Text = "&Temizle";
            this.toolTip1.SetToolTip(this.btnTemizle, "Formu temizler ve tablo seçimini kaldırır.");
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new EventHandler(this.btnTemizle_Click);

            // 
            // btnCsv
            // 
            this.btnCsv.Location = new Point(102, 46);
            this.btnCsv.Margin = new Padding(3, 3, 6, 4);
            this.btnCsv.Name = "btnCsv";
            this.btnCsv.Size = new Size(108, 32);
            this.btnCsv.TabIndex = 4;
            this.btnCsv.Text = "CSV &Aktar...";
            this.toolTip1.SetToolTip(this.btnCsv, "Ekranda görünen (aranmış/filtrelenmiş) görevlendirmeleri CSV olarak dışa aktarır.");
            this.btnCsv.UseVisualStyleBackColor = true;
            this.btnCsv.Click += new EventHandler(this.btnCsv_Click);

            // 
            // btnKapat
            // 
            this.btnKapat.Location = new Point(219, 46);
            this.btnKapat.Margin = new Padding(3, 3, 6, 4);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(90, 32);
            this.btnKapat.TabIndex = 5;
            this.btnKapat.Text = "&Kapat";
            this.toolTip1.SetToolTip(this.btnKapat, "Pencereyi kapatır (Esc).");
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new EventHandler(this.btnKapat_Click);

            // 
            // pnlForm
            // 
            this.pnlForm.AutoScroll = true;
            this.pnlForm.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlForm.Controls.Add(this.flpButonlar);
            this.pnlForm.Controls.Add(this.lblIpucu);
            this.pnlForm.Controls.Add(this.grpGorevDetay);
            this.pnlForm.Controls.Add(this.grpAtama);
            this.pnlForm.Dock = DockStyle.Left;
            this.pnlForm.Location = new Point(0, 0);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Padding = new Padding(12);
            this.pnlForm.Size = new Size(415, 636);
            this.pnlForm.TabIndex = 0;

            // 
            // pnlFiltre
            // 
            this.pnlFiltre.Controls.Add(this.txtAra);
            this.pnlFiltre.Controls.Add(this.cmbFiltreDurum);
            this.pnlFiltre.Controls.Add(this.cmbFiltreOncelik);
            this.pnlFiltre.Dock = DockStyle.Top;
            this.pnlFiltre.Location = new Point(12, 12);
            this.pnlFiltre.Name = "pnlFiltre";
            this.pnlFiltre.Size = new Size(741, 42);
            this.pnlFiltre.TabIndex = 0;

            // 
            // txtAra
            // 
            this.txtAra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtAra.Location = new Point(0, 6);
            this.txtAra.Name = "txtAra";
            this.txtAra.PlaceholderText = "Olay, ekip veya kaynak ara (İ, Ş, Ç büyük)...";
            this.txtAra.Size = new Size(421, 25);
            this.txtAra.TabIndex = 0;
            this.toolTip1.SetToolTip(this.txtAra, "Olay kodu, il, ekip veya kaynak adına göre anlık arama yapın.");
            this.txtAra.TextChanged += new EventHandler(this.txtAra_TextChanged);

            // 
            // cmbFiltreDurum
            // 
            this.cmbFiltreDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbFiltreDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltreDurum.FormattingEnabled = true;
            this.cmbFiltreDurum.Items.AddRange(new object[]
            {
                "Tümü",
                "Görevde",
                "Yolda",
                "Tamamlandı",
                "İptal"
            });
            this.cmbFiltreDurum.Location = new Point(431, 6);
            this.cmbFiltreDurum.Name = "cmbFiltreDurum";
            this.cmbFiltreDurum.Size = new Size(150, 25);
            this.cmbFiltreDurum.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cmbFiltreDurum, "Görev durumuna göre filtreleyin.");
            this.cmbFiltreDurum.SelectedIndexChanged += new EventHandler(this.Filtre_SelectedIndexChanged);

            // 
            // cmbFiltreOncelik
            // 
            this.cmbFiltreOncelik.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbFiltreOncelik.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltreOncelik.FormattingEnabled = true;
            this.cmbFiltreOncelik.Items.AddRange(new object[]
            {
                "Tümü",
                "Kritik",
                "Yüksek",
                "Normal"
            });
            this.cmbFiltreOncelik.Location = new Point(591, 6);
            this.cmbFiltreOncelik.Name = "cmbFiltreOncelik";
            this.cmbFiltreOncelik.Size = new Size(150, 25);
            this.cmbFiltreOncelik.TabIndex = 2;
            this.toolTip1.SetToolTip(this.cmbFiltreOncelik, "Öncelik derecesine göre filtreleyin.");
            this.cmbFiltreOncelik.SelectedIndexChanged += new EventHandler(this.Filtre_SelectedIndexChanged);

            // 
            // dgvGorevlendirmeler
            // 
            this.dgvGorevlendirmeler.AllowUserToAddRows = false;
            this.dgvGorevlendirmeler.AllowUserToDeleteRows = false;
            alternatingStyle.BackColor = Color.FromArgb(248, 250, 252);
            this.dgvGorevlendirmeler.AlternatingRowsDefaultCellStyle = alternatingStyle;
            this.dgvGorevlendirmeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGorevlendirmeler.BackgroundColor = Color.White;
            this.dgvGorevlendirmeler.BorderStyle = BorderStyle.FixedSingle;
            this.dgvGorevlendirmeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGorevlendirmeler.Dock = DockStyle.Fill;
            this.dgvGorevlendirmeler.Location = new Point(12, 54);
            this.dgvGorevlendirmeler.MultiSelect = false;
            this.dgvGorevlendirmeler.Name = "dgvGorevlendirmeler";
            this.dgvGorevlendirmeler.ReadOnly = true;
            this.dgvGorevlendirmeler.RowHeadersVisible = false;
            this.dgvGorevlendirmeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvGorevlendirmeler.Size = new Size(741, 570);
            this.dgvGorevlendirmeler.TabIndex = 1;
            this.dgvGorevlendirmeler.SelectionChanged += new EventHandler(this.dgvGorevlendirmeler_SelectionChanged);

            // 
            // pnlListe
            // 
            this.pnlListe.Controls.Add(this.dgvGorevlendirmeler);
            this.pnlListe.Controls.Add(this.pnlFiltre);
            this.pnlListe.Dock = DockStyle.Fill;
            this.pnlListe.Location = new Point(415, 0);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Padding = new Padding(12);
            this.pnlListe.Size = new Size(765, 636);
            this.pnlListe.TabIndex = 1;

            // 
            // stsDurum
            // 
            this.stsDurum.Dock = DockStyle.Bottom;
            this.stsDurum.Items.AddRange(new ToolStripItem[]
            {
                this.lblDurum,
                this.lblSayi
            });
            this.stsDurum.Location = new Point(0, 636);
            this.stsDurum.Name = "stsDurum";
            this.stsDurum.Size = new Size(1180, 24);
            this.stsDurum.TabIndex = 2;

            // 
            // lblDurum
            // 
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new Size(1090, 19);
            this.lblDurum.Spring = true;
            this.lblDurum.Text = "Hazır";
            this.lblDurum.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblSayi
            // 
            this.lblSayi.BorderSides = ToolStripStatusLabelBorderSides.Left;
            this.lblSayi.Name = "lblSayi";
            this.lblSayi.Size = new Size(75, 19);
            this.lblSayi.Text = "0 kayıt";

            // 
            // FrmGorevlendirmeler
            // Dock Z-sırası: Fill (pnlListe) -> Left (pnlForm) -> Bottom (stsDurum)
            // 
            this.AcceptButton = this.btnEkle;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new Size(1180, 660);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.stsDurum);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.MinimumSize = new Size(980, 560);
            this.Name = "FrmGorevlendirmeler";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Saha Görevlendirmeleri";
            this.FormClosing += new FormClosingEventHandler(this.FrmGorevlendirmeler_FormClosing);
            this.Load += new EventHandler(this.FrmGorevlendirmeler_Load);

            this.pnlForm.ResumeLayout(false);
            this.grpAtama.ResumeLayout(false);
            this.tlpAtama.ResumeLayout(false);
            this.tlpAtama.PerformLayout();
            ((ISupportInitialize)(this.nudVerilenMiktar)).EndInit();
            this.grpGorevDetay.ResumeLayout(false);
            this.tlpGorevDetay.ResumeLayout(false);
            this.tlpGorevDetay.PerformLayout();
            this.flpButonlar.ResumeLayout(false);
            this.pnlListe.ResumeLayout(false);
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            ((ISupportInitialize)(this.dgvGorevlendirmeler)).EndInit();
            this.stsDurum.ResumeLayout(false);
            this.stsDurum.PerformLayout();
            ((ISupportInitialize)(this.errDogrulama)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel pnlForm;
        private GroupBox grpAtama;
        private TableLayoutPanel tlpAtama;
        private Label lblOlay;
        private ComboBox cmbOlay;
        private Label lblEkip;
        private ComboBox cmbEkip;
        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private Label lblVerilenMiktar;
        private NumericUpDown nudVerilenMiktar;
        private Label lblKaynakStokBilgi;

        private GroupBox grpGorevDetay;
        private TableLayoutPanel tlpGorevDetay;
        private Label lblGorevTarihi;
        private DateTimePicker dtpGorevTarihi;
        private Label lblOncelik;
        private ComboBox cmbOncelik;
        private Label lblGorevDurum;
        private ComboBox cmbGorevDurum;
        private Label lblNotlar;
        private TextBox txtNotlar;

        private Label lblIpucu;
        private FlowLayoutPanel flpButonlar;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Button btnCsv;
        private Button btnKapat;

        private Panel pnlListe;
        private Panel pnlFiltre;
        private TextBox txtAra;
        private ComboBox cmbFiltreDurum;
        private ComboBox cmbFiltreOncelik;
        private DataGridView dgvGorevlendirmeler;

        private StatusStrip stsDurum;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblSayi;

        private ErrorProvider errDogrulama;
        private ToolTip toolTip1;
    }
}
