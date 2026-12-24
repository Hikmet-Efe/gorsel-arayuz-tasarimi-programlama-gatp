using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Uygulamanın ana koordinasyon ekranı (Hafta 1, 7, 8, 11, 12).
    /// Tüm modüllere erişim sağlar, özet KPI kartlarını ve güncel afet olaylarını gösterir.
    /// </summary>
    public partial class FrmAna : Form
    {
        // Hafta 8 (Modeless): Yardım penceresi açıkken ana pencere kullanılabilsin, tekrar tıklanınca öne gelsin.
        private FrmKullanimKilavuzu kilavuzFormu;

        public FrmAna()
        {
            // Hafta 11 kuralı: Olay bağlantıları yalnızca FrmAna.Designer.cs içindedir (çift bağlama yapılmaz).
            InitializeComponent();
        }

        // --- FORM AÇILIŞ VE KAPANIŞ OLAYLARI ---

        private void FrmAna_Load(object sender, EventArgs e)
        {
            // Hafta 11 kuralı: Tablolar program açılırken ilk formun Load olayının İLK satırında kurulur.
            Vt.TablolariOlustur();

            // Durum çubuğuna güncel tarih ve başlangıç mesajı yazılır.
            lblTarih.Text = DateTime.Now.ToString("dd.MM.yyyy");
            OzetiYenile();
            lblDurum.Text = "Sistem hazır — tüm modüller SQLite veritabanına bağlı.";
        }

        private void FrmAna_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Hafta 8 kuralı: Windows kapanırken kullanıcıya onay sorulmaz.
            if (e.CloseReason == CloseReason.WindowsShutDown)
                return;

            // Hafta 10 kuralı: Güvenli varsayılan buton = Hayır (Button2), simge = Warning.
            DialogResult cevap = MessageBox.Show(
                "Afet ve Acil Durum Koordinasyon Sistemi kapatılacak.\n\nProgramdan çıkmak istiyor musunuz?",
                "Çıkış onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            // Hafta 8 kuralı: Hayır seçildiyse kapanışı iptal et (ters koşula düşme!).
            if (cevap == DialogResult.No)
                e.Cancel = true;
        }

        // --- ÖZET KARTLARI VE GÜNCEL OLAY LİSTESİ ---

        /// <summary>
        /// Veritabanından canlı özet sayılarını ve güncel afet olayları tablosunu yeniler.
        /// </summary>
        private void OzetiYenile()
        {
            int aktifOlay = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM AfetOlaylari WHERE Durum <> 'Kapandı'"));
            int toplamOlay = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM AfetOlaylari"));
            int musaitEkip = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Ekipler WHERE Musait = 1"));
            int toplamEkip = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Ekipler"));
            int kritikStok = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Kaynaklar WHERE Miktar <= KritikEsik"));
            int toplamKaynak = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Kaynaklar"));
            int aktifGorev = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Gorevlendirmeler WHERE Durum IN ('Görevde', 'Yolda')"));

            // SUM sorgusu boş tabloda null dönebileceği için ?? 0 koruması uygulanır (Hafta 11).
            object etkilenenObj = Vt.Deger(
                "SELECT SUM(EtkilenenKisi) FROM AfetOlaylari WHERE Durum <> 'Kapandı'");
            int toplamEtkilenen = Convert.ToInt32(etkilenenObj ?? 0);

            object stokDegerObj = Vt.Deger(
                "SELECT SUM(Miktar * BirimMaliyet) FROM Kaynaklar");
            decimal toplamStokDegeri = Convert.ToDecimal(stokDegerObj ?? 0);

            // 4 KPI özet kartı güncelleme
            lblAktifOlaySayisi.Text = aktifOlay.ToString();
            lblMusaitEkipSayisi.Text = musaitEkip.ToString();
            lblKritikStokSayisi.Text = kritikStok.ToString();
            lblAktifGorevSayisi.Text = aktifGorev.ToString();

            // Durum çubuğu özeti
            lblOzetSayilar.Text = $"Olay: {toplamOlay} | Müsait Ekip: {musaitEkip}/{toplamEkip} | Kritik Stok: {kritikStok}";

            // Güncel afet olayları tablosu (Hafta 12: AS [...] Türkçe başlıklar + gizli Id + ClearSelection)
            DataTable olaylar = Vt.Tablo(
                "SELECT Id, " +
                "OlayKodu AS [Olay Kodu], " +
                "OlayTuru AS [Afet Türü], " +
                "Il AS [İl], " +
                "Ilce AS [İlçe], " +
                "Tarih, " +
                "SiddetSeviyesi AS [Şiddet], " +
                "EtkilenenKisi AS [Etkilenen], " +
                "Durum " +
                "FROM AfetOlaylari " +
                "ORDER BY CASE WHEN Durum = 'Kapandı' THEN 1 ELSE 0 END, Tarih DESC, Id DESC");

            dgvSonOlaylar.DataSource = olaylar;
            if (dgvSonOlaylar.Columns.Contains("Id"))
                dgvSonOlaylar.Columns["Id"].Visible = false;
            dgvSonOlaylar.ClearSelection();

            // Sağ alt panel: Operasyon özeti ve Hafta 13 Gösterge Paneli erişimi
            int gorevdekiEkip = toplamEkip - musaitEkip;
            lblDashboardBilgi.Text =
                $"• Aktif / Toplam Olay: {aktifOlay} / {toplamOlay}\r\n" +
                $"• Aktif Olaylarda Etkilenen: {toplamEtkilenen:N0} kişi\r\n" +
                $"• Ekip Durumu: {musaitEkip} müsait, {gorevdekiEkip} görevde\r\n" +
                $"• Yardım Kaynağı: {toplamKaynak} kalem ({kritikStok} kritik eşikte)\r\n" +
                $"• Toplam Stok Değeri: {toplamStokDegeri:N2} TL\r\n" +
                $"• Aktif Saha Görevlendirmesi: {aktifGorev}\r\n\r\n" +
                $"4 KPI kartı ve 4 canlı grafik (sütun, çizgi, pasta, yatay çubuk) için alttaki butonu veya Ctrl+G kısayolunu kullanın.";
        }

        // --- MODÜL FORMLARINI AÇMA YARDIMCISI (Hafta 8 Modal ShowDialog) ---

        private void ModulAc(Form form, string durumMesaji)
        {
            using (form)
            {
                // Seçili uygulama yazı boyutunu açılan alt forma uygula
                form.Font = Tema.FormFontuOlustur();
                form.ShowDialog(this);
            }

            // Alt pencere kapandıktan sonra ana ekrandaki özet kartlarını ve tabloyu tazele
            OzetiYenile();
            lblDurum.Text = durumMesaji;
        }

        // --- MENÜ OLAYLARI (YÖNETİM) ---

        private void mnuAfetOlaylari_Click(object sender, EventArgs e)
            => ModulAc(new FrmAfetOlaylari(), "Afet Olayları ekranından dönüldü — özet güncellendi.");

        private void mnuEkipler_Click(object sender, EventArgs e)
            => ModulAc(new FrmEkipler(), "Müdahale Ekipleri ekranından dönüldü — özet güncellendi.");

        private void mnuKaynaklar_Click(object sender, EventArgs e)
            => ModulAc(new FrmKaynaklar(), "Acil Yardım Kaynakları ekranından dönüldü — özet güncellendi.");

        private void mnuGorevlendirmeler_Click(object sender, EventArgs e)
            => ModulAc(new FrmGorevlendirmeler(), "Saha Görevlendirmeleri ekranından dönüldü — özet güncellendi.");

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            // Kapanış onayı tek merkezde (FrmAna_FormClosing) çalışır.
            Close();
        }

        // --- MENÜ OLAYLARI (OPERASYON) ---

        private void mnuHizliSevk_Click(object sender, EventArgs e)
            => ModulAc(new FrmHizliSevk(), "Hızlı Ekip Sevk ekranından dönüldü — özet güncellendi.");

        private void mnuYenile_Click(object sender, EventArgs e)
        {
            OzetiYenile();
            lblDurum.Text = $"Özet veriler yenilendi ({DateTime.Now:HH:mm:ss}).";
        }

        // --- MENÜ OLAYLARI (GÖRÜNÜM — Hafta 8 DialogResult & CheckOnClick) ---

        private void mnuYaziBoyutu_Click(object sender, EventArgs e)
        {
            using (FrmYaziBoyutu diyalog = new FrmYaziBoyutu())
            {
                decimal mevcut = (decimal)Tema.YaziBoyutu;
                if (mevcut < diyalog.nudBoyut.Minimum) mevcut = diyalog.nudBoyut.Minimum;
                if (mevcut > diyalog.nudBoyut.Maximum) mevcut = diyalog.nudBoyut.Maximum;
                diyalog.nudBoyut.Value = mevcut;

                // Hafta 8 kuralı: Yalnızca DialogResult.OK döndüyse ayar uygulanır.
                if (diyalog.ShowDialog(this) == DialogResult.OK)
                {
                    Tema.YaziBoyutu = (float)diyalog.nudBoyut.Value;
                    this.Font = Tema.FormFontuOlustur();
                    lblUygulamaBaslik.Font = Tema.BaslikFontuOlustur();
                    lblUygulamaAltBaslik.Font = Tema.FormFontuOlustur();
                    lblDurum.Text = $"Uygulama yazı boyutu {Tema.YaziBoyutu:0.#} pt olarak güncellendi.";
                }
            }
        }

        private void mnuOzetGoster_CheckedChanged(object sender, EventArgs e)
        {
            tlpOzetKartlar.Visible = mnuOzetGoster.Checked;
            lblDurum.Text = mnuOzetGoster.Checked
                ? "Özet kartları görünür yapıldı."
                : "Özet kartları gizlendi.";
        }

        private void mnuGostergePaneli_Click(object sender, EventArgs e)
            => ModulAc(new FrmGostergePaneli(), "Gösterge Paneli ekranından dönüldü — özet güncellendi.");

        // --- MENÜ OLAYLARI (YARDIM — Hafta 8 Modeless vs Modal) ---

        private void mnuKilavuz_Click(object sender, EventArgs e)
        {
            // Modeless pencere: açıkken ana ekran da kullanılabilir; zaten açıksa öne getirilir.
            if (kilavuzFormu == null || kilavuzFormu.IsDisposed)
            {
                kilavuzFormu = new FrmKullanimKilavuzu();
                kilavuzFormu.Font = Tema.FormFontuOlustur();
                kilavuzFormu.Show(this);
            }
            else
            {
                if (kilavuzFormu.WindowState == FormWindowState.Minimized)
                    kilavuzFormu.WindowState = FormWindowState.Normal;
                kilavuzFormu.Activate();
            }

            lblDurum.Text = "Kullanım kılavuzu açıldı (ana pencere ile yan yana kullanılabilir).";
        }

        private void mnuHakkinda_Click(object sender, EventArgs e)
        {
            using (FrmHakkinda f = new FrmHakkinda())
            {
                f.Font = Tema.FormFontuOlustur();
                f.ShowDialog(this);
            }
        }

        // --- HIZLI ERİŞİM BUTONLARI VE TABLO ÇİFT TIKLAMA ---

        private void btnAfetOlaylari_Click(object sender, EventArgs e) => mnuAfetOlaylari_Click(sender, e);
        private void btnEkipler_Click(object sender, EventArgs e) => mnuEkipler_Click(sender, e);
        private void btnKaynaklar_Click(object sender, EventArgs e) => mnuKaynaklar_Click(sender, e);
        private void btnGorevlendirmeler_Click(object sender, EventArgs e) => mnuGorevlendirmeler_Click(sender, e);
        private void btnHizliSevk_Click(object sender, EventArgs e) => mnuHizliSevk_Click(sender, e);
        private void btnGostergePaneli_Click(object sender, EventArgs e) => mnuGostergePaneli_Click(sender, e);
        private void btnPanelAc_Click(object sender, EventArgs e) => mnuGostergePaneli_Click(sender, e);

        private void dgvSonOlaylar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Sütun başlığına çift tıklamada açılmasın
            if (e.RowIndex < 0)
                return;

            mnuAfetOlaylari_Click(sender, e);
        }
    }
}
