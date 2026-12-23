using System;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Uygulama yazı boyutu seçim diyaloğu (Hafta 8).
    /// Tamam ve İptal butonları kodsuz DialogResult (OK / Cancel) ile çalışır;
    /// seçilen değer public nudBoyut üzerinden ana form tarafından okunur.
    /// </summary>
    public partial class FrmYaziBoyutu : Form
    {
        public FrmYaziBoyutu()
        {
            // Hafta 8: btnTamam (DialogResult.OK) ve btnIptal (DialogResult.Cancel) için Click kodu gerekmez.
            InitializeComponent();
        }

        private void nudBoyut_ValueChanged(object sender, EventArgs e)
        {
            // Kullanıcı sayıyı değiştirdikçe önizleme metni canlı olarak güncellenir.
            lblOnizleme.Font = new Font(Tema.YaziTipiAdi, (float)nudBoyut.Value, FontStyle.Regular);
        }
    }
}
