using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Hafta 13 Gösterge Paneli ekranı:
    /// Üstte 4 soru-temelli KPI kartı (ExecuteScalar / Vt.Deger),
    /// altta 4 canlı grafik (Sütun, Çizgi, Pasta ve Yatay Çubuk — GROUP BY + Points.AddXY).
    /// </summary>
    public partial class FrmGostergePaneli : Form
    {
        public FrmGostergePaneli()
        {
            // Hafta 11 kuralı: Olay bağlantıları yalnızca FrmGostergePaneli.Designer.cs içindedir.
            InitializeComponent();
        }

        private void FrmGostergePaneli_Load(object sender, EventArgs e)
        {
            PaneliYukle();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            PaneliYukle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Tüm 4 KPI kutusunu ve 4 grafiği SQLite veritabanından canlı olarak doldurur.
        /// Her grafik yenilemeden önce Points.Clear() çağırarak noktaların katlanmasını önler.
        /// </summary>
        private void PaneliYukle()
        {
            // --- 1) KPI KUTULARI (ExecuteScalar -> Vt.Deger) ---

            // KPI 1: Toplam kaç afet olayı kayıtlı?
            int toplamOlay = Convert.ToInt32(Vt.Deger("SELECT COUNT(*) FROM AfetOlaylari") ?? 0);
            lblToplamOlayDeger.Text = toplamOlay.ToString();

            // KPI 2: Bu ay kaç afet bildirildi? ("2026-12-21" -> "2026-12")
            string buAy = DateTime.Now.ToString("yyyy-MM");
            int buAyOlay = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM AfetOlaylari WHERE substr(Tarih, 1, 7) = @ay",
                "@ay", buAy) ?? 0);
            lblBuAyDeger.Text = buAyOlay.ToString();

            // KPI 3: En sık görülen afet türü? (boş tabloda "-")
            object enSikObj = Vt.Deger(
                "SELECT OlayTuru FROM AfetOlaylari GROUP BY OlayTuru ORDER BY COUNT(*) DESC LIMIT 1");
            string enSikTur = enSikObj == null ? "-" : enSikObj.ToString();
            lblEnSikTurDeger.Text = enSikTur;
            lblEnSikTurDeger.Font = enSikTur.Length > 10
                ? new Font(Tema.YaziTipiAdi, 16F, FontStyle.Bold, GraphicsUnit.Point)
                : new Font(Tema.YaziTipiAdi, 22F, FontStyle.Bold, GraphicsUnit.Point);

            // KPI 4: Kritik eşikte kaç kaynak var? (> 0 ise SaddleBrown uyarı, 0 ise DarkGreen başarı)
            int kritikStok = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Kaynaklar WHERE Miktar <= KritikEsik") ?? 0);
            lblKritikStokDeger.Text = kritikStok.ToString();
            lblKritikStokDeger.ForeColor = kritikStok > 0 ? Tema.Uyari : Tema.Basari;

            // --- 2) GRAFİK 1 — Afet türlerine göre olay sayısı (Sütun Grafik) ---
            Series seriTur = chartTur.Series["Olay"];
            seriTur.Points.Clear();
            DataTable dtTur = Vt.Tablo(
                "SELECT OlayTuru, COUNT(*) AS Sayi " +
                "FROM AfetOlaylari " +
                "GROUP BY OlayTuru " +
                "ORDER BY Sayi DESC");
            foreach (DataRow r in dtTur.Rows)
            {
                seriTur.Points.AddXY(Convert.ToString(r["OlayTuru"]), Convert.ToInt32(r["Sayi"]));
            }

            // --- 3) GRAFİK 2 — Aylara göre afet olayı eğilimi (Çizgi Grafik) ---
            Series seriAy = chartAy.Series["Aylık Olay"];
            seriAy.Points.Clear();
            DataTable dtAy = Vt.Tablo(
                "SELECT substr(Tarih, 1, 7) AS Ay, COUNT(*) AS Sayi " +
                "FROM AfetOlaylari " +
                "GROUP BY Ay " +
                "ORDER BY Ay");
            foreach (DataRow r in dtAy.Rows)
            {
                seriAy.Points.AddXY(Convert.ToString(r["Ay"]), Convert.ToInt32(r["Sayi"]));
            }

            // --- 4) GRAFİK 3 — Olayların durumlara göre payı (Pasta Grafik, 4 dilim <= 5) ---
            Series seriDurum = chartDurum.Series["Durum"];
            seriDurum.Points.Clear();
            seriDurum["PieLabelStyle"] = "Outside";
            seriDurum["PieLineColor"] = "Gray";
            DataTable dtDurum = Vt.Tablo(
                "SELECT Durum, COUNT(*) AS Sayi " +
                "FROM AfetOlaylari " +
                "GROUP BY Durum " +
                "ORDER BY Sayi DESC");
            Color[] yedekRenkler = { Tema.Hata, Tema.Uyari, Tema.AnaRenk, Tema.Basari };
            int renkIdx = 0;
            foreach (DataRow r in dtDurum.Rows)
            {
                string durum = Convert.ToString(r["Durum"]);
                int sayi = Convert.ToInt32(r["Sayi"]);
                int noktaIndex = seriDurum.Points.AddXY(durum, sayi);
                seriDurum.Points[noktaIndex].Color = DurumRengi(durum, yedekRenkler[renkIdx % yedekRenkler.Length]);
                renkIdx++;
            }

            // --- 5) GRAFİK 4 — Kategorilere göre toplam stok değeri (bin TL) (Yatay Çubuk) ---
            Series seriStok = chartStokKategori.Series["Stok Değeri"];
            seriStok.Points.Clear();
            DataTable dtStok = Vt.Tablo(
                "SELECT Kategori, ROUND(SUM(Miktar * BirimMaliyet) / 1000.0, 1) AS BinTL " +
                "FROM Kaynaklar " +
                "GROUP BY Kategori " +
                "ORDER BY BinTL ASC");
            foreach (DataRow r in dtStok.Rows)
            {
                seriStok.Points.AddXY(Convert.ToString(r["Kategori"]), Convert.ToDouble(r["BinTL"] ?? 0));
            }

            lblPanelDurum.Text =
                $"Gösterge paneli güncellendi ({DateTime.Now:HH:mm:ss}) — {toplamOlay} afet olayı, {dtStok.Rows.Count} stok kategorisi canlı olarak hesaplandı.";
        }

        /// <summary>
        /// Pasta dilimleri için WCAG 2 AA uyumlu, anlamlı durum renkleri döndürür.
        /// </summary>
        private static Color DurumRengi(string durum, Color varsayilan)
        {
            switch (durum)
            {
                case "Aktif": return Tema.Hata;            // Firebrick
                case "Müdahale Sürüyor": return Tema.Uyari; // SaddleBrown
                case "Kontrol Altında": return Tema.AnaRenk;
                case "Kapandı": return Tema.Basari;        // DarkGreen
                default: return varsayilan;
            }
        }
    }
}
