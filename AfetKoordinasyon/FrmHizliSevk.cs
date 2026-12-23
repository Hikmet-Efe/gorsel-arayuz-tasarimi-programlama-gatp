using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Hızlı Ekip Sevk Ekranı (Hafta 6 Doğrudan Manipülasyon).
    /// ListView + ImageList (48x48 Büyük Simge & 24x24 Küçük Simge), 3 olaylı sürükle-bırak
    /// (ItemDrag, DragEnter, DragDrop) ve zorunlu buton/klavye (Enter, çift tık, geri alma) karşılığı sunar.
    /// </summary>
    public partial class FrmHizliSevk : Form
    {
        // ListBox içinde gösterilecek sevk adayı ekip bilgisi
        private sealed class SevkEkip
        {
            public long Id { get; set; }
            public string EkipKodu { get; set; }
            public string EkipAdi { get; set; }
            public string Uzmanlik { get; set; }
            public int PersonelSayisi { get; set; }

            public override string ToString()
                => $"{EkipKodu} - {EkipAdi} ({Uzmanlik}, {PersonelSayisi} kişi)";
        }

        // ListViewItem.Tag içine koyulan ekip Id değerini ekip detaylarıyla eşler
        private readonly Dictionary<long, SevkEkip> musaitEkipler = new Dictionary<long, SevkEkip>();

        public FrmHizliSevk()
        {
            // Hafta 11: Olaylar yalnızca FrmHizliSevk.Designer.cs içinde bağlıdır.
            InitializeComponent();
        }

        // --- FORM AÇILIŞ VE KAPANIŞ ---

        private void FrmHizliSevk_Load(object sender, EventArgs e)
        {
            // Hafta 6 kuralı: Hem LargeImageList hem SmallImageList atanır ki görünüm değişince ikon kaybolmasın.
            // components konteynerine eklenerek form kapandığında GDI+ kaynaklarının güvenle Dispose edilmesi sağlanır.
            imgBuyuk = Tema.UzmanlikIkonlariOlustur(48);
            imgKucuk = Tema.UzmanlikIkonlariOlustur(24);
            components.Add(imgBuyuk);
            components.Add(imgKucuk);
            lvwEkipler.LargeImageList = imgBuyuk;
            lvwEkipler.SmallImageList = imgKucuk;
            lvwEkipler.View = rdbBuyukSimge.Checked ? View.LargeIcon : View.SmallIcon;

            lblYonerge.Text = "Müsait bir ekibi sağdaki sevk listesine sürükleyip bırakın, çift tıklayın veya seçip Enter'a basın.";

            HedefOlaylariYukle();
            MusaitEkipleriYukle();
            ButonDurumlariniGuncelle();
        }

        private void FrmHizliSevk_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.WindowsShutDown || lstSevkListesi.Items.Count == 0)
                return;

            DialogResult cevap = MessageBox.Show(
                $"Sevk listesinde henüz kaydedilmemiş {lstSevkListesi.Items.Count} ekip bulunuyor.\n\n" +
                "Kaydetmeden çıkmak istiyor musunuz?",
                "Kaydedilmemiş sevk listesi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap == DialogResult.No)
                e.Cancel = true;
        }

        // --- VERİ YÜKLEME ---

        private void HedefOlaylariYukle()
        {
            DataTable olaylar = Vt.Tablo(
                "SELECT Id, OlayKodu || ' - ' || Il || ' / ' || Ilce || ' (' || OlayTuru || ' - ' || Durum || ')' AS Gorunum " +
                "FROM AfetOlaylari " +
                "WHERE Durum <> 'Kapandı' " +
                "ORDER BY Tarih DESC, Id DESC");

            // Tüm olaylar kapalıysa yine de mevcut olayları göster
            if (olaylar.Rows.Count == 0)
            {
                olaylar = Vt.Tablo(
                    "SELECT Id, OlayKodu || ' - ' || Il || ' / ' || Ilce || ' (' || OlayTuru || ')' AS Gorunum " +
                    "FROM AfetOlaylari ORDER BY Tarih DESC");
            }

            cmbHedefOlay.DisplayMember = "Gorunum";
            cmbHedefOlay.ValueMember = "Id";
            cmbHedefOlay.DataSource = olaylar;
            if (cmbHedefOlay.Items.Count > 0)
                cmbHedefOlay.SelectedIndex = 0;
        }

        private void MusaitEkipleriYukle()
        {
            lvwEkipler.Items.Clear();
            musaitEkipler.Clear();

            DataTable tablo = Vt.Tablo(
                "SELECT Id, EkipKodu, EkipAdi, Uzmanlik, PersonelSayisi " +
                "FROM Ekipler " +
                "WHERE Musait = 1 " +
                "ORDER BY Uzmanlik, EkipAdi");

            foreach (DataRow r in tablo.Rows)
            {
                long id = Convert.ToInt64(r["Id"]);
                SevkEkip ekip = new SevkEkip
                {
                    Id = id,
                    EkipKodu = Convert.ToString(r["EkipKodu"]),
                    EkipAdi = Convert.ToString(r["EkipAdi"]),
                    Uzmanlik = Convert.ToString(r["Uzmanlik"]),
                    PersonelSayisi = Convert.ToInt32(r["PersonelSayisi"] ?? 0)
                };
                musaitEkipler[id] = ekip;

                // Sözleşme kuralı: ListViewItem.Tag içine ilgili ekibin Id değeri (long) konur.
                ListViewItem oge = new ListViewItem($"{ekip.EkipAdi} ({ekip.EkipKodu})")
                {
                    ImageIndex = Tema.UzmanlikIkonIndeksi(ekip.Uzmanlik),
                    Tag = id,
                    ToolTipText = $"{ekip.Uzmanlik} · {ekip.PersonelSayisi} personel"
                };
                lvwEkipler.Items.Add(oge);
            }

            if (lvwEkipler.Items.Count == 0)
            {
                lblSevkBilgi.ForeColor = Tema.Uyari;
                lblSevkBilgi.Text = "Şu anda müsait durumda müdahale ekibi bulunmuyor.";
            }
            else
            {
                lblSevkBilgi.ForeColor = Tema.Ipucu;
                lblSevkBilgi.Text = $"{lvwEkipler.Items.Count} müsait ekip listelendi. Sevk listesine ekleyip kaydedebilirsiniz.";
            }
        }

        // --- ÜST KONTROLLER (HEDEF OLAY & GÖRÜNÜM) ---

        private void cmbHedefOlay_SelectedIndexChanged(object sender, EventArgs e)
        {
            ButonDurumlariniGuncelle();
        }

        private void Gorunum_CheckedChanged(object sender, EventArgs e)
        {
            lvwEkipler.View = rdbBuyukSimge.Checked ? View.LargeIcon : View.SmallIcon;
        }

        // --- HAFTA 6: 3 OLAYLI SÜRÜKLE-BIRAK (ItemDrag, DragEnter, DragDrop) ---

        private void lvwEkipler_ItemDrag(object sender, ItemDragEventArgs e)
        {
            // 1. Olay: Sürükleme sol ListView'dan başlar
            if (e.Item is ListViewItem oge)
                lvwEkipler.DoDragDrop(oge, DragDropEffects.Copy);
        }

        private void lstSevkListesi_DragEnter(object sender, DragEventArgs e)
        {
            // 2. Olay: Hedef ListBox, yalnızca ListViewItem verisini kabul eder
            if (e.Data != null && e.Data.GetDataPresent(typeof(ListViewItem)))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void lstSevkListesi_DragDrop(object sender, DragEventArgs e)
        {
            // 3. Olay: Bırakılan öğe sevk listesine eklenir
            if (e.Data != null && e.Data.GetData(typeof(ListViewItem)) is ListViewItem oge)
                EkibiSevkeEkle(oge);
        }

        // --- HAFTA 6: ZORUNLU KLAVYE VE BUTON KARŞILIKLARI ---

        private void lvwEkipler_DoubleClick(object sender, EventArgs e)
        {
            if (lvwEkipler.SelectedItems.Count > 0)
                EkibiSevkeEkle(lvwEkipler.SelectedItems[0]);
        }

        private void lvwEkipler_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && lvwEkipler.SelectedItems.Count > 0)
            {
                EkibiSevkeEkle(lvwEkipler.SelectedItems[0]);
                e.SuppressKeyPress = true;
            }
        }

        private void btnListeyeEkle_Click(object sender, EventArgs e)
        {
            if (lvwEkipler.SelectedItems.Count == 0)
            {
                MessageBox.Show("Sevk listesine eklemek için önce soldan bir müsait ekip seçin.",
                    "Ekip seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lvwEkipler.Focus();
                return;
            }

            EkibiSevkeEkle(lvwEkipler.SelectedItems[0]);
        }

        private void btnListedenCikar_Click(object sender, EventArgs e)
        {
            if (lstSevkListesi.SelectedIndex == -1)
                return;

            SevkEkip cikarilan = lstSevkListesi.SelectedItem as SevkEkip;
            lstSevkListesi.Items.RemoveAt(lstSevkListesi.SelectedIndex);
            ButonDurumlariniGuncelle();

            if (cikarilan != null)
            {
                lblSevkBilgi.ForeColor = Tema.Ipucu;
                lblSevkBilgi.Text = $"{cikarilan.EkipAdi} sevk listesinden çıkarıldı.";
            }
        }

        private void btnSonuGeriAl_Click(object sender, EventArgs e)
        {
            if (lstSevkListesi.Items.Count == 0)
                return;

            int sonIndeks = lstSevkListesi.Items.Count - 1;
            SevkEkip sonEkip = lstSevkListesi.Items[sonIndeks] as SevkEkip;
            lstSevkListesi.Items.RemoveAt(sonIndeks);
            ButonDurumlariniGuncelle();

            if (sonEkip != null)
            {
                lblSevkBilgi.ForeColor = Tema.Ipucu;
                lblSevkBilgi.Text = $"Son eklenen {sonEkip.EkipAdi} geri alındı.";
            }
        }

        private void btnListeyiBosalt_Click(object sender, EventArgs e)
        {
            // Hafta 10 kuralı: Liste boşsa hiç sorma; doluysa kaç öğe silineceğini söyle
            if (lstSevkListesi.Items.Count == 0)
                return;

            DialogResult cevap = MessageBox.Show(
                $"Sevk listesindeki {lstSevkListesi.Items.Count} ekip listeden çıkarılacak. Bu işlem geri alınamaz.\n\nListe boşaltılsın mı?",
                "Sevk listesini boşalt",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
                return;

            lstSevkListesi.Items.Clear();
            ButonDurumlariniGuncelle();
            lblSevkBilgi.ForeColor = Tema.Ipucu;
            lblSevkBilgi.Text = "Sevk listesi boşaltıldı.";
        }

        private void lstSevkListesi_SelectedIndexChanged(object sender, EventArgs e)
        {
            ButonDurumlariniGuncelle();
        }

        // --- SEVKİ VERİTABANINA KAYDETME (Hafta 11 Parametreli SQL) ---

        private void btnSevkiKaydet_Click(object sender, EventArgs e)
        {
            if (cmbHedefOlay.SelectedValue == null || cmbHedefOlay.SelectedValue is DataRowView)
            {
                MessageBox.Show("Hedef afet olayı seçilmedi.\n\nÜstteki listeden bir afet olayı seçin.",
                    "Sevk kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbHedefOlay.Focus();
                return;
            }

            if (lstSevkListesi.Items.Count == 0)
            {
                MessageBox.Show("Sevk listesi boş.\n\nSoldaki müsait ekiplerden en az birini sağdaki listeye ekleyin.",
                    "Sevk kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lvwEkipler.Focus();
                return;
            }

            long hedefOlayId = Convert.ToInt64(cmbHedefOlay.SelectedValue);
            string bugun = DateTime.Today.ToString("yyyy-MM-dd");
            int sevkSayisi = 0;

            foreach (object oge in lstSevkListesi.Items)
            {
                if (oge is SevkEkip ekip)
                {
                    // Gorevlendirmeler tablosuna kaynaksız hızlı sevk kaydı eklenir (KaynakId = NULL)
                    Vt.Calistir(
                        "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
                        "VALUES (@o, @e, NULL, 0, @t, 'Yüksek', 'Yolda', @not)",
                        "@o", hedefOlayId,
                        "@e", ekip.Id,
                        "@t", bugun,
                        "@not", "Hızlı Ekip Sevk ekranından bölgeye sevk edildi.");

                    // Sevk edilen ekibin durumu 'Görevde' (Musait = 0) olarak güncellenir
                    Vt.Calistir(
                        "UPDATE Ekipler SET Musait = 0 WHERE Id = @e",
                        "@e", ekip.Id);

                    sevkSayisi++;
                }
            }

            lstSevkListesi.Items.Clear();
            MusaitEkipleriYukle();
            ButonDurumlariniGuncelle();

            // Hafta 10: Başarıda gereksiz MessageBox yerine form içi renkli + metinli geri bildirim
            lblSevkBilgi.ForeColor = Tema.Basari;
            lblSevkBilgi.Text = $"{sevkSayisi} ekip hedef afet olayına sevk edildi ve durumları 'Görevde' yapıldı.";
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        // --- YARDIMCI METOTLAR ---

        private void EkibiSevkeEkle(ListViewItem oge)
        {
            if (oge == null || oge.Tag == null)
                return;

            long ekipId = Convert.ToInt64(oge.Tag);
            if (!musaitEkipler.TryGetValue(ekipId, out SevkEkip ekip))
                return;

            // Aynı ekip iki kez eklenmesin
            foreach (object mevcut in lstSevkListesi.Items)
            {
                if (mevcut is SevkEkip m && m.Id == ekipId)
                {
                    lblSevkBilgi.ForeColor = Tema.Uyari;
                    lblSevkBilgi.Text = $"{ekip.EkipAdi} zaten sevk listesinde bulunuyor.";
                    return;
                }
            }

            lstSevkListesi.Items.Add(ekip);
            ButonDurumlariniGuncelle();

            lblSevkBilgi.ForeColor = Tema.Ipucu;
            lblSevkBilgi.Text = $"{ekip.EkipAdi} sevk listesine eklendi (Toplam: {lstSevkListesi.Items.Count} ekip).";
        }

        private void ButonDurumlariniGuncelle()
        {
            int sevkSayisi = lstSevkListesi.Items.Count;
            bool hedefVar = cmbHedefOlay.SelectedIndex >= 0;

            btnListedenCikar.Enabled = lstSevkListesi.SelectedIndex != -1;
            btnSonuGeriAl.Enabled = sevkSayisi > 0;
            btnListeyiBosalt.Enabled = sevkSayisi > 0;
            btnSevkiKaydet.Enabled = sevkSayisi > 0 && hedefVar;
        }
    }
}
