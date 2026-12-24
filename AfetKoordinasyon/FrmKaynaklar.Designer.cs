using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    partial class FrmKaynaklar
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
            this.grpKaynakKimlik = new GroupBox();
            this.tlpKaynakKimlik = new TableLayoutPanel();
            this.lblKaynakKodu = new Label();
            this.txtKaynakKodu = new TextBox();
            this.lblKaynakAdi = new Label();
            this.txtKaynakAdi = new TextBox();
            this.lblKategori = new Label();
            this.cmbKategori = new ComboBox();
            this.lblDepoKonumu = new Label();
            this.txtDepoKonumu = new TextBox();

            this.grpStokBilgi = new GroupBox();
            this.tlpStokBilgi = new TableLayoutPanel();
            this.lblMiktar = new Label();
            this.nudMiktar = new NumericUpDown();
            this.lblBirim = new Label();
            this.cmbBirim = new ComboBox();
            this.lblKritikEsik = new Label();
            this.nudKritikEsik = new NumericUpDown();
            this.lblBirimMaliyet = new Label();
            this.nudBirimMaliyet = new NumericUpDown();
            this.lblSonGuncelleme = new Label();
            this.dtpSonGuncelleme = new DateTimePicker();
            this.lblStokUyari = new Label();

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
            this.cmbFiltreKategori = new ComboBox();
            this.chkSadeceKritik = new CheckBox();
            this.dgvKaynaklar = new DataGridView();

            this.stsDurum = new StatusStrip();
            this.lblDurum = new ToolStripStatusLabel();
            this.lblToplamDeger = new ToolStripStatusLabel();
            this.lblSayi = new ToolStripStatusLabel();

            this.errDogrulama = new ErrorProvider(this.components);
            this.toolTip1 = new ToolTip(this.components);

            this.pnlForm.SuspendLayout();
            this.grpKaynakKimlik.SuspendLayout();
            this.tlpKaynakKimlik.SuspendLayout();
            this.grpStokBilgi.SuspendLayout();
            this.tlpStokBilgi.SuspendLayout();
            ((ISupportInitialize)(this.nudMiktar)).BeginInit();
            ((ISupportInitialize)(this.nudKritikEsik)).BeginInit();
            ((ISupportInitialize)(this.nudBirimMaliyet)).BeginInit();
            this.flpButonlar.SuspendLayout();
            this.pnlListe.SuspendLayout();
            this.pnlFiltre.SuspendLayout();
            ((ISupportInitialize)(this.dgvKaynaklar)).BeginInit();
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
            // grpKaynakKimlik
            // 
            this.grpKaynakKimlik.Controls.Add(this.tlpKaynakKimlik);
            this.grpKaynakKimlik.Dock = DockStyle.Top;
            this.grpKaynakKimlik.Location = new Point(12, 12);
            this.grpKaynakKimlik.Name = "grpKaynakKimlik";
            this.grpKaynakKimlik.Padding = new Padding(8);
            this.grpKaynakKimlik.Size = new Size(376, 175);
            this.grpKaynakKimlik.TabIndex = 0;
            this.grpKaynakKimlik.TabStop = false;
            this.grpKaynakKimlik.Text = "Kaynak Kimliği ve Depo";

            // 
            // tlpKaynakKimlik
            // 
            this.tlpKaynakKimlik.ColumnCount = 2;
            this.tlpKaynakKimlik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            this.tlpKaynakKimlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpKaynakKimlik.Controls.Add(this.lblKaynakKodu, 0, 0);
            this.tlpKaynakKimlik.Controls.Add(this.txtKaynakKodu, 1, 0);
            this.tlpKaynakKimlik.Controls.Add(this.lblKaynakAdi, 0, 1);
            this.tlpKaynakKimlik.Controls.Add(this.txtKaynakAdi, 1, 1);
            this.tlpKaynakKimlik.Controls.Add(this.lblKategori, 0, 2);
            this.tlpKaynakKimlik.Controls.Add(this.cmbKategori, 1, 2);
            this.tlpKaynakKimlik.Controls.Add(this.lblDepoKonumu, 0, 3);
            this.tlpKaynakKimlik.Controls.Add(this.txtDepoKonumu, 1, 3);
            this.tlpKaynakKimlik.Dock = DockStyle.Fill;
            this.tlpKaynakKimlik.Location = new Point(8, 24);
            this.tlpKaynakKimlik.Name = "tlpKaynakKimlik";
            this.tlpKaynakKimlik.RowCount = 4;
            this.tlpKaynakKimlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpKaynakKimlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpKaynakKimlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpKaynakKimlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpKaynakKimlik.Size = new Size(360, 143);
            this.tlpKaynakKimlik.TabIndex = 0;

            // 
            // lblKaynakKodu
            // 
            this.lblKaynakKodu.Anchor = AnchorStyles.Left;
            this.lblKaynakKodu.AutoSize = true;
            this.lblKaynakKodu.Location = new Point(3, 7);
            this.lblKaynakKodu.Name = "lblKaynakKodu";
            this.lblKaynakKodu.Size = new Size(88, 17);
            this.lblKaynakKodu.TabIndex = 0;
            this.lblKaynakKodu.Text = "Kaynak &Kodu:";

            // 
            // txtKaynakKodu
            // 
            this.txtKaynakKodu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtKaynakKodu.CharacterCasing = CharacterCasing.Upper;
            this.txtKaynakKodu.Location = new Point(115, 3);
            this.txtKaynakKodu.Margin = new Padding(3, 3, 20, 3);
            this.txtKaynakKodu.MaxLength = 15;
            this.txtKaynakKodu.Name = "txtKaynakKodu";
            this.txtKaynakKodu.PlaceholderText = "ör. KYN-009";
            this.txtKaynakKodu.Size = new Size(225, 25);
            this.txtKaynakKodu.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtKaynakKodu, "Benzersiz kaynak kodu girin (ör. KYN-009).");
            this.txtKaynakKodu.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtKaynakKodu.Leave += new EventHandler(this.txtKaynakKodu_Leave);

            // 
            // lblKaynakAdi
            // 
            this.lblKaynakAdi.Anchor = AnchorStyles.Left;
            this.lblKaynakAdi.AutoSize = true;
            this.lblKaynakAdi.Location = new Point(3, 39);
            this.lblKaynakAdi.Name = "lblKaynakAdi";
            this.lblKaynakAdi.Size = new Size(79, 17);
            this.lblKaynakAdi.TabIndex = 2;
            this.lblKaynakAdi.Text = "Kaynak &Adı:";

            // 
            // txtKaynakAdi
            // 
            this.txtKaynakAdi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtKaynakAdi.Location = new Point(115, 35);
            this.txtKaynakAdi.Margin = new Padding(3, 3, 20, 3);
            this.txtKaynakAdi.MaxLength = 80;
            this.txtKaynakAdi.Name = "txtKaynakAdi";
            this.txtKaynakAdi.PlaceholderText = "ör. Aile Tipi Afet Çadırı";
            this.txtKaynakAdi.Size = new Size(225, 25);
            this.txtKaynakAdi.TabIndex = 3;
            this.toolTip1.SetToolTip(this.txtKaynakAdi, "Acil yardım kaynağının adını girin.");
            this.txtKaynakAdi.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtKaynakAdi.Leave += new EventHandler(this.txtKaynakAdi_Leave);

            // 
            // lblKategori
            // 
            this.lblKategori.Anchor = AnchorStyles.Left;
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new Point(3, 71);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new Size(63, 17);
            this.lblKategori.TabIndex = 4;
            this.lblKategori.Text = "Ka&tegori:";

            // 
            // cmbKategori
            // 
            this.cmbKategori.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Items.AddRange(new object[]
            {
                "Barınma",
                "Gıda ve Su",
                "Sağlık / İlaç",
                "Arama Kurtarma Ekipmanı",
                "Enerji / Isınma",
                "Araç / Yakıt"
            });
            this.cmbKategori.Location = new Point(115, 67);
            this.cmbKategori.Margin = new Padding(3, 3, 20, 3);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new Size(225, 25);
            this.cmbKategori.TabIndex = 5;
            this.toolTip1.SetToolTip(this.cmbKategori, "Kaynağın dahil olduğu kategoriyi seçin.");
            this.cmbKategori.SelectedIndexChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblDepoKonumu
            // 
            this.lblDepoKonumu.Anchor = AnchorStyles.Left;
            this.lblDepoKonumu.AutoSize = true;
            this.lblDepoKonumu.Location = new Point(3, 103);
            this.lblDepoKonumu.Name = "lblDepoKonumu";
            this.lblDepoKonumu.Size = new Size(96, 17);
            this.lblDepoKonumu.TabIndex = 6;
            this.lblDepoKonumu.Text = "&Depo Konumu:";

            // 
            // txtDepoKonumu
            // 
            this.txtDepoKonumu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtDepoKonumu.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txtDepoKonumu.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txtDepoKonumu.Location = new Point(115, 99);
            this.txtDepoKonumu.Margin = new Padding(3, 3, 20, 3);
            this.txtDepoKonumu.MaxLength = 60;
            this.txtDepoKonumu.Name = "txtDepoKonumu";
            this.txtDepoKonumu.PlaceholderText = "ör. İzmir Bölge Deposu";
            this.txtDepoKonumu.Size = new Size(225, 25);
            this.txtDepoKonumu.TabIndex = 7;
            this.toolTip1.SetToolTip(this.txtDepoKonumu, "Kaynağın bulunduğu bölge deposunu yazın (otomatik tamamlama destekli).");
            this.txtDepoKonumu.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtDepoKonumu.Leave += new EventHandler(this.txtDepoKonumu_Leave);

            // 
            // grpStokBilgi
            // 
            this.grpStokBilgi.Controls.Add(this.tlpStokBilgi);
            this.grpStokBilgi.Controls.Add(this.lblStokUyari);
            this.grpStokBilgi.Dock = DockStyle.Top;
            this.grpStokBilgi.Location = new Point(12, 187);
            this.grpStokBilgi.Name = "grpStokBilgi";
            this.grpStokBilgi.Padding = new Padding(8);
            this.grpStokBilgi.Size = new Size(376, 236);
            this.grpStokBilgi.TabIndex = 1;
            this.grpStokBilgi.TabStop = false;
            this.grpStokBilgi.Text = "Stok, Kritik Eşik ve Maliyet";

            // 
            // tlpStokBilgi
            // 
            this.tlpStokBilgi.ColumnCount = 2;
            this.tlpStokBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            this.tlpStokBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpStokBilgi.Controls.Add(this.lblMiktar, 0, 0);
            this.tlpStokBilgi.Controls.Add(this.nudMiktar, 1, 0);
            this.tlpStokBilgi.Controls.Add(this.lblBirim, 0, 1);
            this.tlpStokBilgi.Controls.Add(this.cmbBirim, 1, 1);
            this.tlpStokBilgi.Controls.Add(this.lblKritikEsik, 0, 2);
            this.tlpStokBilgi.Controls.Add(this.nudKritikEsik, 1, 2);
            this.tlpStokBilgi.Controls.Add(this.lblBirimMaliyet, 0, 3);
            this.tlpStokBilgi.Controls.Add(this.nudBirimMaliyet, 1, 3);
            this.tlpStokBilgi.Controls.Add(this.lblSonGuncelleme, 0, 4);
            this.tlpStokBilgi.Controls.Add(this.dtpSonGuncelleme, 1, 4);
            this.tlpStokBilgi.Dock = DockStyle.Top;
            this.tlpStokBilgi.Location = new Point(8, 24);
            this.tlpStokBilgi.Name = "tlpStokBilgi";
            this.tlpStokBilgi.RowCount = 5;
            this.tlpStokBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpStokBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpStokBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpStokBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpStokBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpStokBilgi.Size = new Size(360, 165);
            this.tlpStokBilgi.TabIndex = 0;

            // 
            // lblMiktar
            // 
            this.lblMiktar.Anchor = AnchorStyles.Left;
            this.lblMiktar.AutoSize = true;
            this.lblMiktar.Location = new Point(3, 7);
            this.lblMiktar.Name = "lblMiktar";
            this.lblMiktar.Size = new Size(80, 17);
            this.lblMiktar.TabIndex = 0;
            this.lblMiktar.Text = "&Stok Miktarı:";

            // 
            // nudMiktar
            // 
            this.nudMiktar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.nudMiktar.Location = new Point(115, 3);
            this.nudMiktar.Margin = new Padding(3, 3, 20, 3);
            this.nudMiktar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudMiktar.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudMiktar.Name = "nudMiktar";
            this.nudMiktar.Size = new Size(225, 25);
            this.nudMiktar.TabIndex = 1;
            this.nudMiktar.ThousandsSeparator = true;
            this.nudMiktar.Value = new decimal(new int[] { 50, 0, 0, 0 });
            this.toolTip1.SetToolTip(this.nudMiktar, "Mevcut stok miktarını girin.");
            this.nudMiktar.ValueChanged += new EventHandler(this.Stok_ValueChanged);

            // 
            // lblBirim
            // 
            this.lblBirim.Anchor = AnchorStyles.Left;
            this.lblBirim.AutoSize = true;
            this.lblBirim.Location = new Point(3, 39);
            this.lblBirim.Name = "lblBirim";
            this.lblBirim.Size = new Size(41, 17);
            this.lblBirim.TabIndex = 2;
            this.lblBirim.Text = "&Birim:";

            // 
            // cmbBirim
            // 
            this.cmbBirim.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbBirim.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBirim.FormattingEnabled = true;
            this.cmbBirim.Items.AddRange(new object[]
            {
                "Adet",
                "Koli",
                "Set",
                "Litre",
                "Kg",
                "Kutu"
            });
            this.cmbBirim.Location = new Point(115, 35);
            this.cmbBirim.Margin = new Padding(3, 3, 20, 3);
            this.cmbBirim.Name = "cmbBirim";
            this.cmbBirim.Size = new Size(225, 25);
            this.cmbBirim.TabIndex = 3;
            this.toolTip1.SetToolTip(this.cmbBirim, "Ölçü birimini seçin.");
            this.cmbBirim.SelectedIndexChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblKritikEsik
            // 
            this.lblKritikEsik.Anchor = AnchorStyles.Left;
            this.lblKritikEsik.AutoSize = true;
            this.lblKritikEsik.Location = new Point(3, 71);
            this.lblKritikEsik.Name = "lblKritikEsik";
            this.lblKritikEsik.Size = new Size(71, 17);
            this.lblKritikEsik.TabIndex = 4;
            this.lblKritikEsik.Text = "Kritik Eşik:";

            // 
            // nudKritikEsik
            // 
            this.nudKritikEsik.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.nudKritikEsik.Location = new Point(115, 67);
            this.nudKritikEsik.Margin = new Padding(3, 3, 20, 3);
            this.nudKritikEsik.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudKritikEsik.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudKritikEsik.Name = "nudKritikEsik";
            this.nudKritikEsik.Size = new Size(225, 25);
            this.nudKritikEsik.TabIndex = 5;
            this.nudKritikEsik.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.toolTip1.SetToolTip(this.nudKritikEsik, "Stok bu değerin altına düştüğünde kritik uyarı gösterilir.");
            this.nudKritikEsik.ValueChanged += new EventHandler(this.Stok_ValueChanged);

            // 
            // lblBirimMaliyet
            // 
            this.lblBirimMaliyet.Anchor = AnchorStyles.Left;
            this.lblBirimMaliyet.AutoSize = true;
            this.lblBirimMaliyet.Location = new Point(3, 103);
            this.lblBirimMaliyet.Name = "lblBirimMaliyet";
            this.lblBirimMaliyet.Size = new Size(101, 17);
            this.lblBirimMaliyet.TabIndex = 6;
            this.lblBirimMaliyet.Text = "Birim Maliyet:";

            // 
            // nudBirimMaliyet
            // 
            this.nudBirimMaliyet.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.nudBirimMaliyet.DecimalPlaces = 2;
            this.nudBirimMaliyet.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudBirimMaliyet.Location = new Point(115, 99);
            this.nudBirimMaliyet.Margin = new Padding(3, 3, 20, 3);
            this.nudBirimMaliyet.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudBirimMaliyet.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudBirimMaliyet.Name = "nudBirimMaliyet";
            this.nudBirimMaliyet.Size = new Size(225, 25);
            this.nudBirimMaliyet.TabIndex = 7;
            this.nudBirimMaliyet.ThousandsSeparator = true;
            this.nudBirimMaliyet.Value = new decimal(new int[] { 100, 0, 0, 0 });
            this.toolTip1.SetToolTip(this.nudBirimMaliyet, "Birim maliyeti TL cinsinden girin.");
            this.nudBirimMaliyet.ValueChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblSonGuncelleme
            // 
            this.lblSonGuncelleme.Anchor = AnchorStyles.Left;
            this.lblSonGuncelleme.AutoSize = true;
            this.lblSonGuncelleme.Location = new Point(3, 135);
            this.lblSonGuncelleme.Name = "lblSonGuncelleme";
            this.lblSonGuncelleme.Size = new Size(92, 17);
            this.lblSonGuncelleme.TabIndex = 8;
            this.lblSonGuncelleme.Text = "Güncelleme:";

            // 
            // dtpSonGuncelleme
            // 
            this.dtpSonGuncelleme.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.dtpSonGuncelleme.Format = DateTimePickerFormat.Short;
            this.dtpSonGuncelleme.Location = new Point(115, 131);
            this.dtpSonGuncelleme.Margin = new Padding(3, 3, 20, 3);
            this.dtpSonGuncelleme.Name = "dtpSonGuncelleme";
            this.dtpSonGuncelleme.Size = new Size(225, 25);
            this.dtpSonGuncelleme.TabIndex = 9;
            this.dtpSonGuncelleme.ValueChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblStokUyari
            // 
            this.lblStokUyari.AutoSize = false;
            this.lblStokUyari.Dock = DockStyle.Bottom;
            this.lblStokUyari.ForeColor = Color.SaddleBrown;
            this.lblStokUyari.Location = new Point(8, 196);
            this.lblStokUyari.Name = "lblStokUyari";
            this.lblStokUyari.Size = new Size(360, 28);
            this.lblStokUyari.TabIndex = 1;
            this.lblStokUyari.Text = "";
            this.lblStokUyari.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblIpucu
            // 
            this.lblIpucu.AutoSize = false;
            this.lblIpucu.Dock = DockStyle.Top;
            this.lblIpucu.ForeColor = Color.DimGray;
            this.lblIpucu.Location = new Point(12, 419);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Padding = new Padding(2, 6, 2, 2);
            this.lblIpucu.Size = new Size(376, 38);
            this.lblIpucu.TabIndex = 2;
            this.lblIpucu.Text = "Yeni kaynak eklemek için zorunlu alanları doldurun.";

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
            this.flpButonlar.Location = new Point(12, 457);
            this.flpButonlar.Name = "flpButonlar";
            this.flpButonlar.Padding = new Padding(0, 4, 0, 0);
            this.flpButonlar.Size = new Size(376, 86);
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
            this.toolTip1.SetToolTip(this.btnEkle, "Yeni yardım kaynağı kaydı ekler (Enter).");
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
            this.toolTip1.SetToolTip(this.btnGuncelle, "Seçili kaynağı günceller.");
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
            this.toolTip1.SetToolTip(this.btnSil, "Seçili kaynağı onay alarak siler.");
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new EventHandler(this.btnSil_Click);

            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new Point(3, 46);
            this.btnTemizle.Margin = new Padding(3, 3, 6, 4);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new Size(90, 32);
            this.btnTemizle.TabIndex = 3;
            this.btnTemizle.Text = "&Temizle";
            this.toolTip1.SetToolTip(this.btnTemizle, "Formu temizler ve seçimi kaldırır.");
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
            this.toolTip1.SetToolTip(this.btnCsv, "Ekranda görünen (aranmış/filtrelenmiş) kaynakları CSV olarak dışa aktarır.");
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
            this.pnlForm.Controls.Add(this.grpStokBilgi);
            this.pnlForm.Controls.Add(this.grpKaynakKimlik);
            this.pnlForm.Dock = DockStyle.Left;
            this.pnlForm.Location = new Point(0, 0);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Padding = new Padding(12);
            this.pnlForm.Size = new Size(400, 626);
            this.pnlForm.TabIndex = 0;

            // 
            // pnlFiltre
            // 
            this.pnlFiltre.Controls.Add(this.txtAra);
            this.pnlFiltre.Controls.Add(this.cmbFiltreKategori);
            this.pnlFiltre.Controls.Add(this.chkSadeceKritik);
            this.pnlFiltre.Dock = DockStyle.Top;
            this.pnlFiltre.Location = new Point(12, 12);
            this.pnlFiltre.Name = "pnlFiltre";
            this.pnlFiltre.Size = new Size(736, 42);
            this.pnlFiltre.TabIndex = 0;

            // 
            // txtAra
            // 
            this.txtAra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtAra.Location = new Point(0, 6);
            this.txtAra.Name = "txtAra";
            this.txtAra.PlaceholderText = "Kod, kaynak adı veya depo ara (İ, Ş, Ç büyük)...";
            this.txtAra.Size = new Size(410, 25);
            this.txtAra.TabIndex = 0;
            this.toolTip1.SetToolTip(this.txtAra, "Kaynak kodu, adı veya depo konumuna göre anlık arama yapın.");
            this.txtAra.TextChanged += new EventHandler(this.txtAra_TextChanged);

            // 
            // cmbFiltreKategori
            // 
            this.cmbFiltreKategori.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbFiltreKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltreKategori.FormattingEnabled = true;
            this.cmbFiltreKategori.Items.AddRange(new object[]
            {
                "Tümü",
                "Barınma",
                "Gıda ve Su",
                "Sağlık / İlaç",
                "Arama Kurtarma Ekipmanı",
                "Enerji / Isınma",
                "Araç / Yakıt"
            });
            this.cmbFiltreKategori.Location = new Point(420, 6);
            this.cmbFiltreKategori.Name = "cmbFiltreKategori";
            this.cmbFiltreKategori.Size = new Size(200, 25);
            this.cmbFiltreKategori.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cmbFiltreKategori, "Kategoriye göre filtreleyin.");
            this.cmbFiltreKategori.SelectedIndexChanged += new EventHandler(this.Filtre_Degisti);

            // 
            // chkSadeceKritik
            // 
            this.chkSadeceKritik.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.chkSadeceKritik.AutoSize = true;
            this.chkSadeceKritik.Location = new Point(630, 8);
            this.chkSadeceKritik.Name = "chkSadeceKritik";
            this.chkSadeceKritik.Size = new Size(92, 21);
            this.chkSadeceKritik.TabIndex = 2;
            this.chkSadeceKritik.Text = "Kritik stok";
            this.toolTip1.SetToolTip(this.chkSadeceKritik, "Yalnızca kritik eşik altındaki kaynakları göster.");
            this.chkSadeceKritik.UseVisualStyleBackColor = true;
            this.chkSadeceKritik.CheckedChanged += new EventHandler(this.Filtre_Degisti);

            // 
            // dgvKaynaklar
            // 
            this.dgvKaynaklar.AllowUserToAddRows = false;
            this.dgvKaynaklar.AllowUserToDeleteRows = false;
            alternatingStyle.BackColor = Color.FromArgb(248, 250, 252);
            this.dgvKaynaklar.AlternatingRowsDefaultCellStyle = alternatingStyle;
            this.dgvKaynaklar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKaynaklar.BackgroundColor = Color.White;
            this.dgvKaynaklar.BorderStyle = BorderStyle.FixedSingle;
            this.dgvKaynaklar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKaynaklar.Dock = DockStyle.Fill;
            this.dgvKaynaklar.Location = new Point(12, 54);
            this.dgvKaynaklar.MultiSelect = false;
            this.dgvKaynaklar.Name = "dgvKaynaklar";
            this.dgvKaynaklar.ReadOnly = true;
            this.dgvKaynaklar.RowHeadersVisible = false;
            this.dgvKaynaklar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvKaynaklar.Size = new Size(736, 560);
            this.dgvKaynaklar.TabIndex = 1;
            this.dgvKaynaklar.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgvKaynaklar_CellFormatting);
            this.dgvKaynaklar.SelectionChanged += new EventHandler(this.dgvKaynaklar_SelectionChanged);

            // 
            // pnlListe
            // 
            this.pnlListe.Controls.Add(this.dgvKaynaklar);
            this.pnlListe.Controls.Add(this.pnlFiltre);
            this.pnlListe.Dock = DockStyle.Fill;
            this.pnlListe.Location = new Point(400, 0);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Padding = new Padding(12);
            this.pnlListe.Size = new Size(760, 626);
            this.pnlListe.TabIndex = 1;

            // 
            // stsDurum
            // 
            this.stsDurum.Dock = DockStyle.Bottom;
            this.stsDurum.Items.AddRange(new ToolStripItem[]
            {
                this.lblDurum,
                this.lblToplamDeger,
                this.lblSayi
            });
            this.stsDurum.Location = new Point(0, 626);
            this.stsDurum.Name = "stsDurum";
            this.stsDurum.Size = new Size(1160, 24);
            this.stsDurum.TabIndex = 2;

            // 
            // lblDurum
            // 
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new Size(920, 19);
            this.lblDurum.Spring = true;
            this.lblDurum.Text = "Hazır";
            this.lblDurum.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblToplamDeger
            // 
            this.lblToplamDeger.BorderSides = ToolStripStatusLabelBorderSides.Left;
            this.lblToplamDeger.Name = "lblToplamDeger";
            this.lblToplamDeger.Size = new Size(150, 19);
            this.lblToplamDeger.Text = "Toplam Değer: 0,00 TL";

            // 
            // lblSayi
            // 
            this.lblSayi.BorderSides = ToolStripStatusLabelBorderSides.Left;
            this.lblSayi.Name = "lblSayi";
            this.lblSayi.Size = new Size(75, 19);
            this.lblSayi.Text = "0 kayıt";

            // 
            // FrmKaynaklar
            // Dock Z-sırası: Fill (pnlListe) -> Left (pnlForm) -> Bottom (stsDurum)
            // 
            this.AcceptButton = this.btnEkle;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new Size(1160, 650);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.stsDurum);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.MinimumSize = new Size(960, 560);
            this.Name = "FrmKaynaklar";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Acil Yardım Kaynakları ve Stok Yönetimi";
            this.FormClosing += new FormClosingEventHandler(this.FrmKaynaklar_FormClosing);
            this.Load += new EventHandler(this.FrmKaynaklar_Load);

            this.pnlForm.ResumeLayout(false);
            this.grpKaynakKimlik.ResumeLayout(false);
            this.tlpKaynakKimlik.ResumeLayout(false);
            this.tlpKaynakKimlik.PerformLayout();
            this.grpStokBilgi.ResumeLayout(false);
            this.tlpStokBilgi.ResumeLayout(false);
            this.tlpStokBilgi.PerformLayout();
            ((ISupportInitialize)(this.nudMiktar)).EndInit();
            ((ISupportInitialize)(this.nudKritikEsik)).EndInit();
            ((ISupportInitialize)(this.nudBirimMaliyet)).EndInit();
            this.flpButonlar.ResumeLayout(false);
            this.pnlListe.ResumeLayout(false);
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            ((ISupportInitialize)(this.dgvKaynaklar)).EndInit();
            this.stsDurum.ResumeLayout(false);
            this.stsDurum.PerformLayout();
            ((ISupportInitialize)(this.errDogrulama)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel pnlForm;
        private GroupBox grpKaynakKimlik;
        private TableLayoutPanel tlpKaynakKimlik;
        private Label lblKaynakKodu;
        private TextBox txtKaynakKodu;
        private Label lblKaynakAdi;
        private TextBox txtKaynakAdi;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Label lblDepoKonumu;
        private TextBox txtDepoKonumu;

        private GroupBox grpStokBilgi;
        private TableLayoutPanel tlpStokBilgi;
        private Label lblMiktar;
        private NumericUpDown nudMiktar;
        private Label lblBirim;
        private ComboBox cmbBirim;
        private Label lblKritikEsik;
        private NumericUpDown nudKritikEsik;
        private Label lblBirimMaliyet;
        private NumericUpDown nudBirimMaliyet;
        private Label lblSonGuncelleme;
        private DateTimePicker dtpSonGuncelleme;
        private Label lblStokUyari;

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
        private ComboBox cmbFiltreKategori;
        private CheckBox chkSadeceKritik;
        private DataGridView dgvKaynaklar;

        private StatusStrip stsDurum;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblToplamDeger;
        private ToolStripStatusLabel lblSayi;

        private ErrorProvider errDogrulama;
        private ToolTip toolTip1;
    }
}
