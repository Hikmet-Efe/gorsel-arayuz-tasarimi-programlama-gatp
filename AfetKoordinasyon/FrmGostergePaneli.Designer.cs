using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AfetKoordinasyon
{
    partial class FrmGostergePaneli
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

            ChartArea caTur = new ChartArea();
            Legend lgTur = new Legend();
            Series srTur = new Series();
            Title ttlTur = new Title();

            ChartArea caAy = new ChartArea();
            Legend lgAy = new Legend();
            Series srAy = new Series();
            Title ttlAy = new Title();

            ChartArea caDurum = new ChartArea();
            Legend lgDurum = new Legend();
            Series srDurum = new Series();
            Title ttlDurum = new Title();

            ChartArea caStok = new ChartArea();
            Legend lgStok = new Legend();
            Series srStok = new Series();
            Title ttlStok = new Title();

            this.tlpKpi = new TableLayoutPanel();
            this.pnlToplamOlay = new Panel();
            this.lblToplamOlayBaslik = new Label();
            this.lblToplamOlayDeger = new Label();
            this.pnlBuAy = new Panel();
            this.lblBuAyBaslik = new Label();
            this.lblBuAyDeger = new Label();
            this.pnlEnSikTur = new Panel();
            this.lblEnSikTurBaslik = new Label();
            this.lblEnSikTurDeger = new Label();
            this.pnlKritikStok = new Panel();
            this.lblKritikStokBaslik = new Label();
            this.lblKritikStokDeger = new Label();

            this.tlpGrafik = new TableLayoutPanel();
            this.chartTur = new Chart();
            this.chartAy = new Chart();
            this.chartDurum = new Chart();
            this.chartStokKategori = new Chart();

            this.pnlAlt = new Panel();
            this.lblPanelDurum = new Label();
            this.pnlAltButonlar = new Panel();
            this.btnYenile = new Button();
            this.btnKapat = new Button();

            this.toolTip1 = new ToolTip(this.components);

            this.tlpKpi.SuspendLayout();
            this.pnlToplamOlay.SuspendLayout();
            this.pnlBuAy.SuspendLayout();
            this.pnlEnSikTur.SuspendLayout();
            this.pnlKritikStok.SuspendLayout();
            this.tlpGrafik.SuspendLayout();
            ((ISupportInitialize)(this.chartTur)).BeginInit();
            ((ISupportInitialize)(this.chartAy)).BeginInit();
            ((ISupportInitialize)(this.chartDurum)).BeginInit();
            ((ISupportInitialize)(this.chartStokKategori)).BeginInit();
            this.pnlAlt.SuspendLayout();
            this.pnlAltButonlar.SuspendLayout();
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
            // tlpKpi (Hafta 13: Üstte 4 KPI kartı, Dock = Top)
            // 
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpKpi.Controls.Add(this.pnlToplamOlay, 0, 0);
            this.tlpKpi.Controls.Add(this.pnlBuAy, 1, 0);
            this.tlpKpi.Controls.Add(this.pnlEnSikTur, 2, 0);
            this.tlpKpi.Controls.Add(this.pnlKritikStok, 3, 0);
            this.tlpKpi.Dock = DockStyle.Top;
            this.tlpKpi.Location = new Point(12, 12);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpKpi.Size = new Size(1116, 108);
            this.tlpKpi.TabIndex = 0;

            // 
            // pnlToplamOlay
            // 
            this.pnlToplamOlay.BackColor = Color.White;
            this.pnlToplamOlay.BorderStyle = BorderStyle.FixedSingle;
            this.pnlToplamOlay.Controls.Add(this.lblToplamOlayDeger);
            this.pnlToplamOlay.Controls.Add(this.lblToplamOlayBaslik);
            this.pnlToplamOlay.Dock = DockStyle.Fill;
            this.pnlToplamOlay.Location = new Point(0, 0);
            this.pnlToplamOlay.Margin = new Padding(0, 0, 6, 0);
            this.pnlToplamOlay.Name = "pnlToplamOlay";
            this.pnlToplamOlay.Padding = new Padding(12, 6, 12, 6);
            this.pnlToplamOlay.Size = new Size(273, 108);
            this.pnlToplamOlay.TabIndex = 0;
            this.toolTip1.SetToolTip(this.pnlToplamOlay, "KPI 1: Veritabanındaki toplam kayıtlı afet olayı sayısı.");

            // 
            // lblToplamOlayBaslik
            // 
            this.lblToplamOlayBaslik.AutoSize = false;
            this.lblToplamOlayBaslik.Dock = DockStyle.Top;
            this.lblToplamOlayBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblToplamOlayBaslik.ForeColor = Color.DimGray;
            this.lblToplamOlayBaslik.Location = new Point(12, 6);
            this.lblToplamOlayBaslik.Name = "lblToplamOlayBaslik";
            this.lblToplamOlayBaslik.Size = new Size(247, 36);
            this.lblToplamOlayBaslik.TabIndex = 0;
            this.lblToplamOlayBaslik.Text = "Toplam kaç afet olayı kayıtlı?";
            this.lblToplamOlayBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblToplamOlayDeger
            // 
            this.lblToplamOlayDeger.AutoSize = false;
            this.lblToplamOlayDeger.Dock = DockStyle.Fill;
            this.lblToplamOlayDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblToplamOlayDeger.ForeColor = Color.FromArgb(24, 58, 97);
            this.lblToplamOlayDeger.Location = new Point(12, 42);
            this.lblToplamOlayDeger.Name = "lblToplamOlayDeger";
            this.lblToplamOlayDeger.Size = new Size(247, 58);
            this.lblToplamOlayDeger.TabIndex = 1;
            this.lblToplamOlayDeger.Text = "0";
            this.lblToplamOlayDeger.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlBuAy
            // 
            this.pnlBuAy.BackColor = Color.White;
            this.pnlBuAy.BorderStyle = BorderStyle.FixedSingle;
            this.pnlBuAy.Controls.Add(this.lblBuAyDeger);
            this.pnlBuAy.Controls.Add(this.lblBuAyBaslik);
            this.pnlBuAy.Dock = DockStyle.Fill;
            this.pnlBuAy.Location = new Point(283, 0);
            this.pnlBuAy.Margin = new Padding(4, 0, 4, 0);
            this.pnlBuAy.Name = "pnlBuAy";
            this.pnlBuAy.Padding = new Padding(12, 6, 12, 6);
            this.pnlBuAy.Size = new Size(271, 108);
            this.pnlBuAy.TabIndex = 1;
            this.toolTip1.SetToolTip(this.pnlBuAy, "KPI 2: İçinde bulunulan ay (yyyy-MM) içinde bildirilen afet olayları.");

            // 
            // lblBuAyBaslik
            // 
            this.lblBuAyBaslik.AutoSize = false;
            this.lblBuAyBaslik.Dock = DockStyle.Top;
            this.lblBuAyBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblBuAyBaslik.ForeColor = Color.DimGray;
            this.lblBuAyBaslik.Location = new Point(12, 6);
            this.lblBuAyBaslik.Name = "lblBuAyBaslik";
            this.lblBuAyBaslik.Size = new Size(245, 36);
            this.lblBuAyBaslik.TabIndex = 0;
            this.lblBuAyBaslik.Text = "Bu ay kaç afet bildirildi?";
            this.lblBuAyBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblBuAyDeger
            // 
            this.lblBuAyDeger.AutoSize = false;
            this.lblBuAyDeger.Dock = DockStyle.Fill;
            this.lblBuAyDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblBuAyDeger.ForeColor = Color.Firebrick;
            this.lblBuAyDeger.Location = new Point(12, 42);
            this.lblBuAyDeger.Name = "lblBuAyDeger";
            this.lblBuAyDeger.Size = new Size(245, 58);
            this.lblBuAyDeger.TabIndex = 1;
            this.lblBuAyDeger.Text = "0";
            this.lblBuAyDeger.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlEnSikTur
            // 
            this.pnlEnSikTur.BackColor = Color.White;
            this.pnlEnSikTur.BorderStyle = BorderStyle.FixedSingle;
            this.pnlEnSikTur.Controls.Add(this.lblEnSikTurDeger);
            this.pnlEnSikTur.Controls.Add(this.lblEnSikTurBaslik);
            this.pnlEnSikTur.Dock = DockStyle.Fill;
            this.pnlEnSikTur.Location = new Point(562, 0);
            this.pnlEnSikTur.Margin = new Padding(4, 0, 4, 0);
            this.pnlEnSikTur.Name = "pnlEnSikTur";
            this.pnlEnSikTur.Padding = new Padding(12, 6, 12, 6);
            this.pnlEnSikTur.Size = new Size(271, 108);
            this.pnlEnSikTur.TabIndex = 2;
            this.toolTip1.SetToolTip(this.pnlEnSikTur, "KPI 3: Kayıtlı olaylar içinde en sık tekrarlanan afet türü.");

            // 
            // lblEnSikTurBaslik
            // 
            this.lblEnSikTurBaslik.AutoSize = false;
            this.lblEnSikTurBaslik.Dock = DockStyle.Top;
            this.lblEnSikTurBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblEnSikTurBaslik.ForeColor = Color.DimGray;
            this.lblEnSikTurBaslik.Location = new Point(12, 6);
            this.lblEnSikTurBaslik.Name = "lblEnSikTurBaslik";
            this.lblEnSikTurBaslik.Size = new Size(245, 36);
            this.lblEnSikTurBaslik.TabIndex = 0;
            this.lblEnSikTurBaslik.Text = "En sık görülen afet türü?";
            this.lblEnSikTurBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblEnSikTurDeger
            // 
            this.lblEnSikTurDeger.AutoSize = false;
            this.lblEnSikTurDeger.Dock = DockStyle.Fill;
            this.lblEnSikTurDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblEnSikTurDeger.ForeColor = Color.FromArgb(24, 58, 97);
            this.lblEnSikTurDeger.Location = new Point(12, 42);
            this.lblEnSikTurDeger.Name = "lblEnSikTurDeger";
            this.lblEnSikTurDeger.Size = new Size(245, 58);
            this.lblEnSikTurDeger.TabIndex = 1;
            this.lblEnSikTurDeger.Text = "-";
            this.lblEnSikTurDeger.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlKritikStok
            // 
            this.pnlKritikStok.BackColor = Color.White;
            this.pnlKritikStok.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKritikStok.Controls.Add(this.lblKritikStokDeger);
            this.pnlKritikStok.Controls.Add(this.lblKritikStokBaslik);
            this.pnlKritikStok.Dock = DockStyle.Fill;
            this.pnlKritikStok.Location = new Point(843, 0);
            this.pnlKritikStok.Margin = new Padding(6, 0, 0, 0);
            this.pnlKritikStok.Name = "pnlKritikStok";
            this.pnlKritikStok.Padding = new Padding(12, 6, 12, 6);
            this.pnlKritikStok.Size = new Size(273, 108);
            this.pnlKritikStok.TabIndex = 3;
            this.toolTip1.SetToolTip(this.pnlKritikStok, "KPI 4: Depo miktarı kritik eşiğin altında veya eşit olan yardım kaynakları.");

            // 
            // lblKritikStokBaslik
            // 
            this.lblKritikStokBaslik.AutoSize = false;
            this.lblKritikStokBaslik.Dock = DockStyle.Top;
            this.lblKritikStokBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblKritikStokBaslik.ForeColor = Color.DimGray;
            this.lblKritikStokBaslik.Location = new Point(12, 6);
            this.lblKritikStokBaslik.Name = "lblKritikStokBaslik";
            this.lblKritikStokBaslik.Size = new Size(247, 36);
            this.lblKritikStokBaslik.TabIndex = 0;
            this.lblKritikStokBaslik.Text = "Kritik eşikte kaç kaynak var?";
            this.lblKritikStokBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblKritikStokDeger
            // 
            this.lblKritikStokDeger.AutoSize = false;
            this.lblKritikStokDeger.Dock = DockStyle.Fill;
            this.lblKritikStokDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblKritikStokDeger.ForeColor = Color.SaddleBrown;
            this.lblKritikStokDeger.Location = new Point(12, 42);
            this.lblKritikStokDeger.Name = "lblKritikStokDeger";
            this.lblKritikStokDeger.Size = new Size(247, 58);
            this.lblKritikStokDeger.TabIndex = 1;
            this.lblKritikStokDeger.Text = "0";
            this.lblKritikStokDeger.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // tlpGrafik (Hafta 13: Altta 2x2 grafik ızgarası, Dock = Fill, Bring to Front)
            // 
            this.tlpGrafik.ColumnCount = 2;
            this.tlpGrafik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpGrafik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpGrafik.Controls.Add(this.chartTur, 0, 0);
            this.tlpGrafik.Controls.Add(this.chartAy, 1, 0);
            this.tlpGrafik.Controls.Add(this.chartDurum, 0, 1);
            this.tlpGrafik.Controls.Add(this.chartStokKategori, 1, 1);
            this.tlpGrafik.Dock = DockStyle.Fill;
            this.tlpGrafik.Location = new Point(12, 120);
            this.tlpGrafik.Name = "tlpGrafik";
            this.tlpGrafik.Padding = new Padding(0, 10, 0, 10);
            this.tlpGrafik.RowCount = 2;
            this.tlpGrafik.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.tlpGrafik.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.tlpGrafik.Size = new Size(1116, 560);
            this.tlpGrafik.TabIndex = 1;

            // 
            // chartTur (Sol Üst — Sütun Grafik: Karşılaştırma, AxisY.Minimum = 0, 3B kapalı, tek renk)
            // 
            caTur.Area3DStyle.Enable3D = false;
            caTur.AxisX.Interval = 1D;
            caTur.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            caTur.AxisX.MajorGrid.Enabled = false;
            caTur.AxisY.Minimum = 0D;
            caTur.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 234, 240);
            caTur.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            caTur.Name = "ChartArea1";
            this.chartTur.ChartAreas.Add(caTur);
            lgTur.Enabled = false;
            lgTur.Name = "Legend1";
            this.chartTur.Legends.Add(lgTur);
            srTur.ChartArea = "ChartArea1";
            srTur.ChartType = SeriesChartType.Column;
            srTur.Color = Color.FromArgb(24, 58, 97);
            srTur.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            srTur.IsValueShownAsLabel = true;
            srTur.Legend = "Legend1";
            srTur.Name = "Olay";
            this.chartTur.Series.Add(srTur);
            ttlTur.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            ttlTur.ForeColor = Color.FromArgb(24, 58, 97);
            ttlTur.Name = "Title1";
            ttlTur.Text = "Afet türlerine göre olay sayısı";
            this.chartTur.Titles.Add(ttlTur);
            this.chartTur.BackColor = Color.White;
            this.chartTur.BorderlineColor = Color.FromArgb(210, 218, 226);
            this.chartTur.BorderlineDashStyle = ChartDashStyle.Solid;
            this.chartTur.BorderlineWidth = 1;
            this.chartTur.Dock = DockStyle.Fill;
            this.chartTur.Location = new Point(0, 10);
            this.chartTur.Margin = new Padding(0, 0, 5, 5);
            this.chartTur.Name = "chartTur";
            this.chartTur.Size = new Size(553, 265);
            this.chartTur.TabIndex = 0;
            this.toolTip1.SetToolTip(this.chartTur, "Afet türlerine göre kayıtlı olay sayılarının sütun karşılaştırması.");

            // 
            // chartAy (Sağ Üst — Çizgi Grafik: Zaman Eğilimi, yyyy-MM soldan sağa, 3B kapalı)
            // 
            caAy.Area3DStyle.Enable3D = false;
            caAy.AxisX.Interval = 1D;
            caAy.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            caAy.AxisX.MajorGrid.Enabled = false;
            caAy.AxisY.Minimum = 0D;
            caAy.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 234, 240);
            caAy.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            caAy.Name = "ChartArea1";
            this.chartAy.ChartAreas.Add(caAy);
            lgAy.Enabled = false;
            lgAy.Name = "Legend1";
            this.chartAy.Legends.Add(lgAy);
            srAy.BorderWidth = 3;
            srAy.ChartArea = "ChartArea1";
            srAy.ChartType = SeriesChartType.Line;
            srAy.Color = Color.FromArgb(24, 58, 97);
            srAy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            srAy.IsValueShownAsLabel = true;
            srAy.Legend = "Legend1";
            srAy.MarkerSize = 8;
            srAy.MarkerStyle = MarkerStyle.Circle;
            srAy.Name = "Aylık Olay";
            this.chartAy.Series.Add(srAy);
            ttlAy.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            ttlAy.ForeColor = Color.FromArgb(24, 58, 97);
            ttlAy.Name = "Title1";
            ttlAy.Text = "Aylara göre afet olayı eğilimi";
            this.chartAy.Titles.Add(ttlAy);
            this.chartAy.BackColor = Color.White;
            this.chartAy.BorderlineColor = Color.FromArgb(210, 218, 226);
            this.chartAy.BorderlineDashStyle = ChartDashStyle.Solid;
            this.chartAy.BorderlineWidth = 1;
            this.chartAy.Dock = DockStyle.Fill;
            this.chartAy.Location = new Point(563, 10);
            this.chartAy.Margin = new Padding(5, 0, 0, 5);
            this.chartAy.Name = "chartAy";
            this.chartAy.Size = new Size(553, 265);
            this.chartAy.TabIndex = 1;
            this.toolTip1.SetToolTip(this.chartAy, "Aylara göre afet olaylarının kronolojik eğilimi.");

            // 
            // chartDurum (Sol Alt — Pasta Grafik: 4 durum dilimi <= 5, 3B kapalı, Legend sağda)
            // 
            caDurum.Area3DStyle.Enable3D = false;
            caDurum.Name = "ChartArea1";
            this.chartDurum.ChartAreas.Add(caDurum);
            lgDurum.Alignment = StringAlignment.Center;
            lgDurum.Docking = Docking.Right;
            lgDurum.Enabled = true;
            lgDurum.Font = new Font("Segoe UI", 9F);
            lgDurum.Name = "Legend1";
            this.chartDurum.Legends.Add(lgDurum);
            srDurum.ChartArea = "ChartArea1";
            srDurum.ChartType = SeriesChartType.Pie;
            srDurum.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            srDurum.IsValueShownAsLabel = true;
            srDurum.Label = "#VALX (#PERCENT{P0})";
            srDurum.Legend = "Legend1";
            srDurum.LegendText = "#VALX (#VALY)";
            srDurum.Name = "Durum";
            this.chartDurum.Series.Add(srDurum);
            ttlDurum.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            ttlDurum.ForeColor = Color.FromArgb(24, 58, 97);
            ttlDurum.Name = "Title1";
            ttlDurum.Text = "Olayların durumlara göre payı";
            this.chartDurum.Titles.Add(ttlDurum);
            this.chartDurum.BackColor = Color.White;
            this.chartDurum.BorderlineColor = Color.FromArgb(210, 218, 226);
            this.chartDurum.BorderlineDashStyle = ChartDashStyle.Solid;
            this.chartDurum.BorderlineWidth = 1;
            this.chartDurum.Dock = DockStyle.Fill;
            this.chartDurum.Location = new Point(0, 285);
            this.chartDurum.Margin = new Padding(0, 5, 5, 0);
            this.chartDurum.Name = "chartDurum";
            this.chartDurum.Size = new Size(553, 265);
            this.chartDurum.TabIndex = 2;
            this.toolTip1.SetToolTip(this.chartDurum, "Afet olaylarının güncel müdahale durumlarına göre oransal dağılımı.");

            // 
            // chartStokKategori (Sağ Alt — Yatay Çubuk Grafik: Uzun kategori adları, AxisY.Minimum = 0, 3B kapalı)
            // 
            caStok.Area3DStyle.Enable3D = false;
            caStok.AxisX.Interval = 1D;
            caStok.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            caStok.AxisX.MajorGrid.Enabled = false;
            caStok.AxisY.Minimum = 0D;
            caStok.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 234, 240);
            caStok.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            caStok.Name = "ChartArea1";
            this.chartStokKategori.ChartAreas.Add(caStok);
            lgStok.Enabled = false;
            lgStok.Name = "Legend1";
            this.chartStokKategori.Legends.Add(lgStok);
            srStok.ChartArea = "ChartArea1";
            srStok.ChartType = SeriesChartType.Bar;
            srStok.Color = Color.FromArgb(24, 58, 97);
            srStok.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            srStok.IsValueShownAsLabel = true;
            srStok.Legend = "Legend1";
            srStok.Name = "Stok Değeri";
            this.chartStokKategori.Series.Add(srStok);
            ttlStok.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            ttlStok.ForeColor = Color.FromArgb(24, 58, 97);
            ttlStok.Name = "Title1";
            ttlStok.Text = "Kategorilere göre toplam stok değeri (bin TL)";
            this.chartStokKategori.Titles.Add(ttlStok);
            this.chartStokKategori.BackColor = Color.White;
            this.chartStokKategori.BorderlineColor = Color.FromArgb(210, 218, 226);
            this.chartStokKategori.BorderlineDashStyle = ChartDashStyle.Solid;
            this.chartStokKategori.BorderlineWidth = 1;
            this.chartStokKategori.Dock = DockStyle.Fill;
            this.chartStokKategori.Location = new Point(563, 285);
            this.chartStokKategori.Margin = new Padding(5, 5, 0, 0);
            this.chartStokKategori.Name = "chartStokKategori";
            this.chartStokKategori.Size = new Size(553, 265);
            this.chartStokKategori.TabIndex = 3;
            this.toolTip1.SetToolTip(this.chartStokKategori, "Yardım kaynağı kategorilerinin toplam stok maliyeti (bin TL).");

            // 
            // pnlAlt (Dock = Bottom, Height = 48)
            // Dock Z-sırası: Fill (lblPanelDurum) -> Right (pnlAltButonlar)
            // 
            this.pnlAlt.Controls.Add(this.lblPanelDurum);
            this.pnlAlt.Controls.Add(this.pnlAltButonlar);
            this.pnlAlt.Dock = DockStyle.Bottom;
            this.pnlAlt.Location = new Point(12, 680);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new Size(1116, 48);
            this.pnlAlt.TabIndex = 2;

            // 
            // lblPanelDurum
            // 
            this.lblPanelDurum.AutoSize = false;
            this.lblPanelDurum.Dock = DockStyle.Fill;
            this.lblPanelDurum.ForeColor = Color.DimGray;
            this.lblPanelDurum.Location = new Point(0, 0);
            this.lblPanelDurum.Name = "lblPanelDurum";
            this.lblPanelDurum.Size = new Size(904, 48);
            this.lblPanelDurum.TabIndex = 0;
            this.lblPanelDurum.Text = "Gösterge paneli yükleniyor...";
            this.lblPanelDurum.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlAltButonlar
            // 
            this.pnlAltButonlar.Controls.Add(this.btnYenile);
            this.pnlAltButonlar.Controls.Add(this.btnKapat);
            this.pnlAltButonlar.Dock = DockStyle.Right;
            this.pnlAltButonlar.Location = new Point(904, 0);
            this.pnlAltButonlar.Name = "pnlAltButonlar";
            this.pnlAltButonlar.Size = new Size(212, 48);
            this.pnlAltButonlar.TabIndex = 1;

            // 
            // btnYenile
            // 
            this.btnYenile.Location = new Point(6, 8);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new Size(96, 32);
            this.btnYenile.TabIndex = 0;
            this.btnYenile.Text = "&Yenile";
            this.toolTip1.SetToolTip(this.btnYenile, "Tüm KPI kutularını ve 4 grafiği veritabanından tazeler.");
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new EventHandler(this.btnYenile_Click);

            // 
            // btnKapat
            // 
            this.btnKapat.Location = new Point(110, 8);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(96, 32);
            this.btnKapat.TabIndex = 1;
            this.btnKapat.Text = "&Kapat";
            this.toolTip1.SetToolTip(this.btnKapat, "Gösterge panelini kapatır (Esc).");
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new EventHandler(this.btnKapat_Click);

            // 
            // FrmGostergePaneli
            // Dock Z-sırası (Hafta 8 & 13): Fill (tlpGrafik) EN ÖNDE -> Top (tlpKpi) -> Bottom (pnlAlt)
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.CancelButton = this.btnKapat;
            this.ClientSize = new Size(1140, 740);
            this.Controls.Add(this.tlpGrafik);
            this.Controls.Add(this.tlpKpi);
            this.Controls.Add(this.pnlAlt);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.MinimumSize = new Size(960, 640);
            this.Name = "FrmGostergePaneli";
            this.Padding = new Padding(12);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Gösterge Paneli — KPI ve Grafikler";
            this.Load += new EventHandler(this.FrmGostergePaneli_Load);

            this.tlpKpi.ResumeLayout(false);
            this.pnlToplamOlay.ResumeLayout(false);
            this.pnlBuAy.ResumeLayout(false);
            this.pnlEnSikTur.ResumeLayout(false);
            this.pnlKritikStok.ResumeLayout(false);
            this.tlpGrafik.ResumeLayout(false);
            ((ISupportInitialize)(this.chartTur)).EndInit();
            ((ISupportInitialize)(this.chartAy)).EndInit();
            ((ISupportInitialize)(this.chartDurum)).EndInit();
            ((ISupportInitialize)(this.chartStokKategori)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAltButonlar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKpi;
        private Panel pnlToplamOlay;
        private Label lblToplamOlayBaslik;
        private Label lblToplamOlayDeger;
        private Panel pnlBuAy;
        private Label lblBuAyBaslik;
        private Label lblBuAyDeger;
        private Panel pnlEnSikTur;
        private Label lblEnSikTurBaslik;
        private Label lblEnSikTurDeger;
        private Panel pnlKritikStok;
        private Label lblKritikStokBaslik;
        private Label lblKritikStokDeger;

        private TableLayoutPanel tlpGrafik;
        private Chart chartTur;
        private Chart chartAy;
        private Chart chartDurum;
        private Chart chartStokKategori;

        private Panel pnlAlt;
        private Label lblPanelDurum;
        private Panel pnlAltButonlar;
        private Button btnYenile;
        private Button btnKapat;

        private ToolTip toolTip1;
    }
}
