using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    partial class FrmAfetOlaylari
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
            this.grpOlayKimlik = new GroupBox();
            this.tlpOlayKimlik = new TableLayoutPanel();
            this.lblOlayKodu = new Label();
            this.txtOlayKodu = new TextBox();
            this.lblOlayTuru = new Label();
            this.cmbOlayTuru = new ComboBox();
            this.lblIl = new Label();
            this.txtIl = new TextBox();
            this.lblIlce = new Label();
            this.txtIlce = new TextBox();
            this.lblTarih = new Label();
            this.dtpTarih = new DateTimePicker();
            this.lblTarihUyari = new Label();

            this.grpSiddet = new GroupBox();
            this.flpSiddet = new FlowLayoutPanel();
            this.rdbDusuk = new RadioButton();
            this.rdbOrta = new RadioButton();
            this.rdbYuksek = new RadioButton();
            this.rdbKritik = new RadioButton();

            this.grpOlayDetay = new GroupBox();
            this.tlpOlayDetay = new TableLayoutPanel();
            this.lblEtkilenen = new Label();
            this.nudEtkilenen = new NumericUpDown();
            this.lblDurumSecim = new Label();
            this.cmbDurum = new ComboBox();
            this.chkAcilYardim = new CheckBox();
            this.lblAciklama = new Label();
            this.txtAciklama = new TextBox();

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
            this.cmbFiltreTur = new ComboBox();
            this.cmbFiltreDurum = new ComboBox();
            this.dgvOlaylar = new DataGridView();

            this.stsDurum = new StatusStrip();
            this.lblDurum = new ToolStripStatusLabel();
            this.lblSayi = new ToolStripStatusLabel();

            this.errDogrulama = new ErrorProvider(this.components);
            this.toolTip1 = new ToolTip(this.components);

            this.pnlForm.SuspendLayout();
            this.grpOlayKimlik.SuspendLayout();
            this.tlpOlayKimlik.SuspendLayout();
            this.grpSiddet.SuspendLayout();
            this.flpSiddet.SuspendLayout();
            this.grpOlayDetay.SuspendLayout();
            this.tlpOlayDetay.SuspendLayout();
            ((ISupportInitialize)(this.nudEtkilenen)).BeginInit();
            this.flpButonlar.SuspendLayout();
            this.pnlListe.SuspendLayout();
            this.pnlFiltre.SuspendLayout();
            ((ISupportInitialize)(this.dgvOlaylar)).BeginInit();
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
            // grpOlayKimlik
            // 
            this.grpOlayKimlik.Controls.Add(this.tlpOlayKimlik);
            this.grpOlayKimlik.Controls.Add(this.lblTarihUyari);
            this.grpOlayKimlik.Dock = DockStyle.Top;
            this.grpOlayKimlik.Location = new Point(12, 12);
            this.grpOlayKimlik.Name = "grpOlayKimlik";
            this.grpOlayKimlik.Padding = new Padding(8);
            this.grpOlayKimlik.Size = new Size(396, 236);
            this.grpOlayKimlik.TabIndex = 0;
            this.grpOlayKimlik.TabStop = false;
            this.grpOlayKimlik.Text = "Olay Kimliği ve Konum";

            // 
            // tlpOlayKimlik
            // 
            this.tlpOlayKimlik.ColumnCount = 2;
            this.tlpOlayKimlik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            this.tlpOlayKimlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpOlayKimlik.Controls.Add(this.lblOlayKodu, 0, 0);
            this.tlpOlayKimlik.Controls.Add(this.txtOlayKodu, 1, 0);
            this.tlpOlayKimlik.Controls.Add(this.lblOlayTuru, 0, 1);
            this.tlpOlayKimlik.Controls.Add(this.cmbOlayTuru, 1, 1);
            this.tlpOlayKimlik.Controls.Add(this.lblIl, 0, 2);
            this.tlpOlayKimlik.Controls.Add(this.txtIl, 1, 2);
            this.tlpOlayKimlik.Controls.Add(this.lblIlce, 0, 3);
            this.tlpOlayKimlik.Controls.Add(this.txtIlce, 1, 3);
            this.tlpOlayKimlik.Controls.Add(this.lblTarih, 0, 4);
            this.tlpOlayKimlik.Controls.Add(this.dtpTarih, 1, 4);
            this.tlpOlayKimlik.Dock = DockStyle.Top;
            this.tlpOlayKimlik.Location = new Point(8, 24);
            this.tlpOlayKimlik.Name = "tlpOlayKimlik";
            this.tlpOlayKimlik.RowCount = 5;
            this.tlpOlayKimlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpOlayKimlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpOlayKimlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpOlayKimlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpOlayKimlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpOlayKimlik.Size = new Size(380, 165);
            this.tlpOlayKimlik.TabIndex = 0;

            // 
            // lblOlayKodu
            // 
            this.lblOlayKodu.Anchor = AnchorStyles.Left;
            this.lblOlayKodu.AutoSize = true;
            this.lblOlayKodu.Location = new Point(3, 7);
            this.lblOlayKodu.Name = "lblOlayKodu";
            this.lblOlayKodu.Size = new Size(76, 17);
            this.lblOlayKodu.TabIndex = 0;
            this.lblOlayKodu.Text = "&Olay Kodu:";

            // 
            // txtOlayKodu
            // 
            this.txtOlayKodu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtOlayKodu.CharacterCasing = CharacterCasing.Upper;
            this.txtOlayKodu.Location = new Point(115, 3);
            this.txtOlayKodu.Margin = new Padding(3, 3, 20, 3);
            this.txtOlayKodu.MaxLength = 15;
            this.txtOlayKodu.Name = "txtOlayKodu";
            this.txtOlayKodu.PlaceholderText = "ör. AFT-2026-007";
            this.txtOlayKodu.Size = new Size(245, 25);
            this.txtOlayKodu.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtOlayKodu, "Benzersiz afet olay kodu girin (ör. AFT-2026-007).");
            this.txtOlayKodu.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtOlayKodu.Leave += new EventHandler(this.txtOlayKodu_Leave);

            // 
            // lblOlayTuru
            // 
            this.lblOlayTuru.Anchor = AnchorStyles.Left;
            this.lblOlayTuru.AutoSize = true;
            this.lblOlayTuru.Location = new Point(3, 39);
            this.lblOlayTuru.Name = "lblOlayTuru";
            this.lblOlayTuru.Size = new Size(68, 17);
            this.lblOlayTuru.TabIndex = 2;
            this.lblOlayTuru.Text = "Afet &Türü:";

            // 
            // cmbOlayTuru
            // 
            this.cmbOlayTuru.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbOlayTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbOlayTuru.FormattingEnabled = true;
            this.cmbOlayTuru.Items.AddRange(new object[]
            {
                "Deprem",
                "Sel / Su Baskını",
                "Orman Yangını",
                "Heyelan",
                "Çığ",
                "Fırtına",
                "Diğer"
            });
            this.cmbOlayTuru.Location = new Point(115, 35);
            this.cmbOlayTuru.Margin = new Padding(3, 3, 20, 3);
            this.cmbOlayTuru.Name = "cmbOlayTuru";
            this.cmbOlayTuru.Size = new Size(245, 25);
            this.cmbOlayTuru.TabIndex = 3;
            this.toolTip1.SetToolTip(this.cmbOlayTuru, "Meydana gelen afet türünü seçin.");
            this.cmbOlayTuru.SelectedIndexChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblIl
            // 
            this.lblIl.Anchor = AnchorStyles.Left;
            this.lblIl.AutoSize = true;
            this.lblIl.Location = new Point(3, 71);
            this.lblIl.Name = "lblIl";
            this.lblIl.Size = new Size(21, 17);
            this.lblIl.TabIndex = 4;
            this.lblIl.Text = "&İl:";

            // 
            // txtIl
            // 
            this.txtIl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtIl.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txtIl.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txtIl.Location = new Point(115, 67);
            this.txtIl.Margin = new Padding(3, 3, 20, 3);
            this.txtIl.MaxLength = 40;
            this.txtIl.Name = "txtIl";
            this.txtIl.PlaceholderText = "ör. İzmir";
            this.txtIl.Size = new Size(245, 25);
            this.txtIl.TabIndex = 5;
            this.toolTip1.SetToolTip(this.txtIl, "Afetin yaşandığı ili yazın (otomatik tamamlama destekli).");
            this.txtIl.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtIl.Leave += new EventHandler(this.txtIl_Leave);

            // 
            // lblIlce
            // 
            this.lblIlce.Anchor = AnchorStyles.Left;
            this.lblIlce.AutoSize = true;
            this.lblIlce.Location = new Point(3, 103);
            this.lblIlce.Name = "lblIlce";
            this.lblIlce.Size = new Size(34, 17);
            this.lblIlce.TabIndex = 6;
            this.lblIlce.Text = "İ&lçe:";

            // 
            // txtIlce
            // 
            this.txtIlce.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtIlce.Location = new Point(115, 99);
            this.txtIlce.Margin = new Padding(3, 3, 20, 3);
            this.txtIlce.MaxLength = 50;
            this.txtIlce.Name = "txtIlce";
            this.txtIlce.PlaceholderText = "ör. Bayraklı";
            this.txtIlce.Size = new Size(245, 25);
            this.txtIlce.TabIndex = 7;
            this.toolTip1.SetToolTip(this.txtIlce, "Afetin yaşandığı ilçeyi yazın.");
            this.txtIlce.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtIlce.Leave += new EventHandler(this.txtIlce_Leave);

            // 
            // lblTarih
            // 
            this.lblTarih.Anchor = AnchorStyles.Left;
            this.lblTarih.AutoSize = true;
            this.lblTarih.Location = new Point(3, 135);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new Size(42, 17);
            this.lblTarih.TabIndex = 8;
            this.lblTarih.Text = "Ta&rih:";

            // 
            // dtpTarih
            // 
            this.dtpTarih.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.dtpTarih.Format = DateTimePickerFormat.Short;
            this.dtpTarih.Location = new Point(115, 131);
            this.dtpTarih.Margin = new Padding(3, 3, 20, 3);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new Size(245, 25);
            this.dtpTarih.TabIndex = 9;
            this.toolTip1.SetToolTip(this.dtpTarih, "Olay tarihini seçin (ileri tarih uyarısı verir).");
            this.dtpTarih.ValueChanged += new EventHandler(this.dtpTarih_ValueChanged);

            // 
            // lblTarihUyari
            // 
            this.lblTarihUyari.AutoSize = false;
            this.lblTarihUyari.Dock = DockStyle.Bottom;
            this.lblTarihUyari.ForeColor = Color.SaddleBrown;
            this.lblTarihUyari.Location = new Point(8, 198);
            this.lblTarihUyari.Name = "lblTarihUyari";
            this.lblTarihUyari.Size = new Size(380, 26);
            this.lblTarihUyari.TabIndex = 1;
            this.lblTarihUyari.Text = "";
            this.lblTarihUyari.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // grpSiddet
            // 
            this.grpSiddet.Controls.Add(this.flpSiddet);
            this.grpSiddet.Dock = DockStyle.Top;
            this.grpSiddet.Location = new Point(12, 244);
            this.grpSiddet.Name = "grpSiddet";
            this.grpSiddet.Padding = new Padding(8);
            this.grpSiddet.Size = new Size(396, 62);
            this.grpSiddet.TabIndex = 1;
            this.grpSiddet.TabStop = false;
            this.grpSiddet.Text = "Şiddet Seviyesi";

            // 
            // flpSiddet
            // 
            this.flpSiddet.Controls.Add(this.rdbDusuk);
            this.flpSiddet.Controls.Add(this.rdbOrta);
            this.flpSiddet.Controls.Add(this.rdbYuksek);
            this.flpSiddet.Controls.Add(this.rdbKritik);
            this.flpSiddet.Dock = DockStyle.Fill;
            this.flpSiddet.FlowDirection = FlowDirection.LeftToRight;
            this.flpSiddet.Location = new Point(8, 24);
            this.flpSiddet.Name = "flpSiddet";
            this.flpSiddet.Size = new Size(380, 30);
            this.flpSiddet.TabIndex = 0;
            this.flpSiddet.WrapContents = false;

            // 
            // rdbDusuk
            // 
            this.rdbDusuk.AutoSize = true;
            this.rdbDusuk.Location = new Point(3, 3);
            this.rdbDusuk.Margin = new Padding(3, 3, 14, 3);
            this.rdbDusuk.Name = "rdbDusuk";
            this.rdbDusuk.Size = new Size(64, 21);
            this.rdbDusuk.TabIndex = 0;
            this.rdbDusuk.Text = "Düşük";
            this.rdbDusuk.UseVisualStyleBackColor = true;
            this.rdbDusuk.CheckedChanged += new EventHandler(this.Alan_Degisti);

            // 
            // rdbOrta
            // 
            this.rdbOrta.AutoSize = true;
            this.rdbOrta.Checked = true;
            this.rdbOrta.Location = new Point(81, 3);
            this.rdbOrta.Margin = new Padding(3, 3, 14, 3);
            this.rdbOrta.Name = "rdbOrta";
            this.rdbOrta.Size = new Size(53, 21);
            this.rdbOrta.TabIndex = 1;
            this.rdbOrta.TabStop = true;
            this.rdbOrta.Text = "Orta";
            this.rdbOrta.UseVisualStyleBackColor = true;
            this.rdbOrta.CheckedChanged += new EventHandler(this.Alan_Degisti);

            // 
            // rdbYuksek
            // 
            this.rdbYuksek.AutoSize = true;
            this.rdbYuksek.Location = new Point(148, 3);
            this.rdbYuksek.Margin = new Padding(3, 3, 14, 3);
            this.rdbYuksek.Name = "rdbYuksek";
            this.rdbYuksek.Size = new Size(68, 21);
            this.rdbYuksek.TabIndex = 2;
            this.rdbYuksek.Text = "Yüksek";
            this.rdbYuksek.UseVisualStyleBackColor = true;
            this.rdbYuksek.CheckedChanged += new EventHandler(this.Alan_Degisti);

            // 
            // rdbKritik
            // 
            this.rdbKritik.AutoSize = true;
            this.rdbKritik.Location = new Point(230, 3);
            this.rdbKritik.Margin = new Padding(3, 3, 8, 3);
            this.rdbKritik.Name = "rdbKritik";
            this.rdbKritik.Size = new Size(57, 21);
            this.rdbKritik.TabIndex = 3;
            this.rdbKritik.Text = "Kritik";
            this.rdbKritik.UseVisualStyleBackColor = true;
            this.rdbKritik.CheckedChanged += new EventHandler(this.Alan_Degisti);

            // 
            // grpOlayDetay
            // 
            this.grpOlayDetay.Controls.Add(this.tlpOlayDetay);
            this.grpOlayDetay.Dock = DockStyle.Top;
            this.grpOlayDetay.Location = new Point(12, 306);
            this.grpOlayDetay.Name = "grpOlayDetay";
            this.grpOlayDetay.Padding = new Padding(8);
            this.grpOlayDetay.Size = new Size(396, 205);
            this.grpOlayDetay.TabIndex = 2;
            this.grpOlayDetay.TabStop = false;
            this.grpOlayDetay.Text = "Etki ve Müdahale Durumu";

            // 
            // tlpOlayDetay
            // 
            this.tlpOlayDetay.ColumnCount = 2;
            this.tlpOlayDetay.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            this.tlpOlayDetay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpOlayDetay.Controls.Add(this.lblEtkilenen, 0, 0);
            this.tlpOlayDetay.Controls.Add(this.nudEtkilenen, 1, 0);
            this.tlpOlayDetay.Controls.Add(this.lblDurumSecim, 0, 1);
            this.tlpOlayDetay.Controls.Add(this.cmbDurum, 1, 1);
            this.tlpOlayDetay.Controls.Add(this.chkAcilYardim, 0, 2);
            this.tlpOlayDetay.Controls.Add(this.lblAciklama, 0, 3);
            this.tlpOlayDetay.Controls.Add(this.txtAciklama, 1, 3);
            this.tlpOlayDetay.Dock = DockStyle.Fill;
            this.tlpOlayDetay.Location = new Point(8, 24);
            this.tlpOlayDetay.Name = "tlpOlayDetay";
            this.tlpOlayDetay.RowCount = 4;
            this.tlpOlayDetay.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpOlayDetay.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpOlayDetay.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.tlpOlayDetay.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpOlayDetay.Size = new Size(380, 173);
            this.tlpOlayDetay.TabIndex = 0;

            // 
            // lblEtkilenen
            // 
            this.lblEtkilenen.Anchor = AnchorStyles.Left;
            this.lblEtkilenen.AutoSize = true;
            this.lblEtkilenen.Location = new Point(3, 7);
            this.lblEtkilenen.Name = "lblEtkilenen";
            this.lblEtkilenen.Size = new Size(92, 17);
            this.lblEtkilenen.TabIndex = 0;
            this.lblEtkilenen.Text = "Etkilenen Kişi:";

            // 
            // nudEtkilenen
            // 
            this.nudEtkilenen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.nudEtkilenen.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudEtkilenen.Location = new Point(115, 3);
            this.nudEtkilenen.Margin = new Padding(3, 3, 20, 3);
            this.nudEtkilenen.Maximum = new decimal(new int[] { 500000, 0, 0, 0 });
            this.nudEtkilenen.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudEtkilenen.Name = "nudEtkilenen";
            this.nudEtkilenen.Size = new Size(245, 25);
            this.nudEtkilenen.TabIndex = 1;
            this.nudEtkilenen.ThousandsSeparator = true;
            this.nudEtkilenen.Value = new decimal(new int[] { 0, 0, 0, 0 });
            this.toolTip1.SetToolTip(this.nudEtkilenen, "Afetten etkilenen tahmini kişi sayısını girin.");
            this.nudEtkilenen.ValueChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblDurumSecim
            // 
            this.lblDurumSecim.Anchor = AnchorStyles.Left;
            this.lblDurumSecim.AutoSize = true;
            this.lblDurumSecim.Location = new Point(3, 39);
            this.lblDurumSecim.Name = "lblDurumSecim";
            this.lblDurumSecim.Size = new Size(49, 17);
            this.lblDurumSecim.TabIndex = 2;
            this.lblDurumSecim.Text = "&Durum:";

            // 
            // cmbDurum
            // 
            this.cmbDurum.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Items.AddRange(new object[]
            {
                "Aktif",
                "Müdahale Sürüyor",
                "Kontrol Altında",
                "Kapandı"
            });
            this.cmbDurum.Location = new Point(115, 35);
            this.cmbDurum.Margin = new Padding(3, 3, 20, 3);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new Size(245, 25);
            this.cmbDurum.TabIndex = 3;
            this.toolTip1.SetToolTip(this.cmbDurum, "Olayın güncel müdahale durumunu seçin.");
            this.cmbDurum.SelectedIndexChanged += new EventHandler(this.Alan_Degisti);

            // 
            // chkAcilYardim
            // 
            this.chkAcilYardim.Anchor = AnchorStyles.Left;
            this.chkAcilYardim.AutoSize = true;
            this.chkAcilYardim.Checked = true;
            this.chkAcilYardim.CheckState = CheckState.Checked;
            this.tlpOlayDetay.SetColumnSpan(this.chkAcilYardim, 2);
            this.chkAcilYardim.Location = new Point(3, 67);
            this.chkAcilYardim.Name = "chkAcilYardim";
            this.chkAcilYardim.Size = new Size(244, 21);
            this.chkAcilYardim.TabIndex = 4;
            this.chkAcilYardim.Text = "Acil dış yardım ve tahliye gerekiyor";
            this.chkAcilYardim.UseVisualStyleBackColor = true;
            this.chkAcilYardim.CheckedChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblAciklama
            // 
            this.lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new Point(3, 98);
            this.lblAciklama.Margin = new Padding(3, 6, 3, 0);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new Size(65, 17);
            this.lblAciklama.TabIndex = 5;
            this.lblAciklama.Text = "Açıklama:";

            // 
            // txtAciklama
            // 
            this.txtAciklama.Dock = DockStyle.Fill;
            this.txtAciklama.Location = new Point(115, 95);
            this.txtAciklama.Margin = new Padding(3, 3, 20, 3);
            this.txtAciklama.MaxLength = 300;
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.PlaceholderText = "Kısa saha gözlemi ve koordinasyon notu...";
            this.txtAciklama.ScrollBars = ScrollBars.Vertical;
            this.txtAciklama.Size = new Size(245, 75);
            this.txtAciklama.TabIndex = 6;
            this.txtAciklama.TextChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblIpucu
            // 
            this.lblIpucu.AutoSize = false;
            this.lblIpucu.Dock = DockStyle.Top;
            this.lblIpucu.ForeColor = Color.DimGray;
            this.lblIpucu.Location = new Point(12, 511);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Padding = new Padding(2, 6, 2, 2);
            this.lblIpucu.Size = new Size(396, 38);
            this.lblIpucu.TabIndex = 3;
            this.lblIpucu.Text = "Yeni olay eklemek için zorunlu alanları doldurun.";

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
            this.flpButonlar.Location = new Point(12, 549);
            this.flpButonlar.Name = "flpButonlar";
            this.flpButonlar.Padding = new Padding(0, 4, 0, 0);
            this.flpButonlar.Size = new Size(396, 86);
            this.flpButonlar.TabIndex = 4;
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
            this.toolTip1.SetToolTip(this.btnEkle, "Yeni afet olayı kaydı oluşturur (Enter).");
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
            this.toolTip1.SetToolTip(this.btnGuncelle, "Seçili afet olayındaki değişiklikleri kaydeder.");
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
            this.toolTip1.SetToolTip(this.btnSil, "Seçili afet olayını onay alarak siler.");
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
            this.toolTip1.SetToolTip(this.btnTemizle, "Form alanlarını sıfırlar ve tablo seçimini kaldırır.");
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new EventHandler(this.btnTemizle_Click);

            // 
            // btnCsv
            // 
            this.btnCsv.Location = new Point(3, 46);
            this.btnCsv.Margin = new Padding(3, 3, 6, 4);
            this.btnCsv.Name = "btnCsv";
            this.btnCsv.Size = new Size(108, 32);
            this.btnCsv.TabIndex = 4;
            this.btnCsv.Text = "CSV &Aktar...";
            this.toolTip1.SetToolTip(this.btnCsv, "Ekranda görünen (aranmış/filtrelenmiş) afet olaylarını CSV olarak dışa aktarır.");
            this.btnCsv.UseVisualStyleBackColor = true;
            this.btnCsv.Click += new EventHandler(this.btnCsv_Click);

            // 
            // btnKapat
            // 
            this.btnKapat.Location = new Point(120, 46);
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
            // Dock=Top kontroller alttan üste eklenir (en son eklenen en üstte görünür)
            // 
            this.pnlForm.AutoScroll = true;
            this.pnlForm.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlForm.Controls.Add(this.flpButonlar);
            this.pnlForm.Controls.Add(this.lblIpucu);
            this.pnlForm.Controls.Add(this.grpOlayDetay);
            this.pnlForm.Controls.Add(this.grpSiddet);
            this.pnlForm.Controls.Add(this.grpOlayKimlik);
            this.pnlForm.Dock = DockStyle.Left;
            this.pnlForm.Location = new Point(0, 0);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Padding = new Padding(12);
            this.pnlForm.Size = new Size(420, 656);
            this.pnlForm.TabIndex = 0;

            // 
            // pnlFiltre
            // 
            this.pnlFiltre.Controls.Add(this.txtAra);
            this.pnlFiltre.Controls.Add(this.cmbFiltreTur);
            this.pnlFiltre.Controls.Add(this.cmbFiltreDurum);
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
            this.txtAra.PlaceholderText = "Kod, il veya ilçe ara (İ, Ş, Ç büyük)...";
            this.txtAra.Size = new Size(376, 25);
            this.txtAra.TabIndex = 0;
            this.toolTip1.SetToolTip(this.txtAra, "Olay kodu, il veya ilçe adına göre anlık arama yapın.");
            this.txtAra.TextChanged += new EventHandler(this.txtAra_TextChanged);

            // 
            // cmbFiltreTur
            // 
            this.cmbFiltreTur.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbFiltreTur.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltreTur.FormattingEnabled = true;
            this.cmbFiltreTur.Items.AddRange(new object[]
            {
                "Tümü",
                "Deprem",
                "Sel / Su Baskını",
                "Orman Yangını",
                "Heyelan",
                "Çığ",
                "Fırtına",
                "Diğer"
            });
            this.cmbFiltreTur.Location = new Point(386, 6);
            this.cmbFiltreTur.Name = "cmbFiltreTur";
            this.cmbFiltreTur.Size = new Size(170, 25);
            this.cmbFiltreTur.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cmbFiltreTur, "Afet türüne göre listeyi filtreleyin.");
            this.cmbFiltreTur.SelectedIndexChanged += new EventHandler(this.Filtre_SelectedIndexChanged);

            // 
            // cmbFiltreDurum
            // 
            this.cmbFiltreDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbFiltreDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltreDurum.FormattingEnabled = true;
            this.cmbFiltreDurum.Items.AddRange(new object[]
            {
                "Tümü",
                "Aktif",
                "Müdahale Sürüyor",
                "Kontrol Altında",
                "Kapandı"
            });
            this.cmbFiltreDurum.Location = new Point(566, 6);
            this.cmbFiltreDurum.Name = "cmbFiltreDurum";
            this.cmbFiltreDurum.Size = new Size(170, 25);
            this.cmbFiltreDurum.TabIndex = 2;
            this.toolTip1.SetToolTip(this.cmbFiltreDurum, "Müdahale durumuna göre listeyi filtreleyin.");
            this.cmbFiltreDurum.SelectedIndexChanged += new EventHandler(this.Filtre_SelectedIndexChanged);

            // 
            // dgvOlaylar
            // 
            this.dgvOlaylar.AllowUserToAddRows = false;
            this.dgvOlaylar.AllowUserToDeleteRows = false;
            alternatingStyle.BackColor = Color.FromArgb(248, 250, 252);
            this.dgvOlaylar.AlternatingRowsDefaultCellStyle = alternatingStyle;
            this.dgvOlaylar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOlaylar.BackgroundColor = Color.White;
            this.dgvOlaylar.BorderStyle = BorderStyle.FixedSingle;
            this.dgvOlaylar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOlaylar.Dock = DockStyle.Fill;
            this.dgvOlaylar.Location = new Point(12, 54);
            this.dgvOlaylar.MultiSelect = false;
            this.dgvOlaylar.Name = "dgvOlaylar";
            this.dgvOlaylar.ReadOnly = true;
            this.dgvOlaylar.RowHeadersVisible = false;
            this.dgvOlaylar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvOlaylar.Size = new Size(736, 590);
            this.dgvOlaylar.TabIndex = 1;
            this.dgvOlaylar.SelectionChanged += new EventHandler(this.dgvOlaylar_SelectionChanged);

            // 
            // pnlListe
            // 
            this.pnlListe.Controls.Add(this.dgvOlaylar);
            this.pnlListe.Controls.Add(this.pnlFiltre);
            this.pnlListe.Dock = DockStyle.Fill;
            this.pnlListe.Location = new Point(420, 0);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Padding = new Padding(12);
            this.pnlListe.Size = new Size(760, 656);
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
            this.stsDurum.Location = new Point(0, 656);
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
            // FrmAfetOlaylari
            // Dock Z-sırası: Fill (pnlListe) -> Left (pnlForm) -> Bottom (stsDurum)
            // 
            this.AcceptButton = this.btnEkle;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new Size(1180, 680);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.stsDurum);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.MinimumSize = new Size(980, 600);
            this.Name = "FrmAfetOlaylari";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Afet Olayları Yönetimi";
            this.FormClosing += new FormClosingEventHandler(this.FrmAfetOlaylari_FormClosing);
            this.Load += new EventHandler(this.FrmAfetOlaylari_Load);

            this.pnlForm.ResumeLayout(false);
            this.grpOlayKimlik.ResumeLayout(false);
            this.tlpOlayKimlik.ResumeLayout(false);
            this.tlpOlayKimlik.PerformLayout();
            this.grpSiddet.ResumeLayout(false);
            this.flpSiddet.ResumeLayout(false);
            this.flpSiddet.PerformLayout();
            this.grpOlayDetay.ResumeLayout(false);
            this.tlpOlayDetay.ResumeLayout(false);
            this.tlpOlayDetay.PerformLayout();
            ((ISupportInitialize)(this.nudEtkilenen)).EndInit();
            this.flpButonlar.ResumeLayout(false);
            this.pnlListe.ResumeLayout(false);
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            ((ISupportInitialize)(this.dgvOlaylar)).EndInit();
            this.stsDurum.ResumeLayout(false);
            this.stsDurum.PerformLayout();
            ((ISupportInitialize)(this.errDogrulama)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel pnlForm;
        private GroupBox grpOlayKimlik;
        private TableLayoutPanel tlpOlayKimlik;
        private Label lblOlayKodu;
        private TextBox txtOlayKodu;
        private Label lblOlayTuru;
        private ComboBox cmbOlayTuru;
        private Label lblIl;
        private TextBox txtIl;
        private Label lblIlce;
        private TextBox txtIlce;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Label lblTarihUyari;

        private GroupBox grpSiddet;
        private FlowLayoutPanel flpSiddet;
        private RadioButton rdbDusuk;
        private RadioButton rdbOrta;
        private RadioButton rdbYuksek;
        private RadioButton rdbKritik;

        private GroupBox grpOlayDetay;
        private TableLayoutPanel tlpOlayDetay;
        private Label lblEtkilenen;
        private NumericUpDown nudEtkilenen;
        private Label lblDurumSecim;
        private ComboBox cmbDurum;
        private CheckBox chkAcilYardim;
        private Label lblAciklama;
        private TextBox txtAciklama;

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
        private ComboBox cmbFiltreTur;
        private ComboBox cmbFiltreDurum;
        private DataGridView dgvOlaylar;

        private StatusStrip stsDurum;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblSayi;

        private ErrorProvider errDogrulama;
        private ToolTip toolTip1;
    }
}
