using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Uygulama genelinde WCAG 2 AA kontrast uyumlu renkleri, yazı boyutu ayarını,
    /// proje sabitlerini ve ListView uzmanlık ikonlarını sağlayan yardımcı sınıf.
    /// </summary>
    public static class Tema
    {
        // --- Proje ve Ders Sabitleri ---
        public const string UygulamaAdi = "Afet ve Acil Durum Koordinasyon Sistemi";
        public const string Surum = "v1.3 (Hafta 1–13 Final Sürümü)";
        public const string DersAdi = "Görsel Arayüz Tasarımı ve Programlama (YBS 3. Sınıf)";
        public const string GrupUyeleri = "Hamdi Gökmen Solak\r\nAbdulbaki Bozbek\r\nHikmet Mete Efe";

        // --- WCAG 2 AA Kontrast Geçen Ders Renkleri (Beyaz zeminde >= 4.5:1) ---
        public static readonly Color Ipucu = Color.DimGray;              // 5.49:1
        public static readonly Color Basari = Color.DarkGreen;           // 7.44:1
        public static readonly Color Uyari = Color.SaddleBrown;          // 7.10:1
        public static readonly Color Hata = Color.Firebrick;             // 6.68:1

        // --- Arayüz Zemin ve Başlık Tonları ---
        public static readonly Color AnaRenk = Color.FromArgb(24, 58, 97);
        public static readonly Color AcikZemin = Color.FromArgb(245, 247, 250);
        public static readonly Color KartZemin = Color.White;
        public static readonly Color AlternatifSatir = Color.FromArgb(248, 250, 252);
        public static readonly Color Kenarlik = Color.FromArgb(210, 218, 226);

        // --- Yazı Boyutu Ayarı (Hafta 8: FrmYaziBoyutu ile güncellenir) ---
        public const string YaziTipiAdi = "Segoe UI";
        public static float YaziBoyutu { get; set; } = 9.5f;

        public static Font FormFontuOlustur()
            => new Font(YaziTipiAdi, YaziBoyutu, FontStyle.Regular);

        public static Font BaslikFontuOlustur()
            => new Font(YaziTipiAdi, YaziBoyutu + 3.5f, FontStyle.Bold);

        public static Font AltBaslikFontuOlustur()
            => new Font(YaziTipiAdi, YaziBoyutu + 1.0f, FontStyle.Bold);

        // --- Sabit Uzmanlık Listesi (İkon indeksleriyle birebir eşleşir) ---
        public static readonly string[] Uzmanliklar =
        {
            "Arama Kurtarma",
            "Sağlık / UMKE",
            "Yangın Söndürme",
            "Lojistik / İaşe",
            "Haberleşme / KBRN",
            "Psikososyal Destek"
        };

        /// <summary>
        /// Verilen uzmanlık adına karşılık gelen ImageList indeksini (0–5) döndürür.
        /// </summary>
        public static int UzmanlikIkonIndeksi(string uzmanlik)
        {
            for (int i = 0; i < Uzmanliklar.Length; i++)
            {
                if (string.Equals(Uzmanliklar[i], uzmanlik, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return 0;
        }

        /// <summary>
        /// Harici PNG dosyasına bağımlı olmadan ListView (LargeImageList / SmallImageList) için
        /// 6 adet vektörel uzmanlık simgesi üretir (varsayılan 48x48).
        /// </summary>
        public static ImageList UzmanlikIkonlariOlustur(int boyut = 48)
        {
            ImageList liste = new ImageList
            {
                ColorDepth = ColorDepth.Depth32Bit,
                ImageSize = new Size(boyut, boyut)
            };

            Color[] renkler =
            {
                Color.FromArgb(192, 57, 43),   // 0: Arama Kurtarma (Kırmızı)
                Color.FromArgb(22, 130, 80),   // 1: Sağlık / UMKE (Yeşil)
                Color.FromArgb(186, 85, 22),   // 2: Yangın Söndürme (Turuncu-Kahve)
                Color.FromArgb(30, 86, 145),   // 3: Lojistik / İaşe (Lacivert)
                Color.FromArgb(95, 58, 138),   // 4: Haberleşme / KBRN (Mor)
                Color.FromArgb(20, 118, 130)   // 5: Psikososyal Destek (Camgöbeği)
            };

            string[] kisaltmalar = { "AK", "UM", "YN", "LJ", "HB", "PS" };

            for (int i = 0; i < renkler.Length; i++)
            {
                Bitmap bmp = new Bitmap(boyut, boyut);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    int pad = Math.Max(2, boyut / 16);
                    Rectangle kutu = new Rectangle(pad, pad, boyut - pad * 2 - 1, boyut - pad * 2 - 1);

                    using (GraphicsPath yol = YuvarlakDikdortgen(kutu, Math.Max(5, boyut / 5)))
                    using (SolidBrush dolgu = new SolidBrush(renkler[i]))
                    using (Pen cerceve = new Pen(Color.FromArgb(60, 0, 0, 0), 1f))
                    {
                        g.FillPath(dolgu, yol);
                        g.DrawPath(cerceve, yol);
                    }

                    // Üst küçük simge / vurgu çizgisi
                    if (i == 1) // Sağlık artısı
                    {
                        int c = boyut / 2;
                        int kol = Math.Max(4, boyut / 4);
                        int kalinlik = Math.Max(3, boyut / 7);
                        using (SolidBrush beyaz = new SolidBrush(Color.White))
                        {
                            g.FillRectangle(beyaz, c - kalinlik / 2, c - kol, kalinlik, kol * 2);
                            g.FillRectangle(beyaz, c - kol, c - kalinlik / 2, kol * 2, kalinlik);
                        }
                    }
                    else
                    {
                        float fontSize = boyut >= 40 ? 13f : 7.5f;
                        using (Font f = new Font(YaziTipiAdi, fontSize, FontStyle.Bold))
                        using (SolidBrush beyaz = new SolidBrush(Color.White))
                        using (StringFormat sf = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        })
                        {
                            g.DrawString(kisaltmalar[i], f, beyaz, kutu, sf);
                        }
                    }
                }
                liste.Images.Add(bmp);
            }

            return liste;
        }

        private static GraphicsPath YuvarlakDikdortgen(Rectangle r, int cap)
        {
            GraphicsPath path = new GraphicsPath();
            int d = cap * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Hafta 5 AutoComplete: Türkiye illeri listesi (FrmAfetOlaylari.txtIl için).
        /// </summary>
        public static AutoCompleteStringCollection TurkiyeIlleri()
        {
            AutoCompleteStringCollection iller = new AutoCompleteStringCollection();
            iller.AddRange(new[]
            {
                "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Aksaray", "Amasya", "Ankara", "Antalya", "Ardahan", "Artvin",
                "Aydın", "Balıkesir", "Bartın", "Batman", "Bayburt", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur",
                "Bursa", "Çanakkale", "Çankırı", "Çorum", "Denizli", "Diyarbakır", "Düzce", "Edirne", "Elazığ", "Erzincan",
                "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkari", "Hatay", "Iğdır", "Isparta", "İstanbul",
                "İzmir", "Kahramanmaraş", "Karabük", "Karaman", "Kars", "Kastamonu", "Kayseri", "Kırıkkale", "Kırklareli", "Kırşehir",
                "Kilis", "Kocaeli", "Konya", "Kütahya", "Malatya", "Manisa", "Mardin", "Mersin", "Muğla", "Muş",
                "Nevşehir", "Niğde", "Ordu", "Osmaniye", "Rize", "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas",
                "Şanlıurfa", "Şırnak", "Tekirdağ", "Tokat", "Trabzon", "Tunceli", "Uşak", "Van", "Yalova", "Yozgat", "Zonguldak"
            });
            return iller;
        }

        /// <summary>
        /// Hafta 5 AutoComplete: Bölge lojistik depo konumları (FrmKaynaklar.txtDepoKonumu için).
        /// </summary>
        public static AutoCompleteStringCollection DepoKonumlari()
        {
            AutoCompleteStringCollection depolar = new AutoCompleteStringCollection();
            depolar.AddRange(new[]
            {
                "Ankara Merkez Deposu",
                "İzmir Bölge Deposu",
                "İstanbul Avrupa Deposu",
                "İstanbul Anadolu Deposu",
                "Samsun Lojistik Deposu",
                "Trabzon Bölge Deposu",
                "Muğla Saha Deposu",
                "Adana Akdeniz Deposu",
                "Erzurum Doğu Deposu",
                "Diyarbakır Güneydoğu Deposu",
                "Bursa Marmara Deposu",
                "Van Bölge Deposu"
            });
            return depolar;
        }

        /// <summary>
        /// Hafta 13 (Dışa Aktarma): DataGridView'de o an ekranda görünen (filtrelenmiş/aranmış)
        /// satırları ve yalnızca görünür sütunları noktalı virgül (;) ayırıcılı UTF-8 BOM CSV olarak kaydeder.
        /// </summary>
        public static int DataGridViewCsvKaydet(DataGridView dgv, string dosyaYolu)
        {
            List<DataGridViewColumn> gorunurSutunlar = dgv.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            List<string> satirlar = new List<string>();
            satirlar.Add(string.Join(";", gorunurSutunlar.Select(c => CsvHucreTemizle(c.HeaderText))));

            int aktarilanSatir = 0;
            foreach (DataGridViewRow r in dgv.Rows)
            {
                if (r.IsNewRow) continue;

                string[] hucreler = new string[gorunurSutunlar.Count];
                for (int i = 0; i < gorunurSutunlar.Count; i++)
                {
                    DataGridViewCell hucre = r.Cells[gorunurSutunlar[i].Index];
                    object deger = hucre.FormattedValue ?? hucre.Value;
                    hucreler[i] = CsvHucreTemizle(Convert.ToString(deger ?? ""));
                }

                satirlar.Add(string.Join(";", hucreler));
                aktarilanSatir++;
            }

            File.WriteAllLines(dosyaYolu, satirlar, new UTF8Encoding(true));
            return aktarilanSatir;
        }

        private static string CsvHucreTemizle(string metin)
        {
            if (string.IsNullOrEmpty(metin))
                return "";

            string temiz = metin.Replace("\r\n", " ").Replace("\r", " ").Replace("\n", " ").Trim();
            if (temiz.Contains(";") || temiz.Contains("\""))
                return "\"" + temiz.Replace("\"", "\"\"") + "\"";

            return temiz;
        }
    }
}
