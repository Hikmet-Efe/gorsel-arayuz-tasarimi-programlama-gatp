using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    partial class FrmEkipler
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
            this.grpEkipBilgi = new GroupBox();
            this.tlpEkipBilgi = new TableLayoutPanel();
            this.lblEkipKodu = new Label();
            this.txtEkipKodu = new TextBox();
            this.lblEkipAdi = new Label();
            this.txtEkipAdi = new TextBox();
            this.lblUzmanlik = new Label();
            this.cmbUzmanlik = new ComboBox();
            this.lblLider = new Label();
            this.txtLider = new TextBox();
            this.lblTelefon = new Label();
            this.txtTelefon = new TextBox();
            this.lblPersonel = new Label();
            this.nudPersonel = new NumericUpDown();

            this.grpDonanim = new GroupBox();
            this.clbDonanim = new CheckedListBox();
            this.chkMusait = new CheckBox();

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
            this.cmbFiltreUzmanlik = new ComboBox();
            this.cmbFiltreMusait = new ComboBox();
            this.dgvEkipler = new DataGridView();

            this.stsDurum = new StatusStrip();
            this.lblDurum = new ToolStripStatusLabel();
            this.lblSayi = new ToolStripStatusLabel();

            this.errDogrulama = new ErrorProvider(this.components);
            this.toolTip1 = new ToolTip(this.components);

            this.pnlForm.SuspendLayout();
            this.grpEkipBilgi.SuspendLayout();
            this.tlpEkipBilgi.SuspendLayout();
            ((ISupportInitialize)(this.nudPersonel)).BeginInit();
            this.grpDonanim.SuspendLayout();
            this.flpButonlar.SuspendLayout();
            this.pnlListe.SuspendLayout();
            this.pnlFiltre.SuspendLayout();
            ((ISupportInitialize)(this.dgvEkipler)).BeginInit();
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
            // grpEkipBilgi
            // 
            this.grpEkipBilgi.Controls.Add(this.tlpEkipBilgi);
            this.grpEkipBilgi.Dock = DockStyle.Top;
            this.grpEkipBilgi.Location = new Point(12, 12);
            this.grpEkipBilgi.Name = "grpEkipBilgi";
            this.grpEkipBilgi.Padding = new Padding(8);
            this.grpEkipBilgi.Size = new Size(376, 235);
            this.grpEkipBilgi.TabIndex = 0;
            this.grpEkipBilgi.TabStop = false;
            this.grpEkipBilgi.Text = "Ekip Kimlik ve İletişim";

            // 
            // tlpEkipBilgi
            // 
            this.tlpEkipBilgi.ColumnCount = 2;
            this.tlpEkipBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            this.tlpEkipBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpEkipBilgi.Controls.Add(this.lblEkipKodu, 0, 0);
            this.tlpEkipBilgi.Controls.Add(this.txtEkipKodu, 1, 0);
            this.tlpEkipBilgi.Controls.Add(this.lblEkipAdi, 0, 1);
            this.tlpEkipBilgi.Controls.Add(this.txtEkipAdi, 1, 1);
            this.tlpEkipBilgi.Controls.Add(this.lblUzmanlik, 0, 2);
            this.tlpEkipBilgi.Controls.Add(this.cmbUzmanlik, 1, 2);
            this.tlpEkipBilgi.Controls.Add(this.lblLider, 0, 3);
            this.tlpEkipBilgi.Controls.Add(this.txtLider, 1, 3);
            this.tlpEkipBilgi.Controls.Add(this.lblTelefon, 0, 4);
            this.tlpEkipBilgi.Controls.Add(this.txtTelefon, 1, 4);
            this.tlpEkipBilgi.Controls.Add(this.lblPersonel, 0, 5);
            this.tlpEkipBilgi.Controls.Add(this.nudPersonel, 1, 5);
            this.tlpEkipBilgi.Dock = DockStyle.Fill;
            this.tlpEkipBilgi.Location = new Point(8, 24);
            this.tlpEkipBilgi.Name = "tlpEkipBilgi";
            this.tlpEkipBilgi.RowCount = 6;
            this.tlpEkipBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpEkipBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpEkipBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpEkipBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpEkipBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpEkipBilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpEkipBilgi.Size = new Size(360, 203);
            this.tlpEkipBilgi.TabIndex = 0;

            // 
            // lblEkipKodu
            // 
            this.lblEkipKodu.Anchor = AnchorStyles.Left;
            this.lblEkipKodu.AutoSize = true;
            this.lblEkipKodu.Location = new Point(3, 7);
            this.lblEkipKodu.Name = "lblEkipKodu";
            this.lblEkipKodu.Size = new Size(73, 17);
            this.lblEkipKodu.TabIndex = 0;
            this.lblEkipKodu.Text = "Ekip &Kodu:";

            // 
            // txtEkipKodu
            // 
            this.txtEkipKodu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtEkipKodu.CharacterCasing = CharacterCasing.Upper;
            this.txtEkipKodu.Location = new Point(115, 3);
            this.txtEkipKodu.Margin = new Padding(3, 3, 20, 3);
            this.txtEkipKodu.MaxLength = 15;
            this.txtEkipKodu.Name = "txtEkipKodu";
            this.txtEkipKodu.PlaceholderText = "ör. EKP-007";
            this.txtEkipKodu.Size = new Size(225, 25);
            this.txtEkipKodu.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtEkipKodu, "Benzersiz ekip kodu girin (ör. EKP-007).");
            this.txtEkipKodu.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtEkipKodu.Leave += new EventHandler(this.txtEkipKodu_Leave);

            // 
            // lblEkipAdi
            // 
            this.lblEkipAdi.Anchor = AnchorStyles.Left;
            this.lblEkipAdi.AutoSize = true;
            this.lblEkipAdi.Location = new Point(3, 39);
            this.lblEkipAdi.Name = "lblEkipAdi";
            this.lblEkipAdi.Size = new Size(63, 17);
            this.lblEkipAdi.TabIndex = 2;
            this.lblEkipAdi.Text = "Ekip &Adı:";

            // 
            // txtEkipAdi
            // 
            this.txtEkipAdi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtEkipAdi.Location = new Point(115, 35);
            this.txtEkipAdi.Margin = new Padding(3, 3, 20, 3);
            this.txtEkipAdi.MaxLength = 80;
            this.txtEkipAdi.Name = "txtEkipAdi";
            this.txtEkipAdi.PlaceholderText = "ör. Bursa Arama Kurtarma Timi";
            this.txtEkipAdi.Size = new Size(225, 25);
            this.txtEkipAdi.TabIndex = 3;
            this.toolTip1.SetToolTip(this.txtEkipAdi, "Müdahale ekibinin tam adını girin.");
            this.txtEkipAdi.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtEkipAdi.Leave += new EventHandler(this.txtEkipAdi_Leave);

            // 
            // lblUzmanlik
            // 
            this.lblUzmanlik.Anchor = AnchorStyles.Left;
            this.lblUzmanlik.AutoSize = true;
            this.lblUzmanlik.Location = new Point(3, 71);
            this.lblUzmanlik.Name = "lblUzmanlik";
            this.lblUzmanlik.Size = new Size(69, 17);
            this.lblUzmanlik.TabIndex = 4;
            this.lblUzmanlik.Text = "&Uzmanlık:";

            // 
            // cmbUzmanlik
            // 
            this.cmbUzmanlik.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbUzmanlik.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbUzmanlik.FormattingEnabled = true;
            this.cmbUzmanlik.Items.AddRange(new object[]
            {
                "Arama Kurtarma",
                "Sağlık / UMKE",
                "Yangın Söndürme",
                "Lojistik / İaşe",
                "Haberleşme / KBRN",
                "Psikososyal Destek"
            });
            this.cmbUzmanlik.Location = new Point(115, 67);
            this.cmbUzmanlik.Margin = new Padding(3, 3, 20, 3);
            this.cmbUzmanlik.Name = "cmbUzmanlik";
            this.cmbUzmanlik.Size = new Size(225, 25);
            this.cmbUzmanlik.TabIndex = 5;
            this.toolTip1.SetToolTip(this.cmbUzmanlik, "Ekibin ana görev uzmanlık alanını seçin.");
            this.cmbUzmanlik.SelectedIndexChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblLider
            // 
            this.lblLider.Anchor = AnchorStyles.Left;
            this.lblLider.AutoSize = true;
            this.lblLider.Location = new Point(3, 103);
            this.lblLider.Name = "lblLider";
            this.lblLider.Size = new Size(76, 17);
            this.lblLider.TabIndex = 6;
            this.lblLider.Text = "Ekip &Lideri:";

            // 
            // txtLider
            // 
            this.txtLider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtLider.Location = new Point(115, 99);
            this.txtLider.Margin = new Padding(3, 3, 20, 3);
            this.txtLider.MaxLength = 60;
            this.txtLider.Name = "txtLider";
            this.txtLider.PlaceholderText = "ör. Ali Yılmaz";
            this.txtLider.Size = new Size(225, 25);
            this.txtLider.TabIndex = 7;
            this.toolTip1.SetToolTip(this.txtLider, "Ekip sorumlusunun ad ve soyadını girin.");
            this.txtLider.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtLider.Leave += new EventHandler(this.txtLider_Leave);

            // 
            // lblTelefon
            // 
            this.lblTelefon.Anchor = AnchorStyles.Left;
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new Point(3, 135);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new Size(57, 17);
            this.lblTelefon.TabIndex = 8;
            this.lblTelefon.Text = "Tele&fon:";

            // 
            // txtTelefon
            // 
            this.txtTelefon.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtTelefon.Location = new Point(115, 131);
            this.txtTelefon.Margin = new Padding(3, 3, 20, 3);
            this.txtTelefon.MaxLength = 15;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.PlaceholderText = "ör. 0532 123 45 67";
            this.txtTelefon.Size = new Size(225, 25);
            this.txtTelefon.TabIndex = 9;
            this.toolTip1.SetToolTip(this.txtTelefon, "Başında 0 ile 10-11 haneli telefon numarası girin.");
            this.txtTelefon.TextChanged += new EventHandler(this.Alan_TextChanged);
            this.txtTelefon.Leave += new EventHandler(this.txtTelefon_Leave);

            // 
            // lblPersonel
            // 
            this.lblPersonel.Anchor = AnchorStyles.Left;
            this.lblPersonel.AutoSize = true;
            this.lblPersonel.Location = new Point(3, 167);
            this.lblPersonel.Name = "lblPersonel";
            this.lblPersonel.Size = new Size(99, 17);
            this.lblPersonel.TabIndex = 10;
            this.lblPersonel.Text = "&Personel Sayısı:";

            // 
            // nudPersonel
            // 
            this.nudPersonel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.nudPersonel.Location = new Point(115, 163);
            this.nudPersonel.Margin = new Padding(3, 3, 20, 3);
            this.nudPersonel.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.nudPersonel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudPersonel.Name = "nudPersonel";
            this.nudPersonel.Size = new Size(225, 25);
            this.nudPersonel.TabIndex = 11;
            this.nudPersonel.Value = new decimal(new int[] { 6, 0, 0, 0 });
            this.toolTip1.SetToolTip(this.nudPersonel, "Ekipteki toplam personel sayısını belirleyin (1–200).");
            this.nudPersonel.ValueChanged += new EventHandler(this.Alan_Degisti);

            // 
            // grpDonanim
            // 
            this.grpDonanim.Controls.Add(this.clbDonanim);
            this.grpDonanim.Controls.Add(this.chkMusait);
            this.grpDonanim.Dock = DockStyle.Top;
            this.grpDonanim.Location = new Point(12, 247);
            this.grpDonanim.Name = "grpDonanim";
            this.grpDonanim.Padding = new Padding(8);
            this.grpDonanim.Size = new Size(376, 206);
            this.grpDonanim.TabIndex = 1;
            this.grpDonanim.TabStop = false;
            this.grpDonanim.Text = "Saha Donanımları ve Müsaitlik";

            // 
            // clbDonanim
            // 
            this.clbDonanim.CheckOnClick = true;
            this.clbDonanim.Dock = DockStyle.Fill;
            this.clbDonanim.FormattingEnabled = true;
            this.clbDonanim.IntegralHeight = false;
            this.clbDonanim.Items.AddRange(new object[]
            {
                "Termal Kamera",
                "Jeneratör",
                "Uydu Telefonu",
                "İlk Yardım Kiti",
                "Ağır Kurtarma Seti",
                "Arazi Aracı"
            });
            this.clbDonanim.Location = new Point(8, 24);
            this.clbDonanim.Name = "clbDonanim";
            this.clbDonanim.Size = new Size(360, 124);
            this.clbDonanim.TabIndex = 0;
            this.toolTip1.SetToolTip(this.clbDonanim, "Ekibin sahip olduğu saha donanımlarını işaretleyin.");
            this.clbDonanim.ItemCheck += new ItemCheckEventHandler(this.clbDonanim_ItemCheck);

            // 
            // chkMusait
            // 
            this.chkMusait.Checked = true;
            this.chkMusait.CheckState = CheckState.Checked;
            this.chkMusait.Dock = DockStyle.Bottom;
            this.chkMusait.Location = new Point(8, 154);
            this.chkMusait.Name = "chkMusait";
            this.chkMusait.Size = new Size(360, 28);
            this.chkMusait.TabIndex = 1;
            this.chkMusait.Text = "Ekip şu an göreve hazır (müsait)";
            this.chkMusait.UseVisualStyleBackColor = true;
            this.chkMusait.CheckedChanged += new EventHandler(this.Alan_Degisti);

            // 
            // lblIpucu
            // 
            this.lblIpucu.AutoSize = false;
            this.lblIpucu.Dock = DockStyle.Top;
            this.lblIpucu.ForeColor = Color.DimGray;
            this.lblIpucu.Location = new Point(12, 437);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Padding = new Padding(2, 6, 2, 2);
            this.lblIpucu.Size = new Size(376, 38);
            this.lblIpucu.TabIndex = 2;
            this.lblIpucu.Text = "Yeni ekip eklemek için zorunlu alanları doldurun.";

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
            this.toolTip1.SetToolTip(this.btnEkle, "Yeni müdahale ekibi ekler (Enter).");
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
            this.toolTip1.SetToolTip(this.btnGuncelle, "Seçili ekibin bilgilerini günceller.");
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
            this.toolTip1.SetToolTip(this.btnSil, "Seçili ekibi onay alarak siler.");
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
            this.toolTip1.SetToolTip(this.btnCsv, "Ekranda görünen (aranmış/filtrelenmiş) ekipleri CSV olarak dışa aktarır.");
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
            this.pnlForm.Controls.Add(this.grpDonanim);
            this.pnlForm.Controls.Add(this.grpEkipBilgi);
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
            this.pnlFiltre.Controls.Add(this.cmbFiltreUzmanlik);
            this.pnlFiltre.Controls.Add(this.cmbFiltreMusait);
            this.pnlFiltre.Dock = DockStyle.Top;
            this.pnlFiltre.Location = new Point(12, 12);
            this.pnlFiltre.Name = "pnlFiltre";
            this.pnlFiltre.Size = new Size(716, 42);
            this.pnlFiltre.TabIndex = 0;

            // 
            // txtAra
            // 
            this.txtAra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtAra.Location = new Point(0, 6);
            this.txtAra.Name = "txtAra";
            this.txtAra.PlaceholderText = "Kod, ekip adı veya lider ara (İ, Ş, Ç büyük)...";
            this.txtAra.Size = new Size(376, 25);
            this.txtAra.TabIndex = 0;
            this.toolTip1.SetToolTip(this.txtAra, "Ekip kodu, ekip adı veya lider adına göre anlık arama yapın.");
            this.txtAra.TextChanged += new EventHandler(this.txtAra_TextChanged);

            // 
            // cmbFiltreUzmanlik
            // 
            this.cmbFiltreUzmanlik.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbFiltreUzmanlik.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltreUzmanlik.FormattingEnabled = true;
            this.cmbFiltreUzmanlik.Items.AddRange(new object[]
            {
                "Tümü",
                "Arama Kurtarma",
                "Sağlık / UMKE",
                "Yangın Söndürme",
                "Lojistik / İaşe",
                "Haberleşme / KBRN",
                "Psikososyal Destek"
            });
            this.cmbFiltreUzmanlik.Location = new Point(386, 6);
            this.cmbFiltreUzmanlik.Name = "cmbFiltreUzmanlik";
            this.cmbFiltreUzmanlik.Size = new Size(190, 25);
            this.cmbFiltreUzmanlik.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cmbFiltreUzmanlik, "Uzmanlık alanına göre filtreleyin.");
            this.cmbFiltreUzmanlik.SelectedIndexChanged += new EventHandler(this.Filtre_SelectedIndexChanged);

            // 
            // cmbFiltreMusait
            // 
            this.cmbFiltreMusait.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbFiltreMusait.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltreMusait.FormattingEnabled = true;
            this.cmbFiltreMusait.Items.AddRange(new object[]
            {
                "Tümü",
                "Müsait",
                "Görevde"
            });
            this.cmbFiltreMusait.Location = new Point(586, 6);
            this.cmbFiltreMusait.Name = "cmbFiltreMusait";
            this.cmbFiltreMusait.Size = new Size(130, 25);
            this.cmbFiltreMusait.TabIndex = 2;
            this.toolTip1.SetToolTip(this.cmbFiltreMusait, "Müsaitlik durumuna göre filtreleyin.");
            this.cmbFiltreMusait.SelectedIndexChanged += new EventHandler(this.Filtre_SelectedIndexChanged);

            // 
            // dgvEkipler
            // 
            this.dgvEkipler.AllowUserToAddRows = false;
            this.dgvEkipler.AllowUserToDeleteRows = false;
            alternatingStyle.BackColor = Color.FromArgb(248, 250, 252);
            this.dgvEkipler.AlternatingRowsDefaultCellStyle = alternatingStyle;
            this.dgvEkipler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEkipler.BackgroundColor = Color.White;
            this.dgvEkipler.BorderStyle = BorderStyle.FixedSingle;
            this.dgvEkipler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEkipler.Dock = DockStyle.Fill;
            this.dgvEkipler.Location = new Point(12, 54);
            this.dgvEkipler.MultiSelect = false;
            this.dgvEkipler.Name = "dgvEkipler";
            this.dgvEkipler.ReadOnly = true;
            this.dgvEkipler.RowHeadersVisible = false;
            this.dgvEkipler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEkipler.Size = new Size(716, 560);
            this.dgvEkipler.TabIndex = 1;
            this.dgvEkipler.SelectionChanged += new EventHandler(this.dgvEkipler_SelectionChanged);

            // 
            // pnlListe
            // 
            this.pnlListe.Controls.Add(this.dgvEkipler);
            this.pnlListe.Controls.Add(this.pnlFiltre);
            this.pnlListe.Dock = DockStyle.Fill;
            this.pnlListe.Location = new Point(400, 0);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Padding = new Padding(12);
            this.pnlListe.Size = new Size(740, 626);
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
            this.stsDurum.Location = new Point(0, 626);
            this.stsDurum.Name = "stsDurum";
            this.stsDurum.Size = new Size(1140, 24);
            this.stsDurum.TabIndex = 2;

            // 
            // lblDurum
            // 
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new Size(1050, 19);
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
            // FrmEkipler
            // Dock Z-sırası: Fill (pnlListe) -> Left (pnlForm) -> Bottom (stsDurum)
            // 
            this.AcceptButton = this.btnEkle;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new Size(1140, 650);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.stsDurum);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.MinimumSize = new Size(940, 560);
            this.Name = "FrmEkipler";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Müdahale Ekipleri Yönetimi";
            this.FormClosing += new FormClosingEventHandler(this.FrmEkipler_FormClosing);
            this.Load += new EventHandler(this.FrmEkipler_Load);

            this.pnlForm.ResumeLayout(false);
            this.grpEkipBilgi.ResumeLayout(false);
            this.tlpEkipBilgi.ResumeLayout(false);
            this.tlpEkipBilgi.PerformLayout();
            ((ISupportInitialize)(this.nudPersonel)).EndInit();
            this.grpDonanim.ResumeLayout(false);
            this.flpButonlar.ResumeLayout(false);
            this.pnlListe.ResumeLayout(false);
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            ((ISupportInitialize)(this.dgvEkipler)).EndInit();
            this.stsDurum.ResumeLayout(false);
            this.stsDurum.PerformLayout();
            ((ISupportInitialize)(this.errDogrulama)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel pnlForm;
        private GroupBox grpEkipBilgi;
        private TableLayoutPanel tlpEkipBilgi;
        private Label lblEkipKodu;
        private TextBox txtEkipKodu;
        private Label lblEkipAdi;
        private TextBox txtEkipAdi;
        private Label lblUzmanlik;
        private ComboBox cmbUzmanlik;
        private Label lblLider;
        private TextBox txtLider;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblPersonel;
        private NumericUpDown nudPersonel;

        private GroupBox grpDonanim;
        private CheckedListBox clbDonanim;
        private CheckBox chkMusait;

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
        private ComboBox cmbFiltreUzmanlik;
        private ComboBox cmbFiltreMusait;
        private DataGridView dgvEkipler;

        private StatusStrip stsDurum;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblSayi;

        private ErrorProvider errDogrulama;
        private ToolTip toolTip1;
    }
}
