using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Saha Görevlendirmeleri ekranı (Bağımlı Ara Tablo — Hafta 11 & 12).
    /// Afet olayı, müdahale ekibi ve isteğe bağlı yardım kaynağını JOIN ile yönetir;
    /// stok düşme/iade ve ekip müsaitlik durumunu veritabanında otomatik senkronize eder.
    /// </summary>
    public partial class FrmGorevlendirmeler : Form
    {
        private int seciliId = -1;
        private bool yukleniyor = false;
        private bool degisiklikVar = false;

        public FrmGorevlendirmeler()
        {
            // Hafta 11: Olaylar yalnızca FrmGorevlendirmeler.Designer.cs içinde bağlıdır.
            InitializeComponent();
        }

        // --- FORM AÇILIŞ VE KAPANIŞ ---

        private void FrmGorevlendirmeler_Load(object sender, EventArgs e)
        {
            yukleniyor = true;

            if (cmbOncelik.Items.Count > 0) cmbOncelik.SelectedIndex = 1; // Varsayılan: Yüksek
            if (cmbGorevDurum.Items.Count > 0) cmbGorevDurum.SelectedIndex = 0; // Varsayılan: Görevde
            if (cmbFiltreDurum.Items.Count > 0) cmbFiltreDurum.SelectedIndex = 0;
            if (cmbFiltreOncelik.Items.Count > 0) cmbFiltreOncelik.SelectedIndex = 0;
            dtpGorevTarihi.Value = DateTime.Today;

            SecenekListeleriniDoldur();
            yukleniyor = false;

            ListeyiYukle();
            FormuTemizle(false);
            lblDurum.Text = "Olay, ekip ve (isteğe bağlı) kaynak seçerek yeni görevlendirme oluşturabilirsiniz.";
        }

        private void FrmGorevlendirmeler_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.WindowsShutDown || !degisiklikVar)
                return;

            DialogResult cevap = MessageBox.Show(
                "Görevlendirme formunda kaydedilmemiş değişiklikler var. Pencere kapatılırsa değişiklikler kaybolacak.\n\nYine de kapatmak istiyor musunuz?",
                "Kaydedilmemiş değişiklik",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap == DialogResult.No)
                e.Cancel = true;
        }

        // --- İLİŞKİLİ COMBOBOX DOLDURMA (Hafta 11 DisplayMember / ValueMember) ---

        /// <summary>
        /// Afet olayları, müdahale ekipleri ve yardım kaynaklarını ComboBox'lara yükler.
        /// </summary>
        private void SecenekListeleriniDoldur()
        {
            bool oncekiYukleniyor = yukleniyor;
            yukleniyor = true;
            try
            {
                // 1) Afet Olayları (DisplayMember ve ValueMember, DataSource'tan ÖNCE atanır)
                DataTable olayTablo = Vt.Tablo(
                    "SELECT Id, OlayKodu || ' - ' || Il || ' (' || OlayTuru || ')' AS Gorunum " +
                    "FROM AfetOlaylari " +
                    "ORDER BY CASE WHEN Durum = 'Kapandı' THEN 1 ELSE 0 END, Tarih DESC, OlayKodu");
                cmbOlay.DisplayMember = "Gorunum";
                cmbOlay.ValueMember = "Id";
                cmbOlay.DataSource = olayTablo;
                cmbOlay.SelectedIndex = -1;

                // 2) Müdahale Ekipleri
                DataTable ekipTablo = Vt.Tablo(
                    "SELECT Id, EkipKodu || ' - ' || EkipAdi || CASE WHEN Musait = 1 THEN ' [Müsait]' ELSE ' [Görevde]' END AS Gorunum " +
                    "FROM Ekipler " +
                    "ORDER BY Musait DESC, EkipAdi");
                cmbEkip.DisplayMember = "Gorunum";
                cmbEkip.ValueMember = "Id";
                cmbEkip.DataSource = ekipTablo;
                cmbEkip.SelectedIndex = -1;

                // 3) Acil Yardım Kaynakları (opsiyonel — 0 = kaynak kullanılmayacak)
                DataTable kaynakTablo = Vt.Tablo(
                    "SELECT Id, Gorunum FROM (" +
                    "  SELECT 0 AS Sira, 0 AS Id, '— Kaynak Kullanılmayacak —' AS Gorunum " +
                    "  UNION ALL " +
                    "  SELECT 1 AS Sira, Id, KaynakAdi || ' (Stok: ' || Miktar || ' ' || Birim || ')' AS Gorunum " +
                    "  FROM Kaynaklar" +
                    ") ORDER BY Sira, Gorunum");
                cmbKaynak.DisplayMember = "Gorunum";
                cmbKaynak.ValueMember = "Id";
                cmbKaynak.DataSource = kaynakTablo;
                if (cmbKaynak.Items.Count > 0) cmbKaynak.SelectedIndex = 0;
            }
            finally
            {
                yukleniyor = oncekiYukleniyor;
            }
        }

        private static long? SeciliDegerAl(ComboBox cmb)
        {
            if (cmb.SelectedIndex < 0 || cmb.SelectedValue == null || cmb.SelectedValue == DBNull.Value)
                return null;
            if (cmb.SelectedValue is DataRowView)
                return null;
            return Convert.ToInt64(cmb.SelectedValue);
        }

        // --- LİSTELEME (JOIN + ANLIK ARAMA + FİLTRE — Hafta 11 & 12) ---

        private void ListeyiYukle()
        {
            yukleniyor = true;
            try
            {
                string ara = "%" + txtAra.Text.Trim() + "%";
                string durum = string.IsNullOrEmpty(cmbFiltreDurum.Text) ? "Tümü" : cmbFiltreDurum.Text;
                string oncelik = string.IsNullOrEmpty(cmbFiltreOncelik.Text) ? "Tümü" : cmbFiltreOncelik.Text;

                DataTable tablo = Vt.Tablo(
                    "SELECT g.Id, g.OlayId, g.EkipId, g.KaynakId, " +
                    "       o.OlayKodu || ' - ' || o.Il || ' (' || o.OlayTuru || ')' AS [Afet Olayı], " +
                    "       e.EkipAdi AS [Müdahale Ekibi], " +
                    "       COALESCE(k.KaynakAdi, '—') AS [Kaynak], " +
                    "       g.VerilenMiktar AS [Miktar], " +
                    "       g.GorevTarihi AS [Tarih], " +
                    "       g.Oncelik AS [Öncelik], " +
                    "       g.Durum, " +
                    "       g.Notlar " +
                    "FROM Gorevlendirmeler g " +
                    "JOIN AfetOlaylari o ON o.Id = g.OlayId " +
                    "JOIN Ekipler e ON e.Id = g.EkipId " +
                    "LEFT JOIN Kaynaklar k ON k.Id = g.KaynakId " +
                    "WHERE (o.OlayKodu LIKE @ara OR o.Il LIKE @ara OR e.EkipAdi LIKE @ara OR COALESCE(k.KaynakAdi, '') LIKE @ara) " +
                    "  AND (@durum = 'Tümü' OR g.Durum = @durum) " +
                    "  AND (@oncelik = 'Tümü' OR g.Oncelik = @oncelik) " +
                    "ORDER BY g.GorevTarihi DESC, g.Id DESC",
                    "@ara", ara,
                    "@durum", durum,
                    "@oncelik", oncelik);

                dgvGorevlendirmeler.DataSource = tablo;

                // Hafta 11 & 12: Id, yabancı anahtar sütunları ve uzun not sütunu kullanıcıdan gizlenir.
                if (dgvGorevlendirmeler.Columns.Contains("Id")) dgvGorevlendirmeler.Columns["Id"].Visible = false;
                if (dgvGorevlendirmeler.Columns.Contains("OlayId")) dgvGorevlendirmeler.Columns["OlayId"].Visible = false;
                if (dgvGorevlendirmeler.Columns.Contains("EkipId")) dgvGorevlendirmeler.Columns["EkipId"].Visible = false;
                if (dgvGorevlendirmeler.Columns.Contains("KaynakId")) dgvGorevlendirmeler.Columns["KaynakId"].Visible = false;
                if (dgvGorevlendirmeler.Columns.Contains("Notlar")) dgvGorevlendirmeler.Columns["Notlar"].Visible = false;

                dgvGorevlendirmeler.ClearSelection();
                seciliId = -1;

                lblSayi.Text = $"{dgvGorevlendirmeler.Rows.Count} görevlendirme";
            }
            finally
            {
                yukleniyor = false;
            }

            ButonVeIpucuGuncelle();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            ListeyiYukle();
        }

        private void Filtre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            ListeyiYukle();
        }

        // --- SATIR SEÇİMİ ---

        private void dgvGorevlendirmeler_SelectionChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;

            if (dgvGorevlendirmeler.SelectedRows.Count == 0)
            {
                seciliId = -1;
                ButonVeIpucuGuncelle();
                return;
            }

            DataGridViewRow satir = dgvGorevlendirmeler.SelectedRows[0];
            if (satir.Cells["Id"].Value == null || satir.Cells["Id"].Value == DBNull.Value)
            {
                seciliId = -1;
                ButonVeIpucuGuncelle();
                return;
            }

            yukleniyor = true;
            try
            {
                seciliId = Convert.ToInt32(satir.Cells["Id"].Value);
                cmbOlay.SelectedValue = Convert.ToInt64(satir.Cells["OlayId"].Value);
                cmbEkip.SelectedValue = Convert.ToInt64(satir.Cells["EkipId"].Value);

                object kaynakObj = satir.Cells["KaynakId"].Value;
                if (kaynakObj == null || kaynakObj == DBNull.Value)
                    cmbKaynak.SelectedValue = 0L;
                else
                    cmbKaynak.SelectedValue = Convert.ToInt64(kaynakObj);

                decimal miktar = Convert.ToDecimal(satir.Cells["Miktar"].Value ?? 0);
                if (miktar < nudVerilenMiktar.Minimum) miktar = nudVerilenMiktar.Minimum;
                if (miktar > nudVerilenMiktar.Maximum) miktar = nudVerilenMiktar.Maximum;
                nudVerilenMiktar.Value = miktar;

                if (DateTime.TryParse(Convert.ToString(satir.Cells["Tarih"].Value), out DateTime tarih))
                    dtpGorevTarihi.Value = tarih;

                cmbOncelik.SelectedItem = Convert.ToString(satir.Cells["Öncelik"].Value);
                cmbGorevDurum.SelectedItem = Convert.ToString(satir.Cells["Durum"].Value);
                txtNotlar.Text = Convert.ToString(satir.Cells["Notlar"].Value ?? "");

                errDogrulama.Clear();
                KaynakStokBilgisiniGuncelle();
                degisiklikVar = false;
            }
            finally
            {
                yukleniyor = false;
            }

            ButonVeIpucuGuncelle();
            lblDurum.Text = "Seçili saha görevlendirmesi düzenlemeye hazır.";
        }

        // --- ALAN DEĞİŞİKLİKLERİ VE KAYNAK STOK BİLGİSİ ---

        private void cmbKaynak_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;
            KaynakStokBilgisiniGuncelle();
            ButonVeIpucuGuncelle();
        }

        private void Alan_Degisti(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;

            if (sender == cmbOlay && SeciliDegerAl(cmbOlay).HasValue) errDogrulama.SetError(cmbOlay, "");
            if (sender == cmbEkip && SeciliDegerAl(cmbEkip).HasValue) errDogrulama.SetError(cmbEkip, "");
            if (sender == nudVerilenMiktar) errDogrulama.SetError(nudVerilenMiktar, "");

            KaynakStokBilgisiniGuncelle();
            ButonVeIpucuGuncelle();
        }

        private void KaynakStokBilgisiniGuncelle()
        {
            long? kaynakId = SeciliDegerAl(cmbKaynak);
            if (!kaynakId.HasValue || kaynakId.Value == 0)
            {
                nudVerilenMiktar.Value = 0;
                nudVerilenMiktar.Enabled = false;
                lblKaynakStokBilgi.ForeColor = Tema.Ipucu;
                lblKaynakStokBilgi.Text = "Kaynak atanmadan yalnızca ekip sevki yapılabilir.";
                return;
            }

            nudVerilenMiktar.Enabled = true;

            DataTable kTablo = Vt.Tablo(
                "SELECT Miktar, Birim, KritikEsik FROM Kaynaklar WHERE Id = @k",
                "@k", kaynakId.Value);

            if (kTablo.Rows.Count == 0)
            {
                lblKaynakStokBilgi.Text = "";
                return;
            }

            int mevcutStok = Convert.ToInt32(kTablo.Rows[0]["Miktar"]);
            string birim = Convert.ToString(kTablo.Rows[0]["Birim"]);
            int kritikEsik = Convert.ToInt32(kTablo.Rows[0]["KritikEsik"]);

            int kullanilabilirStok = mevcutStok;
            if (seciliId != -1)
            {
                DataTable eskiTablo = Vt.Tablo(
                    "SELECT KaynakId, VerilenMiktar FROM Gorevlendirmeler WHERE Id = @id",
                    "@id", seciliId);
                if (eskiTablo.Rows.Count > 0 && eskiTablo.Rows[0]["KaynakId"] != DBNull.Value)
                {
                    long eskiKaynakId = Convert.ToInt64(eskiTablo.Rows[0]["KaynakId"]);
                    if (eskiKaynakId == kaynakId.Value)
                        kullanilabilirStok += Convert.ToInt32(eskiTablo.Rows[0]["VerilenMiktar"]);
                }
            }

            if (nudVerilenMiktar.Value > kullanilabilirStok)
            {
                lblKaynakStokBilgi.ForeColor = Tema.Hata;
                lblKaynakStokBilgi.Text = $"Yetersiz stok! Kullanılabilir: {kullanilabilirStok} {birim}.";
            }
            else if (mevcutStok <= kritikEsik)
            {
                lblKaynakStokBilgi.ForeColor = Tema.Uyari;
                lblKaynakStokBilgi.Text = $"Kritik stok uyarısı — Depoda mevcut: {mevcutStok} {birim}.";
            }
            else
            {
                lblKaynakStokBilgi.ForeColor = Tema.Ipucu;
                lblKaynakStokBilgi.Text = $"Depoda mevcut stok: {mevcutStok} {birim}.";
            }
        }

        private void ButonVeIpucuGuncelle()
        {
            bool olaySecili = SeciliDegerAl(cmbOlay).HasValue;
            bool ekipSecili = SeciliDegerAl(cmbEkip).HasValue;
            long? kaynakId = SeciliDegerAl(cmbKaynak);
            bool kaynakSecili = kaynakId.HasValue && kaynakId.Value > 0;

            bool eksikVar = !olaySecili || !ekipSecili;
            bool miktarEksik = kaynakSecili && nudVerilenMiktar.Value <= 0;

            if (eksikVar)
            {
                lblIpucu.ForeColor = Tema.Ipucu;
                lblIpucu.Text = "Kaydetmek için zorunlu seçimleri yapın: Afet olayı ve müdahale ekibi.";
                btnEkle.Enabled = false;
                btnGuncelle.Enabled = false;
            }
            else if (miktarEksik)
            {
                lblIpucu.ForeColor = Tema.Uyari;
                lblIpucu.Text = "Seçilen kaynak için en az 1 adet verilecek miktar girin.";
                btnEkle.Enabled = false;
                btnGuncelle.Enabled = false;
            }
            else
            {
                lblIpucu.ForeColor = Tema.Ipucu;
                lblIpucu.Text = seciliId == -1
                    ? "Hazır — yeni saha görevlendirmesi kaydedebilirsiniz."
                    : "Seçili görevlendirme güncellenmeye veya silinmeye hazır.";
                btnEkle.Enabled = true;
                btnGuncelle.Enabled = seciliId != -1;
            }

            btnSil.Enabled = seciliId != -1;
        }

        // --- STOK VE EKİP MÜSAİTLİK BÜTÜNLÜĞÜ (Sözleşme Bölüm 3.4) ---

        /// <summary>
        /// Ekibin aktif ('Görevde' veya 'Yolda') görevlendirmesi varsa Musait = 0, yoksa Musait = 1 yapar.
        /// </summary>
        private void EkipMusaitlikSenkronizeEt(long ekipId)
        {
            int aktifGorev = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Gorevlendirmeler WHERE EkipId = @e AND Durum IN ('Görevde', 'Yolda')",
                "@e", ekipId));

            Vt.Calistir(
                "UPDATE Ekipler SET Musait = @m WHERE Id = @e",
                "@m", aktifGorev > 0 ? 0 : 1,
                "@e", ekipId);
        }

        private bool GorevlendirmeDogrula(string baslik, long? eskiKaynakId, int eskiMiktar, out long olayId, out long ekipId, out long? kaynakId, out int miktar)
        {
            olayId = 0;
            ekipId = 0;
            kaynakId = null;
            miktar = 0;

            long? seciliOlay = SeciliDegerAl(cmbOlay);
            if (!seciliOlay.HasValue)
            {
                errDogrulama.SetError(cmbOlay, "Afet olayı seçilmelidir.");
                MessageBox.Show("Afet olayı seçilmedi.\n\nListedeki afet olaylarından birini seçin.",
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbOlay.Focus();
                return false;
            }

            long? seciliEkip = SeciliDegerAl(cmbEkip);
            if (!seciliEkip.HasValue)
            {
                errDogrulama.SetError(cmbEkip, "Müdahale ekibi seçilmelidir.");
                MessageBox.Show("Müdahale ekibi seçilmedi.\n\nGörevlendirilecek müdahale ekibini seçin.",
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEkip.Focus();
                return false;
            }

            long? seciliKaynak = SeciliDegerAl(cmbKaynak);
            if (seciliKaynak.HasValue && seciliKaynak.Value > 0)
            {
                int girilenMiktar = (int)nudVerilenMiktar.Value;
                if (girilenMiktar <= 0)
                {
                    errDogrulama.SetError(nudVerilenMiktar, "Miktar 0'dan büyük olmalıdır.");
                    MessageBox.Show(
                        "Kaynak seçildi ancak verilecek miktar 0 girildi.\n\n" +
                        "En az 1 adet miktar yazın veya kaynağı 'Kaynak Kullanılmayacak' olarak seçin.",
                        baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudVerilenMiktar.Focus();
                    return false;
                }

                DataTable kTablo = Vt.Tablo(
                    "SELECT KaynakAdi, Miktar, Birim FROM Kaynaklar WHERE Id = @k",
                    "@k", seciliKaynak.Value);

                if (kTablo.Rows.Count > 0)
                {
                    string kaynakAdi = Convert.ToString(kTablo.Rows[0]["KaynakAdi"]);
                    int depodakiStok = Convert.ToInt32(kTablo.Rows[0]["Miktar"]);
                    string birim = Convert.ToString(kTablo.Rows[0]["Birim"]);

                    // Güncellemede aynı kaynağın önceki miktarı geri ekleneceği için etkin stok hesaplanır
                    int etkinStok = depodakiStok + (eskiKaynakId == seciliKaynak.Value ? eskiMiktar : 0);
                    if (girilenMiktar > etkinStok)
                    {
                        errDogrulama.SetError(nudVerilenMiktar, "Stok yetersiz.");
                        MessageBox.Show(
                            $"{kaynakAdi} için yeterli stok bulunmuyor (Mevcut: {etkinStok} {birim}, İstenen: {girilenMiktar} {birim}).\n\n" +
                            $"En fazla {etkinStok} {birim} girin veya Kaynaklar ekranından stok artırın.",
                            baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        nudVerilenMiktar.Focus();
                        return false;
                    }
                }

                kaynakId = seciliKaynak.Value;
                miktar = girilenMiktar;
            }

            olayId = seciliOlay.Value;
            ekipId = seciliEkip.Value;
            return true;
        }

        // --- CRUD İŞLEMLERİ ---

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!GorevlendirmeDogrula("Görevlendirme eklenemedi", null, 0,
                out long olayId, out long ekipId, out long? kaynakId, out int miktar))
                return;

            // Kaynak verildiyse depodan düş
            if (kaynakId.HasValue && miktar > 0)
            {
                Vt.Calistir(
                    "UPDATE Kaynaklar SET Miktar = Miktar - @m, SonGuncelleme = @t WHERE Id = @k",
                    "@m", miktar,
                    "@t", DateTime.Today.ToString("yyyy-MM-dd"),
                    "@k", kaynakId.Value);
            }

            Vt.Calistir(
                "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
                "VALUES (@o, @e, @k, @m, @t, @onc, @d, @not)",
                "@o", olayId,
                "@e", ekipId,
                "@k", kaynakId.HasValue ? (object)kaynakId.Value : null,
                "@m", miktar,
                "@t", dtpGorevTarihi.Value.ToString("yyyy-MM-dd"),
                "@onc", cmbOncelik.Text,
                "@d", cmbGorevDurum.Text,
                "@not", txtNotlar.Text.Trim());

            EkipMusaitlikSenkronizeEt(ekipId);

            SecenekListeleriniDoldur();
            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = "Saha görevlendirmesi kaydedildi (stok ve ekip durumu güncellendi).";
            lblDurum.Text = "Yeni saha görevlendirmesi başarıyla eklendi.";
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Güncellemek için önce listeden bir görevlendirme seçin.",
                    "Görevlendirme seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Eski kaydı oku (stok iadesi ve eski ekip müsaitlik güncellemesi için)
            DataTable eskiTablo = Vt.Tablo(
                "SELECT EkipId, KaynakId, VerilenMiktar FROM Gorevlendirmeler WHERE Id = @id",
                "@id", seciliId);

            if (eskiTablo.Rows.Count == 0)
                return;

            long eskiEkipId = Convert.ToInt64(eskiTablo.Rows[0]["EkipId"]);
            long? eskiKaynakId = eskiTablo.Rows[0]["KaynakId"] == DBNull.Value
                ? (long?)null
                : Convert.ToInt64(eskiTablo.Rows[0]["KaynakId"]);
            int eskiMiktar = Convert.ToInt32(eskiTablo.Rows[0]["VerilenMiktar"] ?? 0);

            if (!GorevlendirmeDogrula("Görevlendirme güncellenemedi", eskiKaynakId, eskiMiktar,
                out long olayId, out long ekipId, out long? kaynakId, out int miktar))
                return;

            // 1) Eski kaynağı depoya iade et
            if (eskiKaynakId.HasValue && eskiMiktar > 0)
            {
                Vt.Calistir(
                    "UPDATE Kaynaklar SET Miktar = Miktar + @m WHERE Id = @k",
                    "@m", eskiMiktar,
                    "@k", eskiKaynakId.Value);
            }

            // 2) Yeni kaynağı depodan düş
            if (kaynakId.HasValue && miktar > 0)
            {
                Vt.Calistir(
                    "UPDATE Kaynaklar SET Miktar = Miktar - @m, SonGuncelleme = @t WHERE Id = @k",
                    "@m", miktar,
                    "@t", DateTime.Today.ToString("yyyy-MM-dd"),
                    "@k", kaynakId.Value);
            }

            // 3) Görevlendirme kaydını güncelle (WHERE Id = @id ZORUNLU!)
            Vt.Calistir(
                "UPDATE Gorevlendirmeler SET " +
                "OlayId = @o, EkipId = @e, KaynakId = @k, VerilenMiktar = @m, " +
                "GorevTarihi = @t, Oncelik = @onc, Durum = @d, Notlar = @not " +
                "WHERE Id = @id",
                "@o", olayId,
                "@e", ekipId,
                "@k", kaynakId.HasValue ? (object)kaynakId.Value : null,
                "@m", miktar,
                "@t", dtpGorevTarihi.Value.ToString("yyyy-MM-dd"),
                "@onc", cmbOncelik.Text,
                "@d", cmbGorevDurum.Text,
                "@not", txtNotlar.Text.Trim(),
                "@id", seciliId);

            // 4) Hem eski hem yeni ekibin müsaitliğini senkronize et
            EkipMusaitlikSenkronizeEt(eskiEkipId);
            if (ekipId != eskiEkipId)
                EkipMusaitlikSenkronizeEt(ekipId);

            SecenekListeleriniDoldur();
            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = "Saha görevlendirmesi güncellendi.";
            lblDurum.Text = "Görevlendirme kaydı, stok ve ekip durumu güncellendi.";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Silmek için önce listeden bir görevlendirme seçin.",
                    "Görevlendirme seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ozet = $"{cmbOlay.Text} — {cmbEkip.Text}";

            DialogResult cevap = MessageBox.Show(
                $"{ozet} görevlendirmesi silinecek (verilen kaynak stoğu depoya iade edilir). Bu işlem geri alınamaz.\n\nSilinsin mi?",
                "Görevlendirmeyi sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
                return;

            DataTable eskiTablo = Vt.Tablo(
                "SELECT EkipId, KaynakId, VerilenMiktar FROM Gorevlendirmeler WHERE Id = @id",
                "@id", seciliId);

            long eskiEkipId = 0;
            if (eskiTablo.Rows.Count > 0)
            {
                eskiEkipId = Convert.ToInt64(eskiTablo.Rows[0]["EkipId"]);
                object kObj = eskiTablo.Rows[0]["KaynakId"];
                int eskiMiktar = Convert.ToInt32(eskiTablo.Rows[0]["VerilenMiktar"] ?? 0);

                // Verilen kaynak stoğunu depoya geri ekle
                if (kObj != null && kObj != DBNull.Value && eskiMiktar > 0)
                {
                    Vt.Calistir(
                        "UPDATE Kaynaklar SET Miktar = Miktar + @m WHERE Id = @k",
                        "@m", eskiMiktar,
                        "@k", Convert.ToInt64(kObj));
                }
            }

            Vt.Calistir("DELETE FROM Gorevlendirmeler WHERE Id = @id", "@id", seciliId);

            if (eskiEkipId > 0)
                EkipMusaitlikSenkronizeEt(eskiEkipId);

            SecenekListeleriniDoldur();
            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = "Görevlendirme silindi ve kaynak stoğu iade edildi.";
            lblDurum.Text = "Seçili görevlendirme silindi.";
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle(true);
        }

        private void btnCsv_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Filter = "CSV dosyası (*.csv)|*.csv";
                d.FileName = "gorevlendirmeler.csv";
                if (d.ShowDialog(this) != DialogResult.OK)
                    return;

                int adet = Tema.DataGridViewCsvKaydet(dgvGorevlendirmeler, d.FileName);
                lblIpucu.ForeColor = Tema.Basari;
                lblIpucu.Text = $"{adet} kayıt CSV olarak dışa aktarıldı.";
                lblDurum.Text = $"{adet} kayıt CSV olarak dışa aktarıldı: {Path.GetFileName(d.FileName)}";
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        // --- YARDIMCI METOT ---

        private void FormuTemizle(bool odakVer)
        {
            yukleniyor = true;
            try
            {
                cmbOlay.SelectedIndex = -1;
                cmbEkip.SelectedIndex = -1;
                if (cmbKaynak.Items.Count > 0) cmbKaynak.SelectedIndex = 0;
                nudVerilenMiktar.Value = 0;
                nudVerilenMiktar.Enabled = false;
                dtpGorevTarihi.Value = DateTime.Today;
                if (cmbOncelik.Items.Count > 0) cmbOncelik.SelectedIndex = 1;
                if (cmbGorevDurum.Items.Count > 0) cmbGorevDurum.SelectedIndex = 0;
                txtNotlar.Clear();

                errDogrulama.Clear();
                dgvGorevlendirmeler.ClearSelection();
                seciliId = -1;
                degisiklikVar = false;
                KaynakStokBilgisiniGuncelle();
            }
            finally
            {
                yukleniyor = false;
            }

            ButonVeIpucuGuncelle();
            if (odakVer)
            {
                cmbOlay.Focus();
                lblDurum.Text = "Form temizlendi — yeni görevlendirme oluşturabilirsiniz.";
            }
        }
    }
}
