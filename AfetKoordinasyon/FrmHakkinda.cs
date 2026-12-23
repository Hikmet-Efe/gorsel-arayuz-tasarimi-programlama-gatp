using System;
using System.IO;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Uygulama, ders ve proje ekibi bilgilerini gösteren modal Hakkında penceresi (Hafta 8).
    /// </summary>
    public partial class FrmHakkinda : Form
    {
        public FrmHakkinda()
        {
            // btnTamam (DialogResult.OK) kodsuz çalışır.
            InitializeComponent();
        }

        private void FrmHakkinda_Load(object sender, EventArgs e)
        {
            lblBaslik.Text = Tema.UygulamaAdi;
            lblDers.Text = Tema.DersAdi + "\r\nDers Sorumlusu: Dr. Öğr. Üyesi Ahmet AYAZ";
            lblSurum.Text = $"Sürüm: {Tema.Surum} · .NET 8.0 WinForms + SQLite";
            lblGrupUyeleri.Text = Tema.GrupUyeleri;
            lblVeritabaniYolu.Text = "Veritabanı: " + Path.GetFullPath("afet_koordinasyon.db");
        }
    }
}
