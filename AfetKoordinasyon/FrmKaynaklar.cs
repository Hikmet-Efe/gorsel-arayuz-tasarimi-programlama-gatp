using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Acil Yardım Kaynakları ve Stok Yönetimi ekranı (Ana Varlık — Hafta 3, 4, 5, 10, 11, 12).
    /// Depo AutoComplete, kritik stok uyarısı (engelleyici olmayan), toplam stok değeri (SUM) ve filtreleme içerir.
    /// </summary>
    public partial class FrmKaynaklar : Form
    {
        private int seciliId = -1;
        private bool yukleniyor = false;
        private bool degisiklikVar = false;

        public FrmKaynaklar()
        {
            // Hafta 11: Olaylar yalnızca FrmKaynaklar.Designer.cs içinde bağlıdır.
            InitializeComponent();
        }

        // --- FORM AÇILIŞ VE KAPANIŞ ---

        private void FrmKaynaklar_Load(object sender, EventArgs e)
        {
            yukleniyor = true;

            // Hafta 5 (AutoComplete): Bölge lojistik depoları otomatik tamamlama listesi bağlanır.
            txtDepoKonumu.AutoCompleteCustomSource = Tema.DepoKonumlari();

            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            if (cmbBirim.Items.Count > 0) cmbBirim.SelectedIndex = 0;
            if (cmbFiltreKategori.Items.Count > 0) cmbFiltreKategori.SelectedIndex = 0;
            dtpSonGuncelleme.Value = DateTime.Today;

            yukleniyor = false;

            ListeyiYukle();
            FormuTemizle(false);
            lblDurum.Text = "Yeni yardım kaynağı ekleyebilir veya listeden bir kaynağı düzenleyebilirsiniz.";
        }

        private void FrmKaynaklar_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.WindowsShutDown || !degisiklikVar)
                return;

            DialogResult cevap = MessageBox.Show(
                "Kaynak formunda kaydedilmemiş değişiklikler bulunuyor. Pencere kapatılırsa değişiklikler kaybolacak.\n\nYine de kapatmak istiyor musunuz?",
                "Kaydedilmemiş değişiklik",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap == DialogResult.No)
                e.Cancel = true;
        }

        // --- LİSTELEME, ANLIK ARAMA, FİLTRELEME VE SUM HESABI (Hafta 11 & 12) ---

        private void ListeyiYukle()
        {
            yukleniyor = true;
            try
            {
                string ara = "%" + txtAra.Text.Trim() + "%";
                string kategori = string.IsNullOrEmpty(cmbFiltreKategori.Text) ? "Tümü" : cmbFiltreKategori.Text;
                int sadeceKritik = chkSadeceKritik.Checked ? 1 : 0;

                DataTable tablo = Vt.Tablo(
                    "SELECT Id, " +
                    "KaynakKodu AS [Kaynak Kodu], " +
                    "KaynakAdi AS [Kaynak Adı], " +
                    "Kategori, " +
                    "Miktar, " +
                    "Birim, " +
                    "KritikEsik AS [Kritik Eşik], " +
                    "BirimMaliyet AS [Birim Maliyet (TL)], " +
                    "DepoKonumu AS [Depo], " +
                    "SonGuncelleme AS [Son Güncelleme] " +
                    "FROM Kaynaklar " +
                    "WHERE (KaynakKodu LIKE @ara OR KaynakAdi LIKE @ara OR DepoKonumu LIKE @ara) " +
                    "  AND (@kat = 'Tümü' OR Kategori = @kat) " +
                    "  AND (@kritik = 0 OR Miktar <= KritikEsik) " +
                    "ORDER BY KaynakAdi",
                    "@ara", ara,
                    "@kat", kategori,
                    "@kritik", sadeceKritik);

                dgvKaynaklar.DataSource = tablo;

                if (dgvKaynaklar.Columns.Contains("Id"))
                    dgvKaynaklar.Columns["Id"].Visible = false;

                if (dgvKaynaklar.Columns.Contains("Birim Maliyet (TL)"))
                    dgvKaynaklar.Columns["Birim Maliyet (TL)"].DefaultCellStyle.Format = "N2";

                dgvKaynaklar.ClearSelection();
                seciliId = -1;

                // Hafta 11: Toplam depo stok değeri (SUM) ve sonuç sayısı
                object toplamDegerObj = Vt.Deger("SELECT SUM(Miktar * BirimMaliyet) FROM Kaynaklar");
                decimal toplamDeger = Convert.ToDecimal(toplamDegerObj ?? 0);
                lblToplamDeger.Text = $"Toplam Stok Değeri: {toplamDeger:N2} TL";
                lblSayi.Text = $"{dgvKaynaklar.Rows.Count} kaynak";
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

        private void Filtre_Degisti(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            ListeyiYukle();
        }

        /// <summary>
        /// Hafta 12: Sütun başlığına tıklanıp sıralama yapıldığında da kritik stok satır rengi korunur.
        /// </summary>
        private void dgvKaynaklar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvKaynaklar.Rows.Count) return;

            DataGridViewRow satir = dgvKaynaklar.Rows[e.RowIndex];
            if (satir.Cells["Miktar"].Value == null || satir.Cells["Miktar"].Value == DBNull.Value) return;
            if (satir.Cells["Kritik Eşik"].Value == null || satir.Cells["Kritik Eşik"].Value == DBNull.Value) return;

            int miktar = Convert.ToInt32(satir.Cells["Miktar"].Value);
            int esik = Convert.ToInt32(satir.Cells["Kritik Eşik"].Value);
            if (miktar <= esik)
                e.CellStyle.ForeColor = Tema.Uyari;
        }

        // --- SATIR SEÇİMİ ---

        private void dgvKaynaklar_SelectionChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;

            if (dgvKaynaklar.SelectedRows.Count == 0)
            {
                seciliId = -1;
                ButonVeIpucuGuncelle();
                return;
            }

            DataGridViewRow satir = dgvKaynaklar.SelectedRows[0];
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
                txtKaynakKodu.Text = Convert.ToString(satir.Cells["Kaynak Kodu"].Value);
                txtKaynakAdi.Text = Convert.ToString(satir.Cells["Kaynak Adı"].Value);
                cmbKategori.SelectedItem = Convert.ToString(satir.Cells["Kategori"].Value);
                txtDepoKonumu.Text = Convert.ToString(satir.Cells["Depo"].Value);

                nudMiktar.Value = Sinirla(Convert.ToDecimal(satir.Cells["Miktar"].Value ?? 0), nudMiktar);
                cmbBirim.SelectedItem = Convert.ToString(satir.Cells["Birim"].Value);
                nudKritikEsik.Value = Sinirla(Convert.ToDecimal(satir.Cells["Kritik Eşik"].Value ?? 0), nudKritikEsik);
                nudBirimMaliyet.Value = Sinirla(Convert.ToDecimal(satir.Cells["Birim Maliyet (TL)"].Value ?? 0), nudBirimMaliyet);

                if (DateTime.TryParse(Convert.ToString(satir.Cells["Son Güncelleme"].Value), out DateTime tarih))
                    dtpSonGuncelleme.Value = tarih;

                errDogrulama.Clear();
                StokUyarisiGuncelle();
                degisiklikVar = false;
            }
            finally
            {
                yukleniyor = false;
            }

            ButonVeIpucuGuncelle();
            lblDurum.Text = $"{txtKaynakAdi.Text} düzenleme için seçildi.";
        }

        private static decimal Sinirla(decimal deger, NumericUpDown nud)
        {
            if (deger < nud.Minimum) return nud.Minimum;
            if (deger > nud.Maximum) return nud.Maximum;
            return deger;
        }

        // --- ANLIK DOĞRULAMA VE KRİTİK STOK UYARISI (Hafta 4 & 5) ---

        private string KaynakKoduHatasi()
        {
            string kod = txtKaynakKodu.Text.Trim();
            if (kod.Length == 0) return "";
            if (kod.Length < 3) return "Kaynak kodu en az 3 karakter olmalıdır (ör. KYN-009).";
            if (kod.Contains(" ")) return "Kaynak kodunda boşluk bulunmamalıdır (ör. KYN-009).";
            return "";
        }

        private string KaynakAdiHatasi()
        {
            string ad = txtKaynakAdi.Text.Trim();
            if (ad.Length == 0) return "";
            if (ad.Length < 2) return "Kaynak adı en az 2 karakter olmalıdır (ör. Afet Çadırı).";
            return "";
        }

        private string DepoHatasi()
        {
            string depo = txtDepoKonumu.Text.Trim();
            if (depo.Length == 0) return "";
            if (depo.Length < 3) return "Depo konumu en az 3 karakter olmalıdır (ör. İzmir Bölge Deposu).";
            return "";
        }

        private void txtKaynakKodu_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtKaynakKodu, KaynakKoduHatasi());
            ButonVeIpucuGuncelle();
        }

        private void txtKaynakAdi_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtKaynakAdi, KaynakAdiHatasi());
            ButonVeIpucuGuncelle();
        }

        private void txtDepoKonumu_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtDepoKonumu, DepoHatasi());
            ButonVeIpucuGuncelle();
        }

        private void Alan_TextChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;

            if (sender == txtKaynakKodu && KaynakKoduHatasi() == "") errDogrulama.SetError(txtKaynakKodu, "");
            if (sender == txtKaynakAdi && KaynakAdiHatasi() == "") errDogrulama.SetError(txtKaynakAdi, "");
            if (sender == txtDepoKonumu && DepoHatasi() == "") errDogrulama.SetError(txtDepoKonumu, "");

            ButonVeIpucuGuncelle();
        }

        private void Stok_ValueChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;
            StokUyarisiGuncelle();
        }

        private void Alan_Degisti(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;
            ButonVeIpucuGuncelle();
        }

        /// <summary>
        /// Hafta 4 (Uyarı vs Hata): Kritik eşik altındaki stok SaddleBrown uyarı verir, kaydı engellemez.
        /// </summary>
        private void StokUyarisiGuncelle()
        {
            if (nudMiktar.Value <= nudKritikEsik.Value)
            {
                lblStokUyari.ForeColor = Tema.Uyari;
                lblStokUyari.Text = "Uyarı: Stok miktarı kritik eşiğin altında veya eşit (kayıt engellenmez).";
            }
            else
            {
                lblStokUyari.Text = "";
            }
        }

        private void ButonVeIpucuGuncelle()
        {
            string hata = KaynakKoduHatasi();
            if (hata == "") hata = KaynakAdiHatasi();
            if (hata == "") hata = DepoHatasi();

            bool eksikVar = string.IsNullOrWhiteSpace(txtKaynakKodu.Text)
                         || string.IsNullOrWhiteSpace(txtKaynakAdi.Text)
                         || string.IsNullOrWhiteSpace(txtDepoKonumu.Text);

            if (hata != "")
            {
                lblIpucu.ForeColor = Tema.Hata;
                lblIpucu.Text = hata;
                btnEkle.Enabled = false;
                btnGuncelle.Enabled = false;
            }
            else if (eksikVar)
            {
                lblIpucu.ForeColor = Tema.Ipucu;
                lblIpucu.Text = "Kaydetmek için zorunlu alanları doldurun: Kaynak kodu, kaynak adı ve depo konumu.";
                btnEkle.Enabled = false;
                btnGuncelle.Enabled = false;
            }
            else
            {
                lblIpucu.ForeColor = Tema.Ipucu;
                lblIpucu.Text = seciliId == -1
                    ? "Hazır — yeni yardım kaynağı kaydedebilirsiniz."
                    : "Seçili kaynak güncellenmeye veya silinmeye hazır.";
                btnEkle.Enabled = true;
                btnGuncelle.Enabled = seciliId != -1;
            }

            btnSil.Enabled = seciliId != -1;
        }

        // --- SON GÜVENLİK DOĞRULAMASI ---

        private bool FormuDogrula(int haricId)
        {
            string baslik = haricId == -1 ? "Kaynak eklenemedi" : "Kaynak güncellenemedi";

            if (string.IsNullOrWhiteSpace(txtKaynakKodu.Text))
            {
                errDogrulama.SetError(txtKaynakKodu, "Kaynak kodu zorunludur.");
                Uyar(baslik, "Kaynak kodu yazılmadı.", "Benzersiz bir kaynak kodu yazın (ör. KYN-009).", txtKaynakKodu);
                return false;
            }

            string kodHata = KaynakKoduHatasi();
            if (kodHata != "")
            {
                errDogrulama.SetError(txtKaynakKodu, kodHata);
                Uyar(baslik, "Kaynak kodu geçersiz.", kodHata, txtKaynakKodu);
                return false;
            }

            int ayniKod = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Kaynaklar WHERE KaynakKodu = @kod AND Id <> @id",
                "@kod", txtKaynakKodu.Text.Trim().ToUpperInvariant(),
                "@id", haricId));
            if (ayniKod > 0)
            {
                errDogrulama.SetError(txtKaynakKodu, "Bu kaynak kodu zaten kayıtlı.");
                Uyar(baslik,
                    $"'{txtKaynakKodu.Text.Trim()}' kaynak kodu sistemde zaten kayıtlı.",
                    "Farklı bir kaynak kodu yazın (ör. KYN-010).",
                    txtKaynakKodu);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKaynakAdi.Text))
            {
                errDogrulama.SetError(txtKaynakAdi, "Kaynak adı zorunludur.");
                Uyar(baslik, "Kaynak adı yazılmadı.", "Yardım malzemesinin adını yazın (ör. Aile Tipi Afet Çadırı).", txtKaynakAdi);
                return false;
            }

            string adHata = KaynakAdiHatasi();
            if (adHata != "")
            {
                errDogrulama.SetError(txtKaynakAdi, adHata);
                Uyar(baslik, "Kaynak adı geçersiz.", adHata, txtKaynakAdi);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDepoKonumu.Text))
            {
                errDogrulama.SetError(txtDepoKonumu, "Depo konumu zorunludur.");
                Uyar(baslik, "Depo konumu yazılmadı.", "Kaynağın tutulduğu depoyu yazın (ör. İzmir Bölge Deposu).", txtDepoKonumu);
                return false;
            }

            string depoHata = DepoHatasi();
            if (depoHata != "")
            {
                errDogrulama.SetError(txtDepoKonumu, depoHata);
                Uyar(baslik, "Depo konumu geçersiz.", depoHata, txtDepoKonumu);
                return false;
            }

            return true;
        }

        private void Uyar(string baslik, string neden, string neYapmali, TextBox kutu)
        {
            MessageBox.Show(neden + "\n\n" + neYapmali, baslik,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            kutu.Focus();
            kutu.SelectAll();
        }

        // --- CRUD İŞLEMLERİ ---

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!FormuDogrula(-1))
                return;

            string kod = txtKaynakKodu.Text.Trim().ToUpperInvariant();
            string ad = txtKaynakAdi.Text.Trim();

            Vt.Calistir(
                "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
                "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
                "@kod", kod,
                "@ad", ad,
                "@kat", cmbKategori.Text,
                "@miktar", (int)nudMiktar.Value,
                "@birim", cmbBirim.Text,
                "@esik", (int)nudKritikEsik.Value,
                "@maliyet", (double)nudBirimMaliyet.Value,
                "@depo", txtDepoKonumu.Text.Trim(),
                "@tarih", dtpSonGuncelleme.Value.ToString("yyyy-MM-dd"));

            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = $"{ad} ({kod}) kaydedildi.";
            lblDurum.Text = $"{ad} kaynaklara eklendi.";
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Güncellemek için önce listeden bir kaynak seçin.",
                    "Kaynak seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!FormuDogrula(seciliId))
                return;

            string kod = txtKaynakKodu.Text.Trim().ToUpperInvariant();
            string ad = txtKaynakAdi.Text.Trim();

            Vt.Calistir(
                "UPDATE Kaynaklar SET " +
                "KaynakKodu = @kod, KaynakAdi = @ad, Kategori = @kat, Miktar = @miktar, " +
                "Birim = @birim, KritikEsik = @esik, BirimMaliyet = @maliyet, " +
                "DepoKonumu = @depo, SonGuncelleme = @tarih " +
                "WHERE Id = @id",
                "@kod", kod,
                "@ad", ad,
                "@kat", cmbKategori.Text,
                "@miktar", (int)nudMiktar.Value,
                "@birim", cmbBirim.Text,
                "@esik", (int)nudKritikEsik.Value,
                "@maliyet", (double)nudBirimMaliyet.Value,
                "@depo", txtDepoKonumu.Text.Trim(),
                "@tarih", dtpSonGuncelleme.Value.ToString("yyyy-MM-dd"),
                "@id", seciliId);

            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = $"{ad} güncellendi.";
            lblDurum.Text = $"{ad} ({kod}) güncellendi.";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Silmek için önce listeden bir kaynak seçin.",
                    "Kaynak seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string kaynakBilgi = $"{txtKaynakAdi.Text.Trim()} ({txtKaynakKodu.Text.Trim()})";

            // Hafta 11: Bağlı görevlendirme kontrolü (FOREIGN KEY koruması)
            int bagliGorev = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Gorevlendirmeler WHERE KaynakId = @id",
                "@id", seciliId));

            if (bagliGorev > 0)
            {
                MessageBox.Show(
                    $"{kaynakBilgi} kaynağı {bagliGorev} adet saha görevlendirmesinde kullanılıyor.\n\n" +
                    "Önce Saha Görevlendirmeleri ekranından bu kaynağı kullanan kayıtları kaldırın.",
                    "Kaynak silinemedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                $"{kaynakBilgi} kaynağı silinecek. Bu işlem geri alınamaz.\n\nSilinsin mi?",
                "Kaynağı sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
                return;

            Vt.Calistir("DELETE FROM Kaynaklar WHERE Id = @id", "@id", seciliId);

            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = $"{kaynakBilgi} silindi.";
            lblDurum.Text = $"{kaynakBilgi} kaydı silindi.";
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
                d.FileName = "kaynaklar.csv";
                if (d.ShowDialog(this) != DialogResult.OK)
                    return;

                int adet = Tema.DataGridViewCsvKaydet(dgvKaynaklar, d.FileName);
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
                txtKaynakKodu.Clear();
                txtKaynakAdi.Clear();
                if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
                txtDepoKonumu.Clear();
                nudMiktar.Value = 50;
                if (cmbBirim.Items.Count > 0) cmbBirim.SelectedIndex = 0;
                nudKritikEsik.Value = 20;
                nudBirimMaliyet.Value = 100;
                dtpSonGuncelleme.Value = DateTime.Today;

                lblStokUyari.Text = "";
                errDogrulama.Clear();
                dgvKaynaklar.ClearSelection();
                seciliId = -1;
                degisiklikVar = false;
            }
            finally
            {
                yukleniyor = false;
            }

            ButonVeIpucuGuncelle();
            if (odakVer)
            {
                txtKaynakKodu.Focus();
                lblDurum.Text = "Form temizlendi — yeni yardım kaynağı girebilirsiniz.";
            }
        }
    }
}
