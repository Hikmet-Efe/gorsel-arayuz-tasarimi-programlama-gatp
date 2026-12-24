using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    partial class FrmAna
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

            this.mnuAna = new MenuStrip();
            this.mnuYonetim = new ToolStripMenuItem();
            this.mnuAfetOlaylari = new ToolStripMenuItem();
            this.mnuEkipler = new ToolStripMenuItem();
            this.mnuKaynaklar = new ToolStripMenuItem();
            this.mnuGorevlendirmeler = new ToolStripMenuItem();
            this.mnuSep1 = new ToolStripSeparator();
            this.mnuCikis = new ToolStripMenuItem();
            this.mnuOperasyon = new ToolStripMenuItem();
            this.mnuHizliSevk = new ToolStripMenuItem();
            this.mnuYenile = new ToolStripMenuItem();
            this.mnuGorunum = new ToolStripMenuItem();
            this.mnuYaziBoyutu = new ToolStripMenuItem();
            this.mnuOzetGoster = new ToolStripMenuItem();
            this.mnuGostergePaneli = new ToolStripMenuItem();
            this.mnuYardim = new ToolStripMenuItem();
            this.mnuKilavuz = new ToolStripMenuItem();
            this.mnuSep2 = new ToolStripSeparator();
            this.mnuHakkinda = new ToolStripMenuItem();

            this.stsDurum = new StatusStrip();
            this.lblDurum = new ToolStripStatusLabel();
            this.lblOzetSayilar = new ToolStripStatusLabel();
            this.lblTarih = new ToolStripStatusLabel();

            this.pnlIcerik = new Panel();
            this.pnlBaslik = new Panel();
            this.lblUygulamaBaslik = new Label();
            this.lblUygulamaAltBaslik = new Label();

            this.tlpOzetKartlar = new TableLayoutPanel();
            this.pnlKartOlay = new Panel();
            this.lblKartOlayBaslik = new Label();
            this.lblAktifOlaySayisi = new Label();
            this.pnlKartEkip = new Panel();
            this.lblKartEkipBaslik = new Label();
            this.lblMusaitEkipSayisi = new Label();
            this.pnlKartKaynak = new Panel();
            this.lblKartKaynakBaslik = new Label();
            this.lblKritikStokSayisi = new Label();
            this.pnlKartGorev = new Panel();
            this.lblKartGorevBaslik = new Label();
            this.lblAktifGorevSayisi = new Label();

            this.grpHizliErisim = new GroupBox();
            this.flpModuller = new FlowLayoutPanel();
            this.btnAfetOlaylari = new Button();
            this.btnEkipler = new Button();
            this.btnKaynaklar = new Button();
            this.btnGorevlendirmeler = new Button();
            this.btnHizliSevk = new Button();
            this.btnGostergePaneli = new Button();

            this.tlpAltBolum = new TableLayoutPanel();
            this.grpSonOlaylar = new GroupBox();
            this.dgvSonOlaylar = new DataGridView();
            this.grpDashboardHazirlik = new GroupBox();
            this.lblDashboardBilgi = new Label();
            this.btnPanelAc = new Button();

            this.toolTip1 = new ToolTip(this.components);

            this.mnuAna.SuspendLayout();
            this.stsDurum.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.pnlBaslik.SuspendLayout();
            this.tlpOzetKartlar.SuspendLayout();
            this.pnlKartOlay.SuspendLayout();
            this.pnlKartEkip.SuspendLayout();
            this.pnlKartKaynak.SuspendLayout();
            this.pnlKartGorev.SuspendLayout();
            this.grpHizliErisim.SuspendLayout();
            this.flpModuller.SuspendLayout();
            this.tlpAltBolum.SuspendLayout();
            this.grpSonOlaylar.SuspendLayout();
            ((ISupportInitialize)(this.dgvSonOlaylar)).BeginInit();
            this.grpDashboardHazirlik.SuspendLayout();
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
            // mnuAna
            // 
            this.mnuAna.Dock = DockStyle.Top;
            this.mnuAna.Items.AddRange(new ToolStripItem[]
            {
                this.mnuYonetim,
                this.mnuOperasyon,
                this.mnuGorunum,
                this.mnuYardim
            });
            this.mnuAna.Location = new Point(0, 0);
            this.mnuAna.Name = "mnuAna";
            this.mnuAna.Size = new Size(1060, 26);
            this.mnuAna.TabIndex = 0;
            this.mnuAna.Text = "Ana Menü";

            // 
            // mnuYonetim
            // 
            this.mnuYonetim.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuAfetOlaylari,
                this.mnuEkipler,
                this.mnuKaynaklar,
                this.mnuGorevlendirmeler,
                this.mnuSep1,
                this.mnuCikis
            });
            this.mnuYonetim.Name = "mnuYonetim";
            this.mnuYonetim.Size = new Size(68, 22);
            this.mnuYonetim.Text = "&Yönetim";

            // 
            // mnuAfetOlaylari
            // 
            this.mnuAfetOlaylari.Name = "mnuAfetOlaylari";
            this.mnuAfetOlaylari.ShortcutKeys = Keys.Control | Keys.D1;
            this.mnuAfetOlaylari.Size = new Size(240, 24);
            this.mnuAfetOlaylari.Text = "&Afet Olayları...";
            this.mnuAfetOlaylari.Click += new EventHandler(this.mnuAfetOlaylari_Click);

            // 
            // mnuEkipler
            // 
            this.mnuEkipler.Name = "mnuEkipler";
            this.mnuEkipler.ShortcutKeys = Keys.Control | Keys.D2;
            this.mnuEkipler.Size = new Size(240, 24);
            this.mnuEkipler.Text = "&Müdahale Ekipleri...";
            this.mnuEkipler.Click += new EventHandler(this.mnuEkipler_Click);

            // 
            // mnuKaynaklar
            // 
            this.mnuKaynaklar.Name = "mnuKaynaklar";
            this.mnuKaynaklar.ShortcutKeys = Keys.Control | Keys.D3;
            this.mnuKaynaklar.Size = new Size(240, 24);
            this.mnuKaynaklar.Text = "&Acil Yardım Kaynakları...";
            this.mnuKaynaklar.Click += new EventHandler(this.mnuKaynaklar_Click);

            // 
            // mnuGorevlendirmeler
            // 
            this.mnuGorevlendirmeler.Name = "mnuGorevlendirmeler";
            this.mnuGorevlendirmeler.ShortcutKeys = Keys.Control | Keys.D4;
            this.mnuGorevlendirmeler.Size = new Size(240, 24);
            this.mnuGorevlendirmeler.Text = "&Görevlendirmeler...";
            this.mnuGorevlendirmeler.Click += new EventHandler(this.mnuGorevlendirmeler_Click);

            // 
            // mnuSep1
            // 
            this.mnuSep1.Name = "mnuSep1";
            this.mnuSep1.Size = new Size(237, 6);

            // 
            // mnuCikis
            // 
            this.mnuCikis.Name = "mnuCikis";
            this.mnuCikis.ShortcutKeys = Keys.Control | Keys.Q;
            this.mnuCikis.Size = new Size(240, 24);
            this.mnuCikis.Text = "Çı&kış";
            this.mnuCikis.Click += new EventHandler(this.mnuCikis_Click);

            // 
            // mnuOperasyon
            // 
            this.mnuOperasyon.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuHizliSevk,
                this.mnuYenile
            });
            this.mnuOperasyon.Name = "mnuOperasyon";
            this.mnuOperasyon.Size = new Size(82, 22);
            this.mnuOperasyon.Text = "&Operasyon";

            // 
            // mnuHizliSevk
            // 
            this.mnuHizliSevk.Name = "mnuHizliSevk";
            this.mnuHizliSevk.ShortcutKeys = Keys.Control | Keys.S;
            this.mnuHizliSevk.Size = new Size(280, 24);
            this.mnuHizliSevk.Text = "&Hızlı Ekip Sevk (Sürükle-Bırak)...";
            this.mnuHizliSevk.Click += new EventHandler(this.mnuHizliSevk_Click);

            // 
            // mnuYenile
            // 
            this.mnuYenile.Name = "mnuYenile";
            this.mnuYenile.ShortcutKeys = Keys.F5;
            this.mnuYenile.Size = new Size(280, 24);
            this.mnuYenile.Text = "Özet Bilgileri &Yenile";
            this.mnuYenile.Click += new EventHandler(this.mnuYenile_Click);

            // 
            // mnuGorunum
            // 
            this.mnuGorunum.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuYaziBoyutu,
                this.mnuOzetGoster,
                this.mnuGostergePaneli
            });
            this.mnuGorunum.Name = "mnuGorunum";
            this.mnuGorunum.Size = new Size(74, 22);
            this.mnuGorunum.Text = "&Görünüm";

            // 
            // mnuYaziBoyutu
            // 
            this.mnuYaziBoyutu.Name = "mnuYaziBoyutu";
            this.mnuYaziBoyutu.Size = new Size(260, 24);
            this.mnuYaziBoyutu.Text = "&Yazı Boyutu...";
            this.mnuYaziBoyutu.Click += new EventHandler(this.mnuYaziBoyutu_Click);

            // 
            // mnuGostergePaneli (Hafta 13: Canlı KPI kartları ve 4 grafikli gösterge paneli)
            // 
            this.mnuGostergePaneli.Enabled = true;
            this.mnuGostergePaneli.Name = "mnuGostergePaneli";
            this.mnuGostergePaneli.ShortcutKeys = Keys.Control | Keys.G;
            this.mnuGostergePaneli.Size = new Size(260, 24);
            this.mnuGostergePaneli.Text = "Gösterge &Paneli...";
            this.mnuGostergePaneli.Click += new EventHandler(this.mnuGostergePaneli_Click);

            // 
            // mnuOzetGoster
            // 
            this.mnuOzetGoster.Checked = true;
            this.mnuOzetGoster.CheckOnClick = true;
            this.mnuOzetGoster.CheckState = CheckState.Checked;
            this.mnuOzetGoster.Name = "mnuOzetGoster";
            this.mnuOzetGoster.Size = new Size(210, 24);
            this.mnuOzetGoster.Text = "Özet Kartları &Göster";
            this.mnuOzetGoster.CheckedChanged += new EventHandler(this.mnuOzetGoster_CheckedChanged);

            // 
            // mnuYardim
            // 
            this.mnuYardim.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuKilavuz,
                this.mnuSep2,
                this.mnuHakkinda
            });
            this.mnuYardim.Name = "mnuYardim";
            this.mnuYardim.Size = new Size(60, 22);
            this.mnuYardim.Text = "Yar&dım";

            // 
            // mnuKilavuz
            // 
            this.mnuKilavuz.Name = "mnuKilavuz";
            this.mnuKilavuz.ShortcutKeys = Keys.F1;
            this.mnuKilavuz.Size = new Size(210, 24);
            this.mnuKilavuz.Text = "&Kullanım Kılavuzu...";
            this.mnuKilavuz.Click += new EventHandler(this.mnuKilavuz_Click);

            // 
            // mnuSep2
            // 
            this.mnuSep2.Name = "mnuSep2";
            this.mnuSep2.Size = new Size(207, 6);

            // 
            // mnuHakkinda
            // 
            this.mnuHakkinda.Name = "mnuHakkinda";
            this.mnuHakkinda.Size = new Size(210, 24);
            this.mnuHakkinda.Text = "&Hakkında...";
            this.mnuHakkinda.Click += new EventHandler(this.mnuHakkinda_Click);

            // 
            // stsDurum
            // 
            this.stsDurum.Dock = DockStyle.Bottom;
            this.stsDurum.Items.AddRange(new ToolStripItem[]
            {
                this.lblDurum,
                this.lblOzetSayilar,
                this.lblTarih
            });
            this.stsDurum.Location = new Point(0, 656);
            this.stsDurum.Name = "stsDurum";
            this.stsDurum.Size = new Size(1060, 24);
            this.stsDurum.TabIndex = 2;
            this.stsDurum.Text = "Durum Çubuğu";

            // 
            // lblDurum
            // 
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new Size(920, 19);
            this.lblDurum.Spring = true;
            this.lblDurum.Text = "Hazır";
            this.lblDurum.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblOzetSayilar
            // 
            this.lblOzetSayilar.BorderSides = ToolStripStatusLabelBorderSides.Left;
            this.lblOzetSayilar.Name = "lblOzetSayilar";
            this.lblOzetSayilar.Size = new Size(80, 19);
            this.lblOzetSayilar.Text = "Özet yükleniyor...";

            // 
            // lblTarih
            // 
            this.lblTarih.BorderSides = ToolStripStatusLabelBorderSides.Left;
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new Size(45, 19);
            this.lblTarih.Text = "";

            // 
            // pnlBaslik
            // 
            this.pnlBaslik.BackColor = Color.FromArgb(24, 58, 97);
            this.pnlBaslik.Controls.Add(this.lblUygulamaAltBaslik);
            this.pnlBaslik.Controls.Add(this.lblUygulamaBaslik);
            this.pnlBaslik.Dock = DockStyle.Top;
            this.pnlBaslik.Location = new Point(16, 16);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Padding = new Padding(16, 10, 16, 10);
            this.pnlBaslik.Size = new Size(1028, 76);
            this.pnlBaslik.TabIndex = 0;

            // 
            // lblUygulamaBaslik
            // 
            this.lblUygulamaBaslik.AutoSize = true;
            this.lblUygulamaBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblUygulamaBaslik.ForeColor = Color.White;
            this.lblUygulamaBaslik.Location = new Point(16, 10);
            this.lblUygulamaBaslik.Name = "lblUygulamaBaslik";
            this.lblUygulamaBaslik.Size = new Size(412, 25);
            this.lblUygulamaBaslik.TabIndex = 0;
            this.lblUygulamaBaslik.Text = "Afet ve Acil Durum Koordinasyon Sistemi";

            // 
            // lblUygulamaAltBaslik
            // 
            this.lblUygulamaAltBaslik.AutoSize = true;
            this.lblUygulamaAltBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblUygulamaAltBaslik.ForeColor = Color.FromArgb(215, 228, 242);
            this.lblUygulamaAltBaslik.Location = new Point(18, 42);
            this.lblUygulamaAltBaslik.Name = "lblUygulamaAltBaslik";
            this.lblUygulamaAltBaslik.Size = new Size(446, 17);
            this.lblUygulamaAltBaslik.TabIndex = 1;
            this.lblUygulamaAltBaslik.Text = "Olay Takibi, Müdahale Ekipleri, Stok Yönetimi ve Saha Görevlendirme Merkezi";

            // 
            // tlpOzetKartlar
            // 
            this.tlpOzetKartlar.ColumnCount = 4;
            this.tlpOzetKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpOzetKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpOzetKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpOzetKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpOzetKartlar.Controls.Add(this.pnlKartOlay, 0, 0);
            this.tlpOzetKartlar.Controls.Add(this.pnlKartEkip, 1, 0);
            this.tlpOzetKartlar.Controls.Add(this.pnlKartKaynak, 2, 0);
            this.tlpOzetKartlar.Controls.Add(this.pnlKartGorev, 3, 0);
            this.tlpOzetKartlar.Dock = DockStyle.Top;
            this.tlpOzetKartlar.Location = new Point(16, 92);
            this.tlpOzetKartlar.Name = "tlpOzetKartlar";
            this.tlpOzetKartlar.Padding = new Padding(0, 10, 0, 10);
            this.tlpOzetKartlar.RowCount = 1;
            this.tlpOzetKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpOzetKartlar.Size = new Size(1028, 108);
            this.tlpOzetKartlar.TabIndex = 1;

            // 
            // pnlKartOlay
            // 
            this.pnlKartOlay.BackColor = Color.White;
            this.pnlKartOlay.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKartOlay.Controls.Add(this.lblAktifOlaySayisi);
            this.pnlKartOlay.Controls.Add(this.lblKartOlayBaslik);
            this.pnlKartOlay.Dock = DockStyle.Fill;
            this.pnlKartOlay.Location = new Point(0, 10);
            this.pnlKartOlay.Margin = new Padding(0, 0, 8, 0);
            this.pnlKartOlay.Name = "pnlKartOlay";
            this.pnlKartOlay.Padding = new Padding(12, 8, 12, 8);
            this.pnlKartOlay.Size = new Size(249, 88);
            this.pnlKartOlay.TabIndex = 0;

            // 
            // lblKartOlayBaslik
            // 
            this.lblKartOlayBaslik.AutoSize = false;
            this.lblKartOlayBaslik.Dock = DockStyle.Top;
            this.lblKartOlayBaslik.ForeColor = Color.DimGray;
            this.lblKartOlayBaslik.Location = new Point(12, 8);
            this.lblKartOlayBaslik.Name = "lblKartOlayBaslik";
            this.lblKartOlayBaslik.Size = new Size(223, 22);
            this.lblKartOlayBaslik.TabIndex = 0;
            this.lblKartOlayBaslik.Text = "Aktif Afet Olayı";
            this.lblKartOlayBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblAktifOlaySayisi
            // 
            this.lblAktifOlaySayisi.AutoSize = false;
            this.lblAktifOlaySayisi.Dock = DockStyle.Fill;
            this.lblAktifOlaySayisi.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblAktifOlaySayisi.ForeColor = Color.Firebrick;
            this.lblAktifOlaySayisi.Location = new Point(12, 30);
            this.lblAktifOlaySayisi.Name = "lblAktifOlaySayisi";
            this.lblAktifOlaySayisi.Size = new Size(223, 48);
            this.lblAktifOlaySayisi.TabIndex = 1;
            this.lblAktifOlaySayisi.Text = "0";
            this.lblAktifOlaySayisi.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlKartEkip
            // 
            this.pnlKartEkip.BackColor = Color.White;
            this.pnlKartEkip.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKartEkip.Controls.Add(this.lblMusaitEkipSayisi);
            this.pnlKartEkip.Controls.Add(this.lblKartEkipBaslik);
            this.pnlKartEkip.Dock = DockStyle.Fill;
            this.pnlKartEkip.Location = new Point(261, 10);
            this.pnlKartEkip.Margin = new Padding(4, 0, 4, 0);
            this.pnlKartEkip.Name = "pnlKartEkip";
            this.pnlKartEkip.Padding = new Padding(12, 8, 12, 8);
            this.pnlKartEkip.Size = new Size(249, 88);
            this.pnlKartEkip.TabIndex = 1;

            // 
            // lblKartEkipBaslik
            // 
            this.lblKartEkipBaslik.AutoSize = false;
            this.lblKartEkipBaslik.Dock = DockStyle.Top;
            this.lblKartEkipBaslik.ForeColor = Color.DimGray;
            this.lblKartEkipBaslik.Location = new Point(12, 8);
            this.lblKartEkipBaslik.Name = "lblKartEkipBaslik";
            this.lblKartEkipBaslik.Size = new Size(223, 22);
            this.lblKartEkipBaslik.TabIndex = 0;
            this.lblKartEkipBaslik.Text = "Müsait Ekip";
            this.lblKartEkipBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblMusaitEkipSayisi
            // 
            this.lblMusaitEkipSayisi.AutoSize = false;
            this.lblMusaitEkipSayisi.Dock = DockStyle.Fill;
            this.lblMusaitEkipSayisi.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblMusaitEkipSayisi.ForeColor = Color.DarkGreen;
            this.lblMusaitEkipSayisi.Location = new Point(12, 30);
            this.lblMusaitEkipSayisi.Name = "lblMusaitEkipSayisi";
            this.lblMusaitEkipSayisi.Size = new Size(223, 48);
            this.lblMusaitEkipSayisi.TabIndex = 1;
            this.lblMusaitEkipSayisi.Text = "0";
            this.lblMusaitEkipSayisi.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlKartKaynak
            // 
            this.pnlKartKaynak.BackColor = Color.White;
            this.pnlKartKaynak.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKartKaynak.Controls.Add(this.lblKritikStokSayisi);
            this.pnlKartKaynak.Controls.Add(this.lblKartKaynakBaslik);
            this.pnlKartKaynak.Dock = DockStyle.Fill;
            this.pnlKartKaynak.Location = new Point(518, 10);
            this.pnlKartKaynak.Margin = new Padding(4, 0, 4, 0);
            this.pnlKartKaynak.Name = "pnlKartKaynak";
            this.pnlKartKaynak.Padding = new Padding(12, 8, 12, 8);
            this.pnlKartKaynak.Size = new Size(249, 88);
            this.pnlKartKaynak.TabIndex = 2;

            // 
            // lblKartKaynakBaslik
            // 
            this.lblKartKaynakBaslik.AutoSize = false;
            this.lblKartKaynakBaslik.Dock = DockStyle.Top;
            this.lblKartKaynakBaslik.ForeColor = Color.DimGray;
            this.lblKartKaynakBaslik.Location = new Point(12, 8);
            this.lblKartKaynakBaslik.Name = "lblKartKaynakBaslik";
            this.lblKartKaynakBaslik.Size = new Size(223, 22);
            this.lblKartKaynakBaslik.TabIndex = 0;
            this.lblKartKaynakBaslik.Text = "Kritik Stok Uyarısı";
            this.lblKartKaynakBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblKritikStokSayisi
            // 
            this.lblKritikStokSayisi.AutoSize = false;
            this.lblKritikStokSayisi.Dock = DockStyle.Fill;
            this.lblKritikStokSayisi.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblKritikStokSayisi.ForeColor = Color.SaddleBrown;
            this.lblKritikStokSayisi.Location = new Point(12, 30);
            this.lblKritikStokSayisi.Name = "lblKritikStokSayisi";
            this.lblKritikStokSayisi.Size = new Size(223, 48);
            this.lblKritikStokSayisi.TabIndex = 1;
            this.lblKritikStokSayisi.Text = "0";
            this.lblKritikStokSayisi.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlKartGorev
            // 
            this.pnlKartGorev.BackColor = Color.White;
            this.pnlKartGorev.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKartGorev.Controls.Add(this.lblAktifGorevSayisi);
            this.pnlKartGorev.Controls.Add(this.lblKartGorevBaslik);
            this.pnlKartGorev.Dock = DockStyle.Fill;
            this.pnlKartGorev.Location = new Point(779, 10);
            this.pnlKartGorev.Margin = new Padding(8, 0, 0, 0);
            this.pnlKartGorev.Name = "pnlKartGorev";
            this.pnlKartGorev.Padding = new Padding(12, 8, 12, 8);
            this.pnlKartGorev.Size = new Size(249, 88);
            this.pnlKartGorev.TabIndex = 3;

            // 
            // lblKartGorevBaslik
            // 
            this.lblKartGorevBaslik.AutoSize = false;
            this.lblKartGorevBaslik.Dock = DockStyle.Top;
            this.lblKartGorevBaslik.ForeColor = Color.DimGray;
            this.lblKartGorevBaslik.Location = new Point(12, 8);
            this.lblKartGorevBaslik.Name = "lblKartGorevBaslik";
            this.lblKartGorevBaslik.Size = new Size(223, 22);
            this.lblKartGorevBaslik.TabIndex = 0;
            this.lblKartGorevBaslik.Text = "Aktif Görevlendirme";
            this.lblKartGorevBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblAktifGorevSayisi
            // 
            this.lblAktifGorevSayisi.AutoSize = false;
            this.lblAktifGorevSayisi.Dock = DockStyle.Fill;
            this.lblAktifGorevSayisi.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblAktifGorevSayisi.ForeColor = Color.FromArgb(24, 58, 97);
            this.lblAktifGorevSayisi.Location = new Point(12, 30);
            this.lblAktifGorevSayisi.Name = "lblAktifGorevSayisi";
            this.lblAktifGorevSayisi.Size = new Size(223, 48);
            this.lblAktifGorevSayisi.TabIndex = 1;
            this.lblAktifGorevSayisi.Text = "0";
            this.lblAktifGorevSayisi.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // grpHizliErisim
            // 
            this.grpHizliErisim.Controls.Add(this.flpModuller);
            this.grpHizliErisim.Dock = DockStyle.Top;
            this.grpHizliErisim.Location = new Point(16, 200);
            this.grpHizliErisim.Name = "grpHizliErisim";
            this.grpHizliErisim.Padding = new Padding(10);
            this.grpHizliErisim.Size = new Size(1028, 82);
            this.grpHizliErisim.TabIndex = 2;
            this.grpHizliErisim.TabStop = false;
            this.grpHizliErisim.Text = "Hızlı İşlem Modülleri";

            // 
            // flpModuller
            // 
            this.flpModuller.AutoScroll = true;
            this.flpModuller.Controls.Add(this.btnAfetOlaylari);
            this.flpModuller.Controls.Add(this.btnEkipler);
            this.flpModuller.Controls.Add(this.btnKaynaklar);
            this.flpModuller.Controls.Add(this.btnGorevlendirmeler);
            this.flpModuller.Controls.Add(this.btnHizliSevk);
            this.flpModuller.Controls.Add(this.btnGostergePaneli);
            this.flpModuller.Dock = DockStyle.Fill;
            this.flpModuller.FlowDirection = FlowDirection.LeftToRight;
            this.flpModuller.Location = new Point(10, 24);
            this.flpModuller.Name = "flpModuller";
            this.flpModuller.Size = new Size(1008, 48);
            this.flpModuller.TabIndex = 0;
            this.flpModuller.WrapContents = false;

            // 
            // btnAfetOlaylari
            // 
            this.btnAfetOlaylari.Location = new Point(3, 3);
            this.btnAfetOlaylari.Margin = new Padding(3, 3, 8, 3);
            this.btnAfetOlaylari.Name = "btnAfetOlaylari";
            this.btnAfetOlaylari.Size = new Size(150, 38);
            this.btnAfetOlaylari.TabIndex = 0;
            this.btnAfetOlaylari.Text = "&Afet Olayları";
            this.toolTip1.SetToolTip(this.btnAfetOlaylari, "Afet olaylarını ekle, güncelle, sil ve filtrele (Ctrl+1).");
            this.btnAfetOlaylari.UseVisualStyleBackColor = true;
            this.btnAfetOlaylari.Click += new EventHandler(this.btnAfetOlaylari_Click);

            // 
            // btnEkipler
            // 
            this.btnEkipler.Location = new Point(164, 3);
            this.btnEkipler.Margin = new Padding(3, 3, 8, 3);
            this.btnEkipler.Name = "btnEkipler";
            this.btnEkipler.Size = new Size(150, 38);
            this.btnEkipler.TabIndex = 1;
            this.btnEkipler.Text = "&Müdahale Ekipleri";
            this.toolTip1.SetToolTip(this.btnEkipler, "Müdahale ekiplerini, uzmanlıklarını ve donanımlarını yönet (Ctrl+2).");
            this.btnEkipler.UseVisualStyleBackColor = true;
            this.btnEkipler.Click += new EventHandler(this.btnEkipler_Click);

            // 
            // btnKaynaklar
            // 
            this.btnKaynaklar.Location = new Point(325, 3);
            this.btnKaynaklar.Margin = new Padding(3, 3, 8, 3);
            this.btnKaynaklar.Name = "btnKaynaklar";
            this.btnKaynaklar.Size = new Size(150, 38);
            this.btnKaynaklar.TabIndex = 2;
            this.btnKaynaklar.Text = "&Yardım Kaynakları";
            this.toolTip1.SetToolTip(this.btnKaynaklar, "Acil yardım kaynakları ve kritik stok eşiklerini yönet (Ctrl+3).");
            this.btnKaynaklar.UseVisualStyleBackColor = true;
            this.btnKaynaklar.Click += new EventHandler(this.btnKaynaklar_Click);

            // 
            // btnGorevlendirmeler
            // 
            this.btnGorevlendirmeler.Location = new Point(486, 3);
            this.btnGorevlendirmeler.Margin = new Padding(3, 3, 8, 3);
            this.btnGorevlendirmeler.Name = "btnGorevlendirmeler";
            this.btnGorevlendirmeler.Size = new Size(150, 38);
            this.btnGorevlendirmeler.TabIndex = 3;
            this.btnGorevlendirmeler.Text = "&Görevlendirmeler";
            this.toolTip1.SetToolTip(this.btnGorevlendirmeler, "Olaylara ekip ve kaynak atamalarını yönet (Ctrl+4).");
            this.btnGorevlendirmeler.UseVisualStyleBackColor = true;
            this.btnGorevlendirmeler.Click += new EventHandler(this.btnGorevlendirmeler_Click);

            // 
            // btnHizliSevk
            // 
            this.btnHizliSevk.Location = new Point(647, 3);
            this.btnHizliSevk.Margin = new Padding(3, 3, 8, 3);
            this.btnHizliSevk.Name = "btnHizliSevk";
            this.btnHizliSevk.Size = new Size(150, 38);
            this.btnHizliSevk.TabIndex = 4;
            this.btnHizliSevk.Text = "&Hızlı Ekip Sevk";
            this.toolTip1.SetToolTip(this.btnHizliSevk, "Müsait ekipleri sürükle-bırak veya klavye ile hızlıca sevk et (Ctrl+S).");
            this.btnHizliSevk.UseVisualStyleBackColor = true;
            this.btnHizliSevk.Click += new EventHandler(this.btnHizliSevk_Click);

            // 
            // btnGostergePaneli
            // 
            this.btnGostergePaneli.Location = new Point(808, 3);
            this.btnGostergePaneli.Margin = new Padding(3, 3, 8, 3);
            this.btnGostergePaneli.Name = "btnGostergePaneli";
            this.btnGostergePaneli.Size = new Size(150, 38);
            this.btnGostergePaneli.TabIndex = 5;
            this.btnGostergePaneli.Text = "Gösterge &Paneli...";
            this.toolTip1.SetToolTip(this.btnGostergePaneli, "KPI kartları ve 4 canlı grafikli gösterge panelini aç (Ctrl+G).");
            this.btnGostergePaneli.UseVisualStyleBackColor = true;
            this.btnGostergePaneli.Click += new EventHandler(this.btnGostergePaneli_Click);

            // 
            // tlpAltBolum
            // 
            this.tlpAltBolum.ColumnCount = 2;
            this.tlpAltBolum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            this.tlpAltBolum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            this.tlpAltBolum.Controls.Add(this.grpSonOlaylar, 0, 0);
            this.tlpAltBolum.Controls.Add(this.grpDashboardHazirlik, 1, 0);
            this.tlpAltBolum.Dock = DockStyle.Fill;
            this.tlpAltBolum.Location = new Point(16, 282);
            this.tlpAltBolum.Name = "tlpAltBolum";
            this.tlpAltBolum.Padding = new Padding(0, 10, 0, 0);
            this.tlpAltBolum.RowCount = 1;
            this.tlpAltBolum.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpAltBolum.Size = new Size(1028, 332);
            this.tlpAltBolum.TabIndex = 3;

            // 
            // grpSonOlaylar
            // 
            this.grpSonOlaylar.Controls.Add(this.dgvSonOlaylar);
            this.grpSonOlaylar.Dock = DockStyle.Fill;
            this.grpSonOlaylar.Location = new Point(0, 10);
            this.grpSonOlaylar.Margin = new Padding(0, 0, 8, 0);
            this.grpSonOlaylar.Name = "grpSonOlaylar";
            this.grpSonOlaylar.Padding = new Padding(8);
            this.grpSonOlaylar.Size = new Size(670, 322);
            this.grpSonOlaylar.TabIndex = 0;
            this.grpSonOlaylar.TabStop = false;
            this.grpSonOlaylar.Text = "Aktif ve Güncel Afet Olayları (Çift Tık: Olay Yönetimi)";

            // 
            // dgvSonOlaylar
            // 
            this.dgvSonOlaylar.AllowUserToAddRows = false;
            this.dgvSonOlaylar.AllowUserToDeleteRows = false;
            alternatingStyle.BackColor = Color.FromArgb(248, 250, 252);
            this.dgvSonOlaylar.AlternatingRowsDefaultCellStyle = alternatingStyle;
            this.dgvSonOlaylar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSonOlaylar.BackgroundColor = Color.White;
            this.dgvSonOlaylar.BorderStyle = BorderStyle.FixedSingle;
            this.dgvSonOlaylar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSonOlaylar.Dock = DockStyle.Fill;
            this.dgvSonOlaylar.Location = new Point(8, 24);
            this.dgvSonOlaylar.MultiSelect = false;
            this.dgvSonOlaylar.Name = "dgvSonOlaylar";
            this.dgvSonOlaylar.ReadOnly = true;
            this.dgvSonOlaylar.RowHeadersVisible = false;
            this.dgvSonOlaylar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSonOlaylar.Size = new Size(654, 290);
            this.dgvSonOlaylar.TabIndex = 0;
            this.toolTip1.SetToolTip(this.dgvSonOlaylar, "Olay yönetimi ekranını açmak için herhangi bir satıra çift tıklayın.");
            this.dgvSonOlaylar.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvSonOlaylar_CellDoubleClick);

            // 
            // grpDashboardHazirlik
            // Dock Z-sırası: Fill (lblDashboardBilgi) -> Bottom (btnPanelAc)
            // 
            this.grpDashboardHazirlik.Controls.Add(this.lblDashboardBilgi);
            this.grpDashboardHazirlik.Controls.Add(this.btnPanelAc);
            this.grpDashboardHazirlik.Dock = DockStyle.Fill;
            this.grpDashboardHazirlik.Location = new Point(682, 10);
            this.grpDashboardHazirlik.Margin = new Padding(4, 0, 0, 0);
            this.grpDashboardHazirlik.Name = "grpDashboardHazirlik";
            this.grpDashboardHazirlik.Padding = new Padding(10);
            this.grpDashboardHazirlik.Size = new Size(346, 322);
            this.grpDashboardHazirlik.TabIndex = 1;
            this.grpDashboardHazirlik.TabStop = false;
            this.grpDashboardHazirlik.Text = "Gösterge Paneli ve Grafik Özeti (Hafta 13)";

            // 
            // lblDashboardBilgi
            // 
            this.lblDashboardBilgi.AutoSize = false;
            this.lblDashboardBilgi.Dock = DockStyle.Fill;
            this.lblDashboardBilgi.ForeColor = Color.DimGray;
            this.lblDashboardBilgi.Location = new Point(10, 26);
            this.lblDashboardBilgi.Name = "lblDashboardBilgi";
            this.lblDashboardBilgi.Size = new Size(326, 248);
            this.lblDashboardBilgi.TabIndex = 0;
            this.lblDashboardBilgi.Text = "Operasyon özet verileri yükleniyor...";
            this.lblDashboardBilgi.TextAlign = ContentAlignment.TopLeft;

            // 
            // btnPanelAc
            // 
            this.btnPanelAc.BackColor = Color.FromArgb(24, 58, 97);
            this.btnPanelAc.Dock = DockStyle.Bottom;
            this.btnPanelAc.FlatStyle = FlatStyle.Flat;
            this.btnPanelAc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnPanelAc.ForeColor = Color.White;
            this.btnPanelAc.Location = new Point(10, 274);
            this.btnPanelAc.Name = "btnPanelAc";
            this.btnPanelAc.Size = new Size(326, 38);
            this.btnPanelAc.TabIndex = 1;
            this.btnPanelAc.Text = "Gösterge Panelini Aç (KPI && Grafikler)...";
            this.toolTip1.SetToolTip(this.btnPanelAc, "4 KPI kartı ve 4 canlı grafikten oluşan Hafta 13 Gösterge Panelini açar (Ctrl+G).");
            this.btnPanelAc.UseVisualStyleBackColor = false;
            this.btnPanelAc.Click += new EventHandler(this.btnPanelAc_Click);

            // 
            // pnlIcerik
            // Dock sırası: önce Fill, sonra alttan üste Top kontroller (en son eklenen en üstte görünür)
            // 
            this.pnlIcerik.AutoScroll = true;
            this.pnlIcerik.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlIcerik.Controls.Add(this.tlpAltBolum);
            this.pnlIcerik.Controls.Add(this.grpHizliErisim);
            this.pnlIcerik.Controls.Add(this.tlpOzetKartlar);
            this.pnlIcerik.Controls.Add(this.pnlBaslik);
            this.pnlIcerik.Dock = DockStyle.Fill;
            this.pnlIcerik.Location = new Point(0, 26);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Padding = new Padding(16);
            this.pnlIcerik.Size = new Size(1060, 630);
            this.pnlIcerik.TabIndex = 1;

            // 
            // FrmAna
            // Dock Z-sırası: Fill (pnlIcerik) -> Bottom (stsDurum) -> Top (mnuAna)
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(1060, 680);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.stsDurum);
            this.Controls.Add(this.mnuAna);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MainMenuStrip = this.mnuAna;
            this.MinimumSize = new Size(880, 560);
            this.Name = "FrmAna";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Afet ve Acil Durum Koordinasyon Sistemi";
            this.FormClosing += new FormClosingEventHandler(this.FrmAna_FormClosing);
            this.Load += new EventHandler(this.FrmAna_Load);

            this.mnuAna.ResumeLayout(false);
            this.mnuAna.PerformLayout();
            this.stsDurum.ResumeLayout(false);
            this.stsDurum.PerformLayout();
            this.pnlIcerik.ResumeLayout(false);
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            this.tlpOzetKartlar.ResumeLayout(false);
            this.pnlKartOlay.ResumeLayout(false);
            this.pnlKartEkip.ResumeLayout(false);
            this.pnlKartKaynak.ResumeLayout(false);
            this.pnlKartGorev.ResumeLayout(false);
            this.grpHizliErisim.ResumeLayout(false);
            this.flpModuller.ResumeLayout(false);
            this.tlpAltBolum.ResumeLayout(false);
            this.grpSonOlaylar.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvSonOlaylar)).EndInit();
            this.grpDashboardHazirlik.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private MenuStrip mnuAna;
        private ToolStripMenuItem mnuYonetim;
        private ToolStripMenuItem mnuAfetOlaylari;
        private ToolStripMenuItem mnuEkipler;
        private ToolStripMenuItem mnuKaynaklar;
        private ToolStripMenuItem mnuGorevlendirmeler;
        private ToolStripSeparator mnuSep1;
        private ToolStripMenuItem mnuCikis;
        private ToolStripMenuItem mnuOperasyon;
        private ToolStripMenuItem mnuHizliSevk;
        private ToolStripMenuItem mnuYenile;
        private ToolStripMenuItem mnuGorunum;
        private ToolStripMenuItem mnuYaziBoyutu;
        private ToolStripMenuItem mnuOzetGoster;
        private ToolStripMenuItem mnuGostergePaneli;
        private ToolStripMenuItem mnuYardim;
        private ToolStripMenuItem mnuKilavuz;
        private ToolStripSeparator mnuSep2;
        private ToolStripMenuItem mnuHakkinda;

        private StatusStrip stsDurum;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblOzetSayilar;
        private ToolStripStatusLabel lblTarih;

        private Panel pnlIcerik;
        private Panel pnlBaslik;
        private Label lblUygulamaBaslik;
        private Label lblUygulamaAltBaslik;

        private TableLayoutPanel tlpOzetKartlar;
        private Panel pnlKartOlay;
        private Label lblKartOlayBaslik;
        private Label lblAktifOlaySayisi;
        private Panel pnlKartEkip;
        private Label lblKartEkipBaslik;
        private Label lblMusaitEkipSayisi;
        private Panel pnlKartKaynak;
        private Label lblKartKaynakBaslik;
        private Label lblKritikStokSayisi;
        private Panel pnlKartGorev;
        private Label lblKartGorevBaslik;
        private Label lblAktifGorevSayisi;

        private GroupBox grpHizliErisim;
        private FlowLayoutPanel flpModuller;
        private Button btnAfetOlaylari;
        private Button btnEkipler;
        private Button btnKaynaklar;
        private Button btnGorevlendirmeler;
        private Button btnHizliSevk;
        private Button btnGostergePaneli;

        private TableLayoutPanel tlpAltBolum;
        private GroupBox grpSonOlaylar;
        private DataGridView dgvSonOlaylar;
        private GroupBox grpDashboardHazirlik;
        private Label lblDashboardBilgi;
        private Button btnPanelAc;

        private ToolTip toolTip1;
    }
}
