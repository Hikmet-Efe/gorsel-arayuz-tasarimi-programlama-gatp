using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    partial class FrmHizliSevk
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

            this.pnlUst = new Panel();
            this.lblHedefOlay = new Label();
            this.cmbHedefOlay = new ComboBox();
            this.grpGorunum = new GroupBox();
            this.rdbBuyukSimge = new RadioButton();
            this.rdbKucukSimge = new RadioButton();
            this.lblYonerge = new Label();

            this.tlpSevk = new TableLayoutPanel();
            this.grpMusaitEkipler = new GroupBox();
            this.lvwEkipler = new ListView();

            this.flpAktarim = new FlowLayoutPanel();
            this.btnListeyeEkle = new Button();
            this.btnListedenCikar = new Button();
            this.btnSonuGeriAl = new Button();
            this.btnListeyiBosalt = new Button();

            this.grpSevkListesi = new GroupBox();
            this.lstSevkListesi = new ListBox();

            this.pnlAlt = new Panel();
            this.lblSevkBilgi = new Label();
            this.flpAltButonlar = new FlowLayoutPanel();
            this.btnSevkiKaydet = new Button();
            this.btnKapat = new Button();

            this.toolTip1 = new ToolTip(this.components);

            this.pnlUst.SuspendLayout();
            this.grpGorunum.SuspendLayout();
            this.tlpSevk.SuspendLayout();
            this.grpMusaitEkipler.SuspendLayout();
            this.flpAktarim.SuspendLayout();
            this.grpSevkListesi.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.flpAltButonlar.SuspendLayout();
            this.SuspendLayout();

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
            // pnlUst
            // 
            this.pnlUst.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlUst.Controls.Add(this.lblHedefOlay);
            this.pnlUst.Controls.Add(this.cmbHedefOlay);
            this.pnlUst.Controls.Add(this.grpGorunum);
            this.pnlUst.Controls.Add(this.lblYonerge);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Padding = new Padding(12);
            this.pnlUst.Size = new Size(1020, 112);
            this.pnlUst.TabIndex = 0;

            // 
            // lblHedefOlay
            // 
            this.lblHedefOlay.AutoSize = true;
            this.lblHedefOlay.Location = new Point(12, 28);
            this.lblHedefOlay.Name = "lblHedefOlay";
            this.lblHedefOlay.Size = new Size(112, 17);
            this.lblHedefOlay.TabIndex = 0;
            this.lblHedefOlay.Text = "Hedef Afet Olayı:";

            // 
            // cmbHedefOlay
            // 
            this.cmbHedefOlay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbHedefOlay.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHedefOlay.FormattingEnabled = true;
            this.cmbHedefOlay.Location = new Point(132, 24);
            this.cmbHedefOlay.Name = "cmbHedefOlay";
            this.cmbHedefOlay.Size = new Size(572, 25);
            this.cmbHedefOlay.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cmbHedefOlay, "Ekiplerin sevk edileceği aktif afet olayını seçin.");
            this.cmbHedefOlay.SelectedIndexChanged += new EventHandler(this.cmbHedefOlay_SelectedIndexChanged);

            // 
            // grpGorunum (Hafta 3: RadioButton'lar kendi GroupBox kapsayıcısında)
            // 
            this.grpGorunum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.grpGorunum.Controls.Add(this.rdbBuyukSimge);
            this.grpGorunum.Controls.Add(this.rdbKucukSimge);
            this.grpGorunum.Location = new Point(724, 12);
            this.grpGorunum.Name = "grpGorunum";
            this.grpGorunum.Size = new Size(284, 50);
            this.grpGorunum.TabIndex = 2;
            this.grpGorunum.TabStop = false;
            this.grpGorunum.Text = "Simge Görünümü";

            // 
            // rdbBuyukSimge
            // 
            this.rdbBuyukSimge.AutoSize = true;
            this.rdbBuyukSimge.Checked = true;
            this.rdbBuyukSimge.Location = new Point(14, 21);
            this.rdbBuyukSimge.Name = "rdbBuyukSimge";
            this.rdbBuyukSimge.Size = new Size(106, 21);
            this.rdbBuyukSimge.TabIndex = 0;
            this.rdbBuyukSimge.TabStop = true;
            this.rdbBuyukSimge.Text = "Büyük Simge";
            this.rdbBuyukSimge.UseVisualStyleBackColor = true;
            this.rdbBuyukSimge.CheckedChanged += new EventHandler(this.Gorunum_CheckedChanged);

            // 
            // rdbKucukSimge
            // 
            this.rdbKucukSimge.AutoSize = true;
            this.rdbKucukSimge.Location = new Point(142, 21);
            this.rdbKucukSimge.Name = "rdbKucukSimge";
            this.rdbKucukSimge.Size = new Size(106, 21);
            this.rdbKucukSimge.TabIndex = 1;
            this.rdbKucukSimge.Text = "Küçük Simge";
            this.rdbKucukSimge.UseVisualStyleBackColor = true;
            this.rdbKucukSimge.CheckedChanged += new EventHandler(this.Gorunum_CheckedChanged);

            // 
            // lblYonerge
            // 
            this.lblYonerge.AutoSize = false;
            this.lblYonerge.Dock = DockStyle.Bottom;
            this.lblYonerge.ForeColor = Color.DimGray;
            this.lblYonerge.Location = new Point(12, 52);
            this.lblYonerge.Name = "lblYonerge";
            this.lblYonerge.Size = new Size(996, 24);
            this.lblYonerge.TabIndex = 5;
            this.lblYonerge.Text = "Soldaki müsait ekipleri sağdaki sevk listesine sürükleyin, çift tıklayın, Enter'a basın veya ortadaki butonları kullanın.";
            this.lblYonerge.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // tlpSevk
            // 
            this.tlpSevk.ColumnCount = 3;
            this.tlpSevk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            this.tlpSevk.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 186F));
            this.tlpSevk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            this.tlpSevk.Controls.Add(this.grpMusaitEkipler, 0, 0);
            this.tlpSevk.Controls.Add(this.flpAktarim, 1, 0);
            this.tlpSevk.Controls.Add(this.grpSevkListesi, 2, 0);
            this.tlpSevk.Dock = DockStyle.Fill;
            this.tlpSevk.Location = new Point(0, 88);
            this.tlpSevk.Name = "tlpSevk";
            this.tlpSevk.Padding = new Padding(12);
            this.tlpSevk.RowCount = 1;
            this.tlpSevk.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpSevk.Size = new Size(1020, 476);
            this.tlpSevk.TabIndex = 1;

            // 
            // grpMusaitEkipler
            // 
            this.grpMusaitEkipler.Controls.Add(this.lvwEkipler);
            this.grpMusaitEkipler.Dock = DockStyle.Fill;
            this.grpMusaitEkipler.Location = new Point(15, 15);
            this.grpMusaitEkipler.Name = "grpMusaitEkipler";
            this.grpMusaitEkipler.Padding = new Padding(8);
            this.grpMusaitEkipler.Size = new Size(402, 446);
            this.grpMusaitEkipler.TabIndex = 0;
            this.grpMusaitEkipler.TabStop = false;
            this.grpMusaitEkipler.Text = "Müsait Müdahale Ekipleri (Sürükleyin veya Enter'a Basın)";

            // 
            // lvwEkipler
            // 
            this.lvwEkipler.Dock = DockStyle.Fill;
            this.lvwEkipler.FullRowSelect = true;
            this.lvwEkipler.HideSelection = false;
            this.lvwEkipler.Location = new Point(8, 24);
            this.lvwEkipler.MultiSelect = false;
            this.lvwEkipler.Name = "lvwEkipler";
            this.lvwEkipler.Size = new Size(386, 414);
            this.lvwEkipler.TabIndex = 0;
            this.toolTip1.SetToolTip(this.lvwEkipler, "Bir ekibi sürükleyip sağa bırakın, çift tıklayın veya Enter tuşuna basın.");
            this.lvwEkipler.UseCompatibleStateImageBehavior = false;
            this.lvwEkipler.View = View.LargeIcon;
            this.lvwEkipler.ItemDrag += new ItemDragEventHandler(this.lvwEkipler_ItemDrag);
            this.lvwEkipler.DoubleClick += new EventHandler(this.lvwEkipler_DoubleClick);
            this.lvwEkipler.KeyDown += new KeyEventHandler(this.lvwEkipler_KeyDown);

            // 
            // flpAktarim
            // 
            this.flpAktarim.Controls.Add(this.btnListeyeEkle);
            this.flpAktarim.Controls.Add(this.btnListedenCikar);
            this.flpAktarim.Controls.Add(this.btnSonuGeriAl);
            this.flpAktarim.Controls.Add(this.btnListeyiBosalt);
            this.flpAktarim.Dock = DockStyle.Fill;
            this.flpAktarim.FlowDirection = FlowDirection.TopDown;
            this.flpAktarim.Location = new Point(423, 15);
            this.flpAktarim.Name = "flpAktarim";
            this.flpAktarim.Padding = new Padding(8, 60, 8, 8);
            this.flpAktarim.Size = new Size(140, 446);
            this.flpAktarim.TabIndex = 1;
            this.flpAktarim.WrapContents = false;

            // 
            // btnListeyeEkle
            // 
            this.btnListeyeEkle.Location = new Point(11, 63);
            this.btnListeyeEkle.Margin = new Padding(3, 3, 3, 8);
            this.btnListeyeEkle.Name = "btnListeyeEkle";
            this.btnListeyeEkle.Size = new Size(124, 34);
            this.btnListeyeEkle.TabIndex = 0;
            this.btnListeyeEkle.Text = "Listeye &Ekle >>";
            this.toolTip1.SetToolTip(this.btnListeyeEkle, "Seçili ekibi sevk listesine ekler (sürükle-bırak alternatifi).");
            this.btnListeyeEkle.UseVisualStyleBackColor = true;
            this.btnListeyeEkle.Click += new EventHandler(this.btnListeyeEkle_Click);

            // 
            // btnListedenCikar
            // 
            this.btnListedenCikar.Enabled = false;
            this.btnListedenCikar.Location = new Point(11, 105);
            this.btnListedenCikar.Margin = new Padding(3, 3, 3, 8);
            this.btnListedenCikar.Name = "btnListedenCikar";
            this.btnListedenCikar.Size = new Size(124, 34);
            this.btnListedenCikar.TabIndex = 1;
            this.btnListedenCikar.Text = "<< &Çıkar";
            this.toolTip1.SetToolTip(this.btnListedenCikar, "Sevk listesinde seçili ekibi çıkarır.");
            this.btnListedenCikar.UseVisualStyleBackColor = true;
            this.btnListedenCikar.Click += new EventHandler(this.btnListedenCikar_Click);

            // 
            // btnSonuGeriAl
            // 
            this.btnSonuGeriAl.Enabled = false;
            this.btnSonuGeriAl.Location = new Point(11, 147);
            this.btnSonuGeriAl.Margin = new Padding(3, 12, 3, 8);
            this.btnSonuGeriAl.Name = "btnSonuGeriAl";
            this.btnSonuGeriAl.Size = new Size(124, 34);
            this.btnSonuGeriAl.TabIndex = 2;
            this.btnSonuGeriAl.Text = "&Sonu Geri Al";
            this.toolTip1.SetToolTip(this.btnSonuGeriAl, "Sevk listesine en son eklenen ekibi geri alır.");
            this.btnSonuGeriAl.UseVisualStyleBackColor = true;
            this.btnSonuGeriAl.Click += new EventHandler(this.btnSonuGeriAl_Click);

            // 
            // btnListeyiBosalt
            // 
            this.btnListeyiBosalt.Enabled = false;
            this.btnListeyiBosalt.Location = new Point(11, 189);
            this.btnListeyiBosalt.Margin = new Padding(3, 3, 3, 8);
            this.btnListeyiBosalt.Name = "btnListeyiBosalt";
            this.btnListeyiBosalt.Size = new Size(124, 34);
            this.btnListeyiBosalt.TabIndex = 3;
            this.btnListeyiBosalt.Text = "Listeyi &Boşalt";
            this.toolTip1.SetToolTip(this.btnListeyiBosalt, "Sevk listesindeki tüm ekipleri temizler.");
            this.btnListeyiBosalt.UseVisualStyleBackColor = true;
            this.btnListeyiBosalt.Click += new EventHandler(this.btnListeyiBosalt_Click);

            // 
            // grpSevkListesi
            // 
            this.grpSevkListesi.Controls.Add(this.lstSevkListesi);
            this.grpSevkListesi.Dock = DockStyle.Fill;
            this.grpSevkListesi.Location = new Point(569, 15);
            this.grpSevkListesi.Name = "grpSevkListesi";
            this.grpSevkListesi.Padding = new Padding(8);
            this.grpSevkListesi.Size = new Size(436, 446);
            this.grpSevkListesi.TabIndex = 2;
            this.grpSevkListesi.TabStop = false;
            this.grpSevkListesi.Text = "Sevk Edilecek Ekipler (Buraya Bırakın)";

            // 
            // lstSevkListesi
            // 
            this.lstSevkListesi.AllowDrop = true;
            this.lstSevkListesi.Dock = DockStyle.Fill;
            this.lstSevkListesi.FormattingEnabled = true;
            this.lstSevkListesi.IntegralHeight = false;
            this.lstSevkListesi.Location = new Point(8, 24);
            this.lstSevkListesi.Name = "lstSevkListesi";
            this.lstSevkListesi.Size = new Size(420, 414);
            this.lstSevkListesi.TabIndex = 0;
            this.toolTip1.SetToolTip(this.lstSevkListesi, "Ekipleri buraya sürükleyip bırakabilirsiniz.");
            this.lstSevkListesi.DragDrop += new DragEventHandler(this.lstSevkListesi_DragDrop);
            this.lstSevkListesi.DragEnter += new DragEventHandler(this.lstSevkListesi_DragEnter);
            this.lstSevkListesi.SelectedIndexChanged += new EventHandler(this.lstSevkListesi_SelectedIndexChanged);

            // 
            // pnlAlt
            // Dock sırası: önce Fill (lblSevkBilgi), sonra Right (flpAltButonlar)
            // 
            this.pnlAlt.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlAlt.Controls.Add(this.lblSevkBilgi);
            this.pnlAlt.Controls.Add(this.flpAltButonlar);
            this.pnlAlt.Dock = DockStyle.Bottom;
            this.pnlAlt.Location = new Point(0, 564);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Padding = new Padding(12, 10, 12, 10);
            this.pnlAlt.Size = new Size(1020, 56);
            this.pnlAlt.TabIndex = 2;

            // 
            // lblSevkBilgi
            // 
            this.lblSevkBilgi.AutoSize = false;
            this.lblSevkBilgi.Dock = DockStyle.Fill;
            this.lblSevkBilgi.ForeColor = Color.DimGray;
            this.lblSevkBilgi.Location = new Point(12, 10);
            this.lblSevkBilgi.Name = "lblSevkBilgi";
            this.lblSevkBilgi.Size = new Size(748, 36);
            this.lblSevkBilgi.TabIndex = 0;
            this.lblSevkBilgi.Text = "Sevk listesi boş.";
            this.lblSevkBilgi.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // flpAltButonlar
            // 
            this.flpAltButonlar.Controls.Add(this.btnSevkiKaydet);
            this.flpAltButonlar.Controls.Add(this.btnKapat);
            this.flpAltButonlar.Dock = DockStyle.Right;
            this.flpAltButonlar.FlowDirection = FlowDirection.LeftToRight;
            this.flpAltButonlar.Location = new Point(760, 10);
            this.flpAltButonlar.Name = "flpAltButonlar";
            this.flpAltButonlar.Size = new Size(248, 36);
            this.flpAltButonlar.TabIndex = 1;
            this.flpAltButonlar.WrapContents = false;

            // 
            // btnSevkiKaydet
            // 
            this.btnSevkiKaydet.Enabled = false;
            this.btnSevkiKaydet.Location = new Point(3, 1);
            this.btnSevkiKaydet.Margin = new Padding(3, 1, 8, 1);
            this.btnSevkiKaydet.Name = "btnSevkiKaydet";
            this.btnSevkiKaydet.Size = new Size(132, 34);
            this.btnSevkiKaydet.TabIndex = 0;
            this.btnSevkiKaydet.Text = "&Sevki Kaydet";
            this.toolTip1.SetToolTip(this.btnSevkiKaydet, "Listelenen ekipleri hedef olaya görevlendirir ve veritabanına kaydeder.");
            this.btnSevkiKaydet.UseVisualStyleBackColor = true;
            this.btnSevkiKaydet.Click += new EventHandler(this.btnSevkiKaydet_Click);

            // 
            // btnKapat
            // 
            this.btnKapat.Location = new Point(146, 1);
            this.btnKapat.Margin = new Padding(3, 1, 3, 1);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(96, 34);
            this.btnKapat.TabIndex = 1;
            this.btnKapat.Text = "&Kapat";
            this.toolTip1.SetToolTip(this.btnKapat, "Pencereyi kapatır (Esc).");
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new EventHandler(this.btnKapat_Click);

            // 
            // FrmHizliSevk
            // Dock Z-sırası: Fill (tlpSevk) -> Bottom (pnlAlt) -> Top (pnlUst)
            // 
            this.AcceptButton = this.btnSevkiKaydet;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new Size(1020, 620);
            this.Controls.Add(this.tlpSevk);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.MinimumSize = new Size(860, 520);
            this.Name = "FrmHizliSevk";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Hızlı Ekip Sevk Ekranı (Sürükle-Bırak)";
            this.FormClosing += new FormClosingEventHandler(this.FrmHizliSevk_FormClosing);
            this.Load += new EventHandler(this.FrmHizliSevk_Load);

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.grpGorunum.ResumeLayout(false);
            this.grpGorunum.PerformLayout();
            this.tlpSevk.ResumeLayout(false);
            this.grpMusaitEkipler.ResumeLayout(false);
            this.flpAktarim.ResumeLayout(false);
            this.grpSevkListesi.ResumeLayout(false);
            this.pnlAlt.ResumeLayout(false);
            this.flpAltButonlar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblHedefOlay;
        private ComboBox cmbHedefOlay;
        private GroupBox grpGorunum;
        private RadioButton rdbBuyukSimge;
        private RadioButton rdbKucukSimge;
        private Label lblYonerge;
        private ImageList imgBuyuk;
        private ImageList imgKucuk;

        private TableLayoutPanel tlpSevk;
        private GroupBox grpMusaitEkipler;
        private ListView lvwEkipler;

        private FlowLayoutPanel flpAktarim;
        private Button btnListeyeEkle;
        private Button btnListedenCikar;
        private Button btnSonuGeriAl;
        private Button btnListeyiBosalt;

        private GroupBox grpSevkListesi;
        private ListBox lstSevkListesi;

        private Panel pnlAlt;
        private Label lblSevkBilgi;
        private FlowLayoutPanel flpAltButonlar;
        private Button btnSevkiKaydet;
        private Button btnKapat;

        private ToolTip toolTip1;
    }
}
