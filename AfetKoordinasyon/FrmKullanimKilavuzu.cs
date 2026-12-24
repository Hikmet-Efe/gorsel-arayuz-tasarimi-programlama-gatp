using System;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    /// <summary>
    /// Modeless (ana pencereyle yan yana kullanılabilen) kullanım kılavuzu ve kısayollar ekranı (Hafta 8 & 10).
    /// </summary>
    public partial class FrmKullanimKilavuzu : Form
    {
        public FrmKullanimKilavuzu()
        {
            InitializeComponent();
        }

        private void FrmKullanimKilavuzu_Load(object sender, EventArgs e)
        {
            txtKilavuz.Text =
                "AFET VE ACİL DURUM KOORDİNASYON SİSTEMİ — KULLANIM KILAVUZU\r\n" +
                "============================================================\r\n\r\n" +
                "1. KLAVYE KISAYOLLARI\r\n" +
                "  • Ctrl + 1  : Afet Olayları Yönetimi\r\n" +
                "  • Ctrl + 2  : Müdahale Ekipleri Yönetimi\r\n" +
                "  • Ctrl + 3  : Acil Yardım Kaynakları ve Stok Yönetimi\r\n" +
                "  • Ctrl + 4  : Saha Görevlendirmeleri\r\n" +
                "  • Ctrl + S  : Hızlı Ekip Sevk Ekranı (Sürükle-Bırak)\r\n" +
                "  • Ctrl + G  : Gösterge Paneli (KPI Kartları ve 4 Canlı Grafik)\r\n" +
                "  • F5        : Ana ekran özet kartlarını ve olay listesini yenile\r\n" +
                "  • F1        : Bu kullanım kılavuzunu aç / öne getir\r\n" +
                "  • Ctrl + Q  : Programdan güvenli çıkış\r\n" +
                "  • Enter     : Formlarda birincil işlemi (Ekle / Tamam) çalıştırır\r\n" +
                "  • Esc       : Açık pencereyi veya diyaloğu kapatır\r\n\r\n" +
                "2. MODÜLLER VE İŞ AKIŞI\r\n" +
                "  • Afet Olayları: Yeni afet olayı kaydedin, il/ilçe otomatik tamamlama ile hızlı giriş yapın,\r\n" +
                "    tür ve durum filtresiyle olayları anlık arayın. Bağlı görevlendirmesi olan olaylar\r\n" +
                "    veri bütünlüğü için doğrudan silinemez.\r\n\r\n" +
                "  • Müdahale Ekipleri: Uzmanlık alanı, lider bilgisi, telefon ve saha donanımlarını yönetin.\r\n" +
                "    Ekip müsaitlik durumu aktif görevlendirmelere göre otomatik senkronize edilir.\r\n\r\n" +
                "  • Acil Yardım Kaynakları: Depo stoklarını, kritik eşik değerlerini ve birim maliyetleri takip edin.\r\n" +
                "    Kritik eşiğin altındaki stoklar uyarı ile işaretlenir ve 'Kritik stok' kutusuyla filtrelenebilir.\r\n\r\n" +
                "  • Saha Görevlendirmeleri: Afet olayı, müdahale ekibi ve isteğe bağlı yardım kaynağını eşleştirin.\r\n" +
                "    Verilen miktar stoktan otomatik düşülür; görev silinince veya değiştirilince stok güncellenir.\r\n\r\n" +
                "  • Hızlı Ekip Sevk: Müsait ekipleri sol listeden sağdaki sevk listesine sürükleyip bırakabilir,\r\n" +
                "    çift tıklayabilir, Enter tuşuna basabilir veya ortadaki aktarım butonlarını kullanabilirsiniz.\r\n\r\n" +
                "  • Gösterge Paneli (Ctrl + G): Üstte 4 soru-temelli KPI kartı (toplam olay, bu ay bildirilen,\r\n" +
                "    en sık görülen afet türü, kritik eşikteki kaynak sayısı) ve altta 4 canlı grafik (afet türü\r\n" +
                "    sütun grafiği, aylık eğilim çizgi grafiği, durum payı pasta grafiği, kategori stok değeri\r\n" +
                "    yatay çubuk grafiği) sunar.\r\n\r\n" +
                "  • CSV Dışa Aktarma: Afet Olayları, Ekipler, Kaynaklar ve Görevlendirmeler ekranlarındaki\r\n" +
                "    'CSV Aktar...' butonu o an ekranda görünen (aranmış/filtrelenmiş) satırları Türkçe Excel\r\n" +
                "    uyumlu (UTF-8, noktalı virgül ayırıcılı) CSV dosyası olarak kaydeder.\r\n\r\n" +
                "3. ARAMA VE DOĞRULAMA İPUÇLARI\r\n" +
                "  • SQLite arama motoru Türkçe özel harflerde (İ, Ş, Ç, Ğ, Ü, Ö) büyük/küçük harfe duyarlıdır;\r\n" +
                "    örneğin 'İzmir' aramak için baş harfi büyük 'İzmir' yazmanız önerilir.\r\n" +
                "  • Silme onay kutularında güvenli varsayılan seçenek 'Hayır' olarak ayarlanmıştır.\r\n" +
                "  • Bu pencere açıkken ana ekranda çalışmaya devam edebilirsiniz.";
        }

        private void FrmKullanimKilavuzu_Shown(object sender, EventArgs e)
        {
            // Hafta 8 (Hafta8Mini kalıbı): Açılışta çok satırlı metnin tamamı seçili gelmesin.
            txtKilavuz.SelectionStart = 0;
            txtKilavuz.SelectionLength = 0;
            btnKapat.Focus();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
