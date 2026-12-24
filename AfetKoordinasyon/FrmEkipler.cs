using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Müdahale Ekipleri Yönetimi ekranı (Ana Varlık — Hafta 3, 4, 5, 10, 11, 12).
    /// CheckedListBox donanım seçimi, TEXT telefon koruması, anlık arama ve uzmanlık/müsaitlik filtreleri içerir.
    /// </summary>
    public partial class FrmEkipler : Form
    {
        private int seciliId = -1;
        private bool yukleniyor = false;
        private bool degisiklikVar = false;

        public FrmEkipler()
        {
            // Hafta 11: Olaylar yalnızca FrmEkipler.Designer.cs içinde bağlıdır.
            InitializeComponent();
        }

        // --- FORM AÇILIŞ VE KAPANIŞ ---

        private void FrmEkipler_Load(object sender, EventArgs e)
        {
            yukleniyor = true;

            if (cmbUzmanlik.Items.Count > 0) cmbUzmanlik.SelectedIndex = 0;
            if (cmbFiltreUzmanlik.Items.Count > 0) cmbFiltreUzmanlik.SelectedIndex = 0;
            if (cmbFiltreMusait.Items.Count > 0) cmbFiltreMusait.SelectedIndex = 0;

            yukleniyor = false;

            ListeyiYukle();
            FormuTemizle(false);
            lblDurum.Text = "Yeni müdahale ekibi ekleyebilir veya listeden bir ekip seçebilirsiniz.";
        }

        private void FrmEkipler_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.WindowsShutDown || !degisiklikVar)
                return;

            DialogResult cevap = MessageBox.Show(
                "Ekip formunda kaydedilmemiş değişiklikler var. Pencere kapatılırsa değişiklikler kaybolacak.\n\nYine de kapatmak istiyor musunuz?",
                "Kaydedilmemiş değişiklik",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap == DialogResult.No)
                e.Cancel = true;
        }

        // --- LİSTELEME, ANLIK ARAMA VE FİLTRELEME (Hafta 12) ---

        private void ListeyiYukle()
        {
            yukleniyor = true;
            try
            {
                string ara = "%" + txtAra.Text.Trim() + "%";
                string uzmanlik = string.IsNullOrEmpty(cmbFiltreUzmanlik.Text) ? "Tümü" : cmbFiltreUzmanlik.Text;
                string musaitDurum = string.IsNullOrEmpty(cmbFiltreMusait.Text) ? "Tümü" : cmbFiltreMusait.Text;

                DataTable tablo = Vt.Tablo(
                    "SELECT Id, " +
                    "EkipKodu AS [Ekip Kodu], " +
                    "EkipAdi AS [Ekip Adı], " +
                    "Uzmanlik AS [Uzmanlık], " +
                    "LiderAdSoyad AS [Ekip Lideri], " +
                    "Telefon, " +
                    "PersonelSayisi AS [Personel], " +
                    "CASE WHEN Musait = 1 THEN 'Müsait' ELSE 'Görevde' END AS [Durum], " +
                    "Musait, " +
                    "Donanimlar " +
                    "FROM Ekipler " +
                    "WHERE (EkipKodu LIKE @ara OR EkipAdi LIKE @ara OR LiderAdSoyad LIKE @ara) " +
                    "  AND (@uzm = 'Tümü' OR Uzmanlik = @uzm) " +
                    "  AND (@durum = 'Tümü' OR (@durum = 'Müsait' AND Musait = 1) OR (@durum = 'Görevde' AND Musait = 0)) " +
                    "ORDER BY EkipAdi",
                    "@ara", ara,
                    "@uzm", uzmanlik,
                    "@durum", musaitDurum);

                dgvEkipler.DataSource = tablo;

                if (dgvEkipler.Columns.Contains("Id")) dgvEkipler.Columns["Id"].Visible = false;
                if (dgvEkipler.Columns.Contains("Musait")) dgvEkipler.Columns["Musait"].Visible = false;
                if (dgvEkipler.Columns.Contains("Donanimlar")) dgvEkipler.Columns["Donanimlar"].Visible = false;

                dgvEkipler.ClearSelection();
                seciliId = -1;

                lblSayi.Text = $"{dgvEkipler.Rows.Count} ekip";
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

        private void dgvEkipler_SelectionChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;

            if (dgvEkipler.SelectedRows.Count == 0)
            {
                seciliId = -1;
                ButonVeIpucuGuncelle();
                return;
            }

            DataGridViewRow satir = dgvEkipler.SelectedRows[0];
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
                txtEkipKodu.Text = Convert.ToString(satir.Cells["Ekip Kodu"].Value);
                txtEkipAdi.Text = Convert.ToString(satir.Cells["Ekip Adı"].Value);
                cmbUzmanlik.SelectedItem = Convert.ToString(satir.Cells["Uzmanlık"].Value);
                txtLider.Text = Convert.ToString(satir.Cells["Ekip Lideri"].Value);
                txtTelefon.Text = Convert.ToString(satir.Cells["Telefon"].Value);

                decimal personel = Convert.ToDecimal(satir.Cells["Personel"].Value ?? 1);
                if (personel < nudPersonel.Minimum) personel = nudPersonel.Minimum;
                if (personel > nudPersonel.Maximum) personel = nudPersonel.Maximum;
                nudPersonel.Value = personel;

                chkMusait.Checked = Convert.ToInt32(satir.Cells["Musait"].Value ?? 1) == 1;
                DonanimlariYukle(Convert.ToString(satir.Cells["Donanimlar"].Value ?? ""));

                errDogrulama.Clear();
                degisiklikVar = false;
            }
            finally
            {
                yukleniyor = false;
            }

            ButonVeIpucuGuncelle();
            lblDurum.Text = $"{txtEkipAdi.Text} düzenleme için seçildi.";
        }

        // --- ANLIK DOĞRULAMA (Hafta 4 & 5) ---

        private string EkipKoduHatasi()
        {
            string kod = txtEkipKodu.Text.Trim();
            if (kod.Length == 0) return "";
            if (kod.Length < 3) return "Ekip kodu en az 3 karakter olmalıdır (ör. EKP-007).";
            if (kod.Contains(" ")) return "Ekip kodunda boşluk bulunmamalıdır (ör. EKP-007).";
            return "";
        }

        private string EkipAdiHatasi()
        {
            string ad = txtEkipAdi.Text.Trim();
            if (ad.Length == 0) return "";
            if (ad.Length < 3) return "Ekip adı en az 3 karakter olmalıdır (ör. Bursa Arama Kurtarma Timi).";
            return "";
        }

        private string LiderHatasi()
        {
            string lider = txtLider.Text.Trim();
            if (lider.Length == 0) return "";
            if (lider.Length < 3) return "Ekip lideri ad soyad en az 3 karakter olmalıdır (ör. Ali Yılmaz).";
            foreach (char c in lider)
            {
                if (char.IsDigit(c)) return "Ekip lideri adında rakam bulunmamalıdır (ör. Ali Yılmaz).";
            }
            return "";
        }

        private string TelefonHatasi()
        {
            string tel = txtTelefon.Text.Trim();
            if (tel.Length == 0) return "";

            int rakamSayisi = 0;
            foreach (char c in tel)
            {
                if (char.IsDigit(c))
                {
                    rakamSayisi++;
                }
                else if (c != ' ' && c != '-' && c != '(' && c != ')')
                {
                    return "Telefon yalnızca rakam ve boşluk içerebilir (ör. 0532 123 45 67).";
                }
            }

            if (rakamSayisi < 10 || rakamSayisi > 11)
                return "Telefon numarası 10 veya 11 haneli olmalıdır (ör. 0532 123 45 67).";

            if (rakamSayisi == 11 && !tel.StartsWith("0"))
                return "11 haneli telefon numarası 0 ile başlamalıdır (ör. 0532 123 45 67).";

            return "";
        }

        private void txtEkipKodu_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtEkipKodu, EkipKoduHatasi());
            ButonVeIpucuGuncelle();
        }

        private void txtEkipAdi_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtEkipAdi, EkipAdiHatasi());
            ButonVeIpucuGuncelle();
        }

        private void txtLider_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtLider, LiderHatasi());
            ButonVeIpucuGuncelle();
        }

        private void txtTelefon_Leave(object sender, EventArgs e)
        {
            errDogrulama.SetError(txtTelefon, TelefonHatasi());
            ButonVeIpucuGuncelle();
        }

        private void Alan_TextChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;

            if (sender == txtEkipKodu && EkipKoduHatasi() == "") errDogrulama.SetError(txtEkipKodu, "");
            if (sender == txtEkipAdi && EkipAdiHatasi() == "") errDogrulama.SetError(txtEkipAdi, "");
            if (sender == txtLider && LiderHatasi() == "") errDogrulama.SetError(txtLider, "");
            if (sender == txtTelefon && TelefonHatasi() == "") errDogrulama.SetError(txtTelefon, "");

            ButonVeIpucuGuncelle();
        }

        private void Alan_Degisti(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;
            ButonVeIpucuGuncelle();
        }

        private void clbDonanim_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (yukleniyor) return;
            degisiklikVar = true;
        }

        private void ButonVeIpucuGuncelle()
        {
            string hata = EkipKoduHatasi();
            if (hata == "") hata = EkipAdiHatasi();
            if (hata == "") hata = LiderHatasi();
            if (hata == "") hata = TelefonHatasi();

            bool eksikVar = string.IsNullOrWhiteSpace(txtEkipKodu.Text)
                         || string.IsNullOrWhiteSpace(txtEkipAdi.Text)
                         || string.IsNullOrWhiteSpace(txtLider.Text)
                         || string.IsNullOrWhiteSpace(txtTelefon.Text);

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
                lblIpucu.Text = "Kaydetmek için zorunlu alanları doldurun: Ekip kodu, ekip adı, lider ve telefon.";
                btnEkle.Enabled = false;
                btnGuncelle.Enabled = false;
            }
            else
            {
                lblIpucu.ForeColor = Tema.Ipucu;
                lblIpucu.Text = seciliId == -1
                    ? "Hazır — yeni müdahale ekibi kaydedebilirsiniz."
                    : "Seçili ekip güncellenmeye veya silinmeye hazır.";
                btnEkle.Enabled = true;
                btnGuncelle.Enabled = seciliId != -1;
            }

            btnSil.Enabled = seciliId != -1;
        }

        // --- SON GÜVENLİK DOĞRULAMASI (Hafta 10 & 12) ---

        private bool FormuDogrula(int haricId)
        {
            string baslik = haricId == -1 ? "Ekip eklenemedi" : "Ekip güncellenemedi";

            if (string.IsNullOrWhiteSpace(txtEkipKodu.Text))
            {
                errDogrulama.SetError(txtEkipKodu, "Ekip kodu zorunludur.");
                Uyar(baslik, "Ekip kodu yazılmadı.", "Benzersiz bir ekip kodu yazın (ör. EKP-007).", txtEkipKodu);
                return false;
            }

            string kodHata = EkipKoduHatasi();
            if (kodHata != "")
            {
                errDogrulama.SetError(txtEkipKodu, kodHata);
                Uyar(baslik, "Ekip kodu geçersiz.", kodHata, txtEkipKodu);
                return false;
            }

            // Hafta 12: Güncellemede kendi kodunu hariç tutan benzersizlik kontrolü
            int ayniKod = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Ekipler WHERE EkipKodu = @kod AND Id <> @id",
                "@kod", txtEkipKodu.Text.Trim().ToUpperInvariant(),
                "@id", haricId));
            if (ayniKod > 0)
            {
                errDogrulama.SetError(txtEkipKodu, "Bu ekip kodu zaten kayıtlı.");
                Uyar(baslik,
                    $"'{txtEkipKodu.Text.Trim()}' ekip kodu sistemde zaten kayıtlı.",
                    "Farklı bir ekip kodu girin (ör. EKP-008).",
                    txtEkipKodu);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEkipAdi.Text))
            {
                errDogrulama.SetError(txtEkipAdi, "Ekip adı zorunludur.");
                Uyar(baslik, "Ekip adı yazılmadı.", "Ekibin tam adını yazın (ör. Bursa Arama Kurtarma Timi).", txtEkipAdi);
                return false;
            }

            string adHata = EkipAdiHatasi();
            if (adHata != "")
            {
                errDogrulama.SetError(txtEkipAdi, adHata);
                Uyar(baslik, "Ekip adı geçersiz.", adHata, txtEkipAdi);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLider.Text))
            {
                errDogrulama.SetError(txtLider, "Ekip lideri zorunludur.");
                Uyar(baslik, "Ekip lideri yazılmadı.", "Ekip liderinin adını ve soyadını yazın (ör. Ali Yılmaz).", txtLider);
                return false;
            }

            string liderHata = LiderHatasi();
            if (liderHata != "")
            {
                errDogrulama.SetError(txtLider, liderHata);
                Uyar(baslik, "Ekip lideri adı geçersiz.", liderHata, txtLider);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                errDogrulama.SetError(txtTelefon, "Telefon numarası zorunludur.");
                Uyar(baslik, "Telefon numarası yazılmadı.", "İletişim telefonunu yazın (ör. 0532 123 45 67).", txtTelefon);
                return false;
            }

            string telHata = TelefonHatasi();
            if (telHata != "")
            {
                errDogrulama.SetError(txtTelefon, telHata);
                Uyar(baslik, "Telefon numarası geçersiz.", telHata, txtTelefon);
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

            string kod = txtEkipKodu.Text.Trim().ToUpperInvariant();
            string ad = txtEkipAdi.Text.Trim();

            Vt.Calistir(
                "INSERT INTO Ekipler (EkipKodu, EkipAdi, Uzmanlik, LiderAdSoyad, Telefon, PersonelSayisi, Donanimlar, Musait) " +
                "VALUES (@kod, @ad, @uzm, @lider, @tel, @pers, @don, @musait)",
                "@kod", kod,
                "@ad", ad,
                "@uzm", cmbUzmanlik.Text,
                "@lider", txtLider.Text.Trim(),
                "@tel", txtTelefon.Text.Trim(),
                "@pers", (int)nudPersonel.Value,
                "@don", SeciliDonanimlarMetni(),
                "@musait", chkMusait.Checked ? 1 : 0);

            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = $"{ad} ({kod}) kaydedildi.";
            lblDurum.Text = $"{ad} başarıyla eklendi.";
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Güncellemek için önce listeden bir ekip seçin.",
                    "Ekip seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!FormuDogrula(seciliId))
                return;

            string kod = txtEkipKodu.Text.Trim().ToUpperInvariant();
            string ad = txtEkipAdi.Text.Trim();

            Vt.Calistir(
                "UPDATE Ekipler SET " +
                "EkipKodu = @kod, EkipAdi = @ad, Uzmanlik = @uzm, LiderAdSoyad = @lider, " +
                "Telefon = @tel, PersonelSayisi = @pers, Donanimlar = @don, Musait = @musait " +
                "WHERE Id = @id",
                "@kod", kod,
                "@ad", ad,
                "@uzm", cmbUzmanlik.Text,
                "@lider", txtLider.Text.Trim(),
                "@tel", txtTelefon.Text.Trim(),
                "@pers", (int)nudPersonel.Value,
                "@don", SeciliDonanimlarMetni(),
                "@musait", chkMusait.Checked ? 1 : 0,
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
                MessageBox.Show("Silmek için önce listeden bir ekip seçin.",
                    "Ekip seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ekipBilgi = $"{txtEkipAdi.Text.Trim()} ({txtEkipKodu.Text.Trim()})";

            // Hafta 11: Bağlı görevlendirme kontrolü
            int bagliGorev = Convert.ToInt32(Vt.Deger(
                "SELECT COUNT(*) FROM Gorevlendirmeler WHERE EkipId = @id",
                "@id", seciliId));

            if (bagliGorev > 0)
            {
                MessageBox.Show(
                    $"{ekipBilgi} ekibine bağlı {bagliGorev} adet saha görevlendirmesi bulunuyor.\n\n" +
                    "Önce Saha Görevlendirmeleri ekranından bu ekibe ait görevlendirmeleri silin.",
                    "Ekip silinemedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                $"{ekipBilgi} ekibi silinecek. Bu işlem geri alınamaz.\n\nSilinsin mi?",
                "Ekibi sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
                return;

            Vt.Calistir("DELETE FROM Ekipler WHERE Id = @id", "@id", seciliId);

            ListeyiYukle();
            FormuTemizle(false);

            lblIpucu.ForeColor = Tema.Basari;
            lblIpucu.Text = $"{ekipBilgi} silindi.";
            lblDurum.Text = $"{ekipBilgi} kaydı silindi.";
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
                d.FileName = "ekipler.csv";
                if (d.ShowDialog(this) != DialogResult.OK)
                    return;

                int adet = Tema.DataGridViewCsvKaydet(dgvEkipler, d.FileName);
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
                txtEkipKodu.Clear();
                txtEkipAdi.Clear();
                if (cmbUzmanlik.Items.Count > 0) cmbUzmanlik.SelectedIndex = 0;
                txtLider.Clear();
                txtTelefon.Clear();
                nudPersonel.Value = 6;
                chkMusait.Checked = true;

                for (int i = 0; i < clbDonanim.Items.Count; i++)
                    clbDonanim.SetItemChecked(i, false);

                errDogrulama.Clear();
                dgvEkipler.ClearSelection();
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
                txtEkipKodu.Focus();
                lblDurum.Text = "Form temizlendi — yeni müdahale ekibi girebilirsiniz.";
            }
        }

        private string SeciliDonanimlarMetni()
        {
            List<string> secilenler = new List<string>();
            foreach (object oge in clbDonanim.CheckedItems)
                secilenler.Add(oge.ToString());
            return string.Join(", ", secilenler);
        }

        private void DonanimlariYukle(string donanimMetni)
        {
            HashSet<string> kayitli = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(donanimMetni))
            {
                foreach (string parca in donanimMetni.Split(','))
                {
                    string temiz = parca.Trim();
                    if (temiz.Length > 0) kayitli.Add(temiz);
                }
            }

            for (int i = 0; i < clbDonanim.Items.Count; i++)
            {
                string ogeMetni = clbDonanim.Items[i].ToString();
                clbDonanim.SetItemChecked(i, kayitli.Contains(ogeMetni));
            }
        }
    }
}
