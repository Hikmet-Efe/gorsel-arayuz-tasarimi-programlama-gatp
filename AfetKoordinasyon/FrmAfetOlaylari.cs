using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Afet Olayları Yönetimi ekranı (Ana Varlık — Hafta 3, 4, 5, 10, 11, 12).
    /// Ekle, Güncelle, Onaylı Sil, Anlık Arama, Tür/Durum Filtreleme ve anlık doğrulama içerir.
    /// </summary>
    public partial class FrmAfetOlaylari : Form
    {
        // Seçili satırın veritabanı Id değeri (-1: hiçbir kayıt seçili değil)
        private int seciliId = -1;

        // Liste veya form programatik olarak doldurulurken olayların gereksiz tetiklenmesini engeller
        private bool yukleniyor = false;

        // Kullanıcının kaydetmediği değişiklik olup olmadığını izler (FormClosing koruması için)
        private bool degisiklikVar = false;

        public FrmAfetOlaylari()
        {
            // Hafta 11: Olaylar yalnızca FrmAfetOlaylari.Designer.cs içinde bağlıdır.
            InitializeComponent();
        }

        // --- FORM AÇILIŞ VE KAPANIŞ ---

        private void FrmAfetOlaylari_Load(object sender, EventArgs e)
        {
            yukleniyor = true;

            // Hafta 5 (AutoComplete): Türkiye illeri otomatik tamamlama listesi bağlanır.
            txtIl.AutoCompleteCustomSource = Tema.TurkiyeIlleri();

            if (cmbOlayTuru.Items.Count > 0) cmbOlayTuru.SelectedIndex = 0;
            if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;
            if (cmbFiltreTur.Items.Count > 0) cmbFiltreTur.SelectedIndex = 0;
            if (cmbFiltreDurum.Items.Count > 0) cmbFiltreDurum.SelectedIndex = 0;

            dtpTarih.Value = DateTime.Today;
            yukleniyor = false;

            ListeyiYukle();
            FormuTemizle(false);
            lblDurum.Text = "Yeni afet olayı ekleyebilir veya listeden bir kayıt seçerek düzenleyebilirsiniz.";
        }

        private void FrmAfetOlaylari_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.WindowsShutDown || !degisiklikVar)
                return;

            // Hafta 8 & 10: Kaydedilmemiş değişiklik varsa güvenli varsayılan (Hayır) ile onay iste.
            DialogResult cevap = MessageBox.Show(
                "Formda kaydedilmemiş değişiklikler bulunuyor. Pencere kapatılırsa değişiklikler kaybolacak.\n\nYine de kapatmak istiyor musunuz?",
                "Kaydedilmemiş değişiklik",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap == DialogResult.No)
                e.Cancel = true;
        }

        // --- LİSTELEME, ANLIK ARAMA VE FİLTRELEME (Hafta 12 Kalıbı) ---

        /// <summary>
        /// Arama metni, afet türü ve durum filtrelerine göre AfetOlaylari tablosunu yükler.
        /// </summary>
        private void ListeyiYukle()
        {
            yukleniyor = true;
            try
            {
                string ara = "%" + txtAra.Text.Trim() + "%";
                string tur = string.IsNullOrEmpty(cmbFiltreTur.Text) ? "Tümü" : cmbFiltreTur.Text;
                string durum = string.IsNullOrEmpty(cmbFiltreDurum.Text) ? "Tümü" : cmbFiltreDurum.Text;

                DataTable tablo = Vt.Tablo(
                    "SELECT Id, " +
                    "OlayKodu AS [Olay Kodu], " +
                    "OlayTuru AS [Afet Türü], " +
                    "Il AS [İl], " +
                    "Ilce AS [İlçe], " +
                    "Tarih, " +
                    "SiddetSeviyesi AS [Şiddet], " +
                    "EtkilenenKisi AS [Etkilenen], " +
                    "Durum, " +
                    "AcilYardimGerekli, " +
                    "Aciklama " +
                    "FROM AfetOlaylari " +
                    "WHERE (OlayKodu LIKE @ara OR Il LIKE @ara OR Ilce LIKE @ara) " +
                    "  AND (@tur = 'Tümü' OR OlayTuru = @tur) " +
                    "  AND (@durum = 'Tümü' OR Durum = @durum) " +
                    "ORDER BY Tarih DESC, Id DESC",
                    "@ara", ara,
                    "@tur", tur,
                    "@durum", durum);

                dgvOlaylar.DataSource = tablo;

                // Hafta 12: Kullanıcıya anlamsız teknik Id ve uzun detay sütunları gizlenir.
                if (dgvOlaylar.Columns.Contains("Id")) dgvOlaylar.Columns["Id"].Visible = false;
                if (dgvOlaylar.Columns.Contains("AcilYardimGerekli")) dgvOlaylar.Columns["AcilYardimGerekli"].Visible = false;
                if (dgvOlaylar.Columns.Contains("Aciklama")) dgvOlaylar.Columns["Aciklama"].Visible = false;

                // İlk satır kendiliğinden seçilip sol kutuları doldurmasın.
                dgvOlaylar.ClearSelection();
                seciliId = -1;

                // Sonuç sayısı daima görünür (Hafta 9 & 12)
                lblSayi.Text = $"{dgvOlaylar.Rows.Count} olay";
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

        // --- SATIR SEÇİMİ (Hafta 12 SelectionChanged Kalıbı) ---

        private void dgvOlaylar_SelectionChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;

            if (dgvOlaylar.SelectedRows.Count == 0)
            {
                seciliId = -1;
                ButonVeIpucuGuncelle();
                return;
            }

            DataGridViewRow satir = dgvOlaylar.SelectedRows[0];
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
                txtOlayKodu.Text = Convert.ToString(satir.Cells["Olay Kodu"].Value);
                cmbOlayTuru.SelectedItem = Convert.ToString(satir.Cells["Afet Türü"].Value);
                txtIl.Text = Convert.ToString(satir.Cells["İl"].Value);
                txtIlce.Text = Convert.ToString(satir.Cells["İlçe"].Value);

                if (DateTime.TryParse(Convert.ToString(satir.Cells["Tarih"].Value), out DateTime tarih))
                    dtpTarih.Value = tarih;

                SiddetSec(Convert.ToString(satir.Cells["Şiddet"].Value));

                decimal etkilenen = Convert.ToDecimal(satir.Cells["Etkilenen"].Value ?? 0);
                if (etkilenen < nudEtkilenen.Minimum) etkilenen = nudEtkilenen.Minimum;
                if (etkilenen > nudEtkilenen.Maximum) etkilenen = nudEtkilenen.Maximum;
                nudEtkilenen.Value = etkilenen;

                cmbDurum.SelectedItem = Convert.ToString(satir.Cells["Durum"].Value);
                chkAcilYardim.Checked = Convert.ToInt32(satir.Cells["AcilYardimGerekli"].Value ?? 0) == 1;
                txtAciklama.Text = Convert.ToString(satir.Cells["Aciklama"].Value ?? "");

                errDogrulama.Clear();
                TarihUyarisiGuncelle();
                degisiklikVar = false;
            }
            finally
            {
                yukleniyor = false;
            }

            ButonVeIpucuGuncelle();
            lblDurum.Text = $"{txtOlayKodu.Text} kodlu olay düzenleme için seçildi.";
        }

        // --- ANLIK DOĞRULAMA VE GERİ BİLDİRİM (Hafta 4 & 5) ---

        private string OlayKoduHatasi()
        {
            string kod = txtOlayKodu.Text.Trim();
            if (kod.Length == 0) return ""; // Boş alan ilk açılışta kırmızı yapılmaz (Eksik hâli)
            if (kod.Length < 3) return "Olay kodu en az 3 karakter olmalıdır (ör. AFT-2026-007).";
            if (kod.Contains(" ")) return "Olay kodunda boşluk bulunmamalıdır (ör. AFT-2026-007).";
            return "";
        }

        private string IlHatasi()
        {
            string il = txtIl.Text.Trim();
            if (il.Length == 0) return "";
            if (il.Length < 2) return "İl adı en az 2 harf olmalıdır (ör. İzmir).";
            if (RakamIceriyorMu(il)) return "İl adı rakam içeremez (ör. İzmir).";
            return "";
        }

        private string IlceHatasi()
        {
            string ilce = txtIlce.Text.Trim();
            if (ilce.Length == 0) return "";
            if (ilce.Length < 2) return "İlçe adı en az 2 harf olmalıdır (ör. Bayraklı).";
            if (RakamIceriyorMu(ilce)) return "İlçe adı rakam içeremez (ör. Bayraklı).";
            return "";
        }

        private static bool RakamIceriyorMu(string metin)
        {
            foreach (char c in metin)
            {
                if (char.IsDigit(c)) return true;
            }
            return false;
        }

        private void txtOlayKodu_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtOlayKodu, OlayKoduHatasi());
            ButonVeIpucuGuncelle();
        }

        private void txtIl_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtIl, IlHatasi());
            ButonVeIpucuGuncelle();
        }

        private void txtIlce_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtIlce, IlceHatasi());
            ButonVeIpucuGuncelle();
        }

        private void Alan_TextChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;

            // Hafta 4: Kullanıcı hatayı düzelttiği anda ErrorProvider hemen temizlenir.
            if (sender == txtOlayKodu && OlayKoduHatasi() == "") errDogrulama.SetError(txtOlayKodu, "");
            if (sender == txtIl && IlHatasi() == "") errDogrulama.SetError(txtIl, "");
            if (sender == txtIlce && IlceHatasi() == "") errDogrulama.SetError(txtIlce, "");

            ButonVeIpucuGuncelle();
        }

        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;
            TarihUyarisiGuncelle();
        }

        private void Alan_Degisti(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;
            ButonVeIpucuGuncelle();
        }

        /// <summary>
        /// Hafta 4 (Uyarı vs Hata): İleri tarihli bildirimde engelleyici olmayan SaddleBrown uyarı gösterir.
        /// </summary>
        private void TarihUyarisiGuncelle()
        {
            if (dtpTarih.Value.Date > DateTime.Today)
            {
                lblTarihUyari.ForeColor = Tema.Uyari;
                lblTarihUyari.Text = "Uyarı: İleri tarihli bildirim seçildi (kayıt engellenmez).";
            }
            else
            {
                lblTarihUyari.Text = "";
            }
        }

        /// <summary>
        /// Hafta 5: lblIpucu 3 hâlini (Hatalı / Eksik / Hazır) ve işlem butonlarının durumunu günceller.
        /// </summary>
        private void ButonVeIpucuGuncelle()
        {
            string hata = OlayKoduHatasi();
            if (hata == "") hata = IlHatasi();
            if (hata == "") hata = IlceHatasi();

            bool eksikVar = string.IsNullOrWhiteSpace(txtOlayKodu.Text)
                         || string.IsNullOrWhiteSpace(txtIl.Text)
                         || string.IsNullOrWhiteSpace(txtIlce.Text);

            if (hata != "")
            {
                // Hatalı hâli: Firebrick + hata açıklaması
                lblIpucu.ForeColor = Tema.Hata;
                lblIpucu.Text = hata;
                btnEkle.Enabled = false;
                btnGuncelle.Enabled = false;
            }
            else if (eksikVar)
            {
                // Eksik hâli: DimGray (kırmızı yapılmaz!) + Hafta 4 kuralı: Kaydet/Ekle pasif, nedeni ipucunda
                lblIpucu.ForeColor = Tema.Ipucu;
                lblIpucu.Text = "Kaydetmek için zorunlu alanları doldurun: Olay kodu, il ve ilçe.";
                btnEkle.Enabled = false;
                btnGuncelle.Enabled = false;
            }
            else
            {
                // Hazır hâli: DimGray
                lblIpucu.ForeColor = Tema.Ipucu;
                lblIpucu.Text = seciliId == -1
                    ? "Hazır — yeni afet olayı kaydedebilirsiniz."
                    : "Seçili afet olayı güncellenmeye veya silinmeye hazır.";
                btnEkle.Enabled = true;
                btnGuncelle.Enabled = seciliId != -1;
            }

            btnSil.Enabled = seciliId != -1;
        }

        // --- SON GÜVENLİK DOĞRULAMASI + 3 PARÇALI UYARI (Hafta 10 & 12) ---

        /// <summary>
        /// Ekleme (haricId = -1) veya güncelleme (haricId = seciliId) öncesi tüm alanları ve benzersizliği denetler.
        /// </summary>
        private bool FormuDogrula(int haricId)
        {
            string baslik = haricId == -1 ? "Afet olayı eklenemedi" : "Afet olayı güncellenemedi";

            if (string.IsNullOrWhiteSpace(txtOlayKodu.Text))
            {
                errDogrulama.SetError(txtOlayKodu, "Olay kodu zorunludur.");
                Uyar(baslik, "Olay kodu yazılmadı.", "Benzersiz bir olay kodu yazın (ör. AFT-2026-007).", txtOlayKodu);
                return false;
            }

            string kodHata = OlayKoduHatasi();
            if (kodHata != "")
            {
                errDogrulama.SetError(txtOlayKodu, kodHata);
                Uyar(baslik, "Olay kodu geçersiz.", kodHata, txtOlayKodu);
                return false;
            }

            // Hafta 12: Güncellemede kendi kaydını hariç tutan mükerrer kod kontrolü (Id <> @id)
            int ayniKod = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM AfetOlaylari WHERE OlayKodu = @kod AND Id <> @id",
                "@kod", txtOlayKodu.Text.Trim().ToUpperInvariant(),
                "@id", haricId));
            if (ayniKod > 0)
            {
                errDogrulama.SetError(txtOlayKodu, "Bu olay kodu zaten kayıtlı.");
                Uyar(baslik,
                    $"'{txtOlayKodu.Text.Trim()}' olay kodu sistemde zaten kayıtlı.",
                    "Farklı ve benzersiz bir olay kodu yazın (ör. AFT-2026-008).",
                    txtOlayKodu);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtIl.Text))
            {
                errDogrulama.SetError(txtIl, "İl adı zorunludur.");
                Uyar(baslik, "İl adı yazılmadı.", "Afetin meydana geldiği ili yazın (ör. İzmir).", txtIl);
                return false;
            }

            string ilHata = IlHatasi();
            if (ilHata != "")
            {
                errDogrulama.SetError(txtIl, ilHata);
                Uyar(baslik, "İl adı geçersiz.", ilHata, txtIl);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtIlce.Text))
            {
                errDogrulama.SetError(txtIlce, "İlçe adı zorunludur.");
                Uyar(baslik, "İlçe adı yazılmadı.", "Afetin meydana geldiği ilçeyi yazın (ör. Bayraklı).", txtIlce);
                return false;
            }

            string ilceHata = IlceHatasi();
            if (ilceHata != "")
            {
                errDogrulama.SetError(txtIlce, ilceHata);
                Uyar(baslik, "İlçe adı geçersiz.", ilceHata, txtIlce);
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

        // --- CRUD İŞLEMLERİ (EKLE, GÜNCELLE, SİL, TEMİZLE) ---

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!FormuDogrula(-1))
                return;

            string kod = txtOlayKodu.Text.Trim().ToUpperInvariant();
            Vt.Calistir(
                "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
                "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
                "@kod", kod,
                "@tur", cmbOlayTuru.Text,
                "@il", txtIl.Text.Trim(),
                "@ilce", txtIlce.Text.Trim(),
                "@tarih", dtpTarih.Value.ToString("yyyy-MM-dd"),
                "@siddet", SeciliSiddet(),
                "@etkilenen", (int)nudEtkilenen.Value,
                "@durum", cmbDurum.Text,
                "@acil", chkAcilYardim.Checked ? 1 : 0,
                "@aciklama", txtAciklama.Text.Trim());

            ListeyiYukle();
            FormuTemizle(false);

            // Hafta 10: Başarılı kayıtta gereksiz MessageBox açılmaz, form içi sessiz bildirim verilir.
            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = $"{kod} kodlu afet olayı kaydedildi.";
            lblDurum.Text = $"{kod} kodlu afet olayı başarıyla eklendi.";
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Güncellemek için önce listeden bir afet olayı seçin.",
                    "Olay seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!FormuDogrula(seciliId))
                return;

            string kod = txtOlayKodu.Text.Trim().ToUpperInvariant();

            // Hafta 12 Altın Kural: UPDATE sorgusunda mutlaka WHERE Id = @id bulunur!
            Vt.Calistir(
                "UPDATE AfetOlaylari SET " +
                "OlayKodu = @kod, OlayTuru = @tur, Il = @il, Ilce = @ilce, Tarih = @tarih, " +
                "SiddetSeviyesi = @siddet, EtkilenenKisi = @etkilenen, Durum = @durum, " +
                "AcilYardimGerekli = @acil, Aciklama = @aciklama " +
                "WHERE Id = @id",
                "@kod", kod,
                "@tur", cmbOlayTuru.Text,
                "@il", txtIl.Text.Trim(),
                "@ilce", txtIlce.Text.Trim(),
                "@tarih", dtpTarih.Value.ToString("yyyy-MM-dd"),
                "@siddet", SeciliSiddet(),
                "@etkilenen", (int)nudEtkilenen.Value,
                "@durum", cmbDurum.Text,
                "@acil", chkAcilYardim.Checked ? 1 : 0,
                "@aciklama", txtAciklama.Text.Trim(),
                "@id", seciliId);

            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = $"{kod} kodlu afet olayı güncellendi.";
            lblDurum.Text = $"{kod} kodlu afet olayı güncellendi.";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Silmek için önce listeden bir afet olayı seçin.",
                    "Olay seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string olayBilgi = $"{txtOlayKodu.Text.Trim()} ({txtIl.Text.Trim()} / {txtIlce.Text.Trim()})";

            // Hafta 11: FOREIGN KEY hatasına düşmeden önce bağlı görevlendirme kontrolü
            int bagliGorev = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Gorevlendirmeler WHERE OlayId = @id",
                "@id", seciliId));

            if (bagliGorev > 0)
            {
                MessageBox.Show(
                    $"{olayBilgi} olayına bağlı {bagliGorev} adet saha görevlendirmesi bulunuyor.\n\n" +
                    "Önce Saha Görevlendirmeleri ekranından bu olaya ait görevlendirmeleri silin.",
                    "Afet olayı silinemedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Hafta 10: Onaylı silme — NE silinecek + "Bu işlem geri alınamaz." + Warning + Button2 (Hayır)
            DialogResult cevap = MessageBox.Show(
                $"{olayBilgi} afet olayı silinecek. Bu işlem geri alınamaz.\n\nSilinsin mi?",
                "Afet olayını sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
                return;

            // Hafta 12 Altın Kural: DELETE sorgusunda mutlaka WHERE Id = @id bulunur!
            Vt.Calistir("DELETE FROM AfetOlaylari WHERE Id = @id", "@id", seciliId);

            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = $"{olayBilgi} kaydı silindi.";
            lblDurum.Text = $"{olayBilgi} afet olayı silindi.";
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
                d.FileName = "afet_olaylari.csv";
                if (d.ShowDialog(this) != DialogResult.OK)
                    return;

                int adet = Tema.DataGridViewCsvKaydet(dgvOlaylar, d.FileName);
                lblIpucu.ForeColor = Tema.Basari;
                lblIpucu.Text = $"{adet} kayıt CSV olarak dışa aktarıldı.";
                lblDurum.Text = $"{adet} kayıt CSV olarak dışa aktarıldı: {Path.GetFileName(d.FileName)}";
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        // --- YARDIMCI METOTLAR ---

        private void FormuTemizle(bool odakVer)
        {
            yukleniyor = true;
            try
            {
                txtOlayKodu.Clear();
                if (cmbOlayTuru.Items.Count > 0) cmbOlayTuru.SelectedIndex = 0;
                txtIl.Clear();
                txtIlce.Clear();
                dtpTarih.Value = DateTime.Today;
                rdbOrta.Checked = true;
                nudEtkilenen.Value = 0;
                if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;
                chkAcilYardim.Checked = true;
                txtAciklama.Clear();

                lblTarihUyari.Text = "";
                errDogrulama.Clear();
                dgvOlaylar.ClearSelection();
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
                txtOlayKodu.Focus();
                lblDurum.Text = "Form temizlendi — yeni afet olayı girebilirsiniz.";
            }
        }

        private string SeciliSiddet()
        {
            if (rdbDusuk.Checked) return "Düşük";
            if (rdbYuksek.Checked) return "Yüksek";
            if (rdbKritik.Checked) return "Kritik";
            return "Orta";
        }

        private void SiddetSec(string siddet)
        {
            switch (siddet)
            {
                case "Düşük": rdbDusuk.Checked = true; break;
                case "Yüksek": rdbYuksek.Checked = true; break;
                case "Kritik": rdbKritik.Checked = true; break;
                default: rdbOrta.Checked = true; break;
            }
        }
    }
}
