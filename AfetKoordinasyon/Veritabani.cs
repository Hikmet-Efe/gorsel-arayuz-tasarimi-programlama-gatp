#nullable disable   // .NET 8'in "null olabilir" uyarılarını bu dosyada kapatır
// =====================================================================
//  Veritabani.cs  ·  SQLite VERİTABANI KATMANI (Afet Koordinasyon)
//  Hafta 11 ders şablonu (Vt sınıfı) yapısı ve metot imzaları birebir korunmuştur.
//  Gerekli paket: Microsoft.Data.Sqlite (NuGet; .Core olanı DEĞİL)
//
//  Kullanım (formlarda):
//    Vt.Calistir("INSERT INTO AfetOlaylari (...) VALUES (@kod, ...)", "@kod", txtOlayKodu.Text);
//    dgvOlaylar.DataSource = Vt.Tablo("SELECT * FROM AfetOlaylari");
//    int sayi = Convert.ToInt32(Vt.Deger("SELECT COUNT(*) FROM AfetOlaylari"));
//    long yeniId = Vt.Ekle("INSERT INTO AfetOlaylari (...) VALUES (...)", ...);
// =====================================================================
using System;
using System.Data;
using Microsoft.Data.Sqlite;

public static class Vt
{
    // 1) Veritabanı dosyası: programın (exe'nin) yanında oluşur, yoksa kendiliğinden açılır
    public static string Baglanti = "Data Source=afet_koordinasyon.db";

    // 2) Tablolar: program açılırken BİR KEZ çağırın (FrmAna_Load'un ilk satırı).
    //    Önce ana tablolar (AfetOlaylari, Ekipler, Kaynaklar), ardından bağımlı tablo (Gorevlendirmeler) oluşturulur.
    //    IF NOT EXISTS: tablo varsa dokunmaz, yoksa oluşturur.
    public static void TablolariOlustur()
    {
        // 1. Ana Tablo: AfetOlaylari
        Calistir(
            "CREATE TABLE IF NOT EXISTS AfetOlaylari (" +
            "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "OlayKodu TEXT NOT NULL UNIQUE, " +
            "OlayTuru TEXT NOT NULL, " +
            "Il TEXT NOT NULL, " +
            "Ilce TEXT NOT NULL, " +
            "Tarih TEXT NOT NULL, " +
            "SiddetSeviyesi TEXT NOT NULL, " +
            "EtkilenenKisi INTEGER NOT NULL DEFAULT 0, " +
            "Durum TEXT NOT NULL DEFAULT 'Aktif', " +
            "AcilYardimGerekli INTEGER NOT NULL DEFAULT 1, " +
            "Aciklama TEXT)");

        // 2. Ana Tablo: Ekipler
        Calistir(
            "CREATE TABLE IF NOT EXISTS Ekipler (" +
            "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "EkipKodu TEXT NOT NULL UNIQUE, " +
            "EkipAdi TEXT NOT NULL, " +
            "Uzmanlik TEXT NOT NULL, " +
            "LiderAdSoyad TEXT NOT NULL, " +
            "Telefon TEXT NOT NULL, " +
            "PersonelSayisi INTEGER NOT NULL DEFAULT 5, " +
            "Donanimlar TEXT, " +
            "Musait INTEGER NOT NULL DEFAULT 1)");

        // 3. Ana Tablo: Kaynaklar
        Calistir(
            "CREATE TABLE IF NOT EXISTS Kaynaklar (" +
            "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "KaynakKodu TEXT NOT NULL UNIQUE, " +
            "KaynakAdi TEXT NOT NULL, " +
            "Kategori TEXT NOT NULL, " +
            "Miktar INTEGER NOT NULL DEFAULT 0, " +
            "Birim TEXT NOT NULL, " +
            "KritikEsik INTEGER NOT NULL DEFAULT 10, " +
            "BirimMaliyet REAL NOT NULL DEFAULT 0, " +
            "DepoKonumu TEXT NOT NULL, " +
            "SonGuncelleme TEXT NOT NULL)");

        // 4. Bağımlı Ara Tablo: Gorevlendirmeler
        Calistir(
            "CREATE TABLE IF NOT EXISTS Gorevlendirmeler (" +
            "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "OlayId INTEGER NOT NULL REFERENCES AfetOlaylari(Id), " +
            "EkipId INTEGER NOT NULL REFERENCES Ekipler(Id), " +
            "KaynakId INTEGER REFERENCES Kaynaklar(Id), " +
            "VerilenMiktar INTEGER NOT NULL DEFAULT 0, " +
            "GorevTarihi TEXT NOT NULL, " +
            "Oncelik TEXT NOT NULL DEFAULT 'Yüksek', " +
            "Durum TEXT NOT NULL DEFAULT 'Görevde', " +
            "Notlar TEXT)");

        // Tablolar tamamen boşsa ilk kullanım için gerçekçi Türkçe örnek veriler eklenir
        OrnekVerileriEkle();
    }

    // İlk açılışta tablolar boşsa örnek Türkiye afet, ekip, kaynak ve görevlendirme verilerini yükler
    private static void OrnekVerileriEkle()
    {
        int olaySayisi = Convert.ToInt32(Deger("SELECT COUNT(*) FROM AfetOlaylari"));
        int ekipSayisi = Convert.ToInt32(Deger("SELECT COUNT(*) FROM Ekipler"));
        int kaynakSayisi = Convert.ToInt32(Deger("SELECT COUNT(*) FROM Kaynaklar"));

        if (olaySayisi > 0 || ekipSayisi > 0 || kaynakSayisi > 0)
            return;

        // --- 12 Afet Olayı (5 farklı ay: 2026-08..2026-12, 6 farklı tür, 4 farklı durum) ---
        long olay1 = Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-001", "@tur", "Orman Yangını", "@il", "Antalya", "@ilce", "Manavgat",
            "@tarih", "2026-08-09", "@siddet", "Yüksek", "@etkilenen", 410, "@durum", "Kapandı",
            "@acil", 0, "@aciklama", "Kırsal alanda başlayan orman yangını tamamen söndürüldü, soğutma ve hasar tespiti tamamlandı.");

        long olay2 = Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-002", "@tur", "Deprem", "@il", "Balıkesir", "@ilce", "Edremit",
            "@tarih", "2026-08-22", "@siddet", "Orta", "@etkilenen", 180, "@durum", "Kapandı",
            "@acil", 0, "@aciklama", "4.9 büyüklüğündeki deprem sonrası taramalar tamamlandı, ağır hasarlı yapı tespit edilmedi.");

        long olay3 = Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-003", "@tur", "Orman Yangını", "@il", "Muğla", "@ilce", "Marmaris",
            "@tarih", "2026-09-12", "@siddet", "Kritik", "@etkilenen", 620, "@durum", "Kontrol Altında",
            "@acil", 1, "@aciklama", "Kuvvetli rüzgarla yayılan yangın havadan ve karadan müdahale ile çevrelendi, nöbet sürüyor.");

        Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-004", "@tur", "Sel / Su Baskını", "@il", "Trabzon", "@ilce", "Araklı",
            "@tarih", "2026-09-26", "@siddet", "Orta", "@etkilenen", 215, "@durum", "Kapandı",
            "@acil", 0, "@aciklama", "Sağanak sonrası taşan dere yatağı temizlendi, tahliye edilen vatandaşlar evlerine döndü.");

        long olay5 = Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-005", "@tur", "Deprem", "@il", "İzmir", "@ilce", "Bayraklı",
            "@tarih", "2026-10-14", "@siddet", "Kritik", "@etkilenen", 1450, "@durum", "Müdahale Sürüyor",
            "@acil", 1, "@aciklama", "5.8 büyüklüğünde deprem sonrası arama kurtarma ve geçici barınma çalışmaları devam ediyor.");

        long olay6 = Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-006", "@tur", "Sel / Su Baskını", "@il", "Rize", "@ilce", "Çayeli",
            "@tarih", "2026-10-21", "@siddet", "Yüksek", "@etkilenen", 380, "@durum", "Müdahale Sürüyor",
            "@acil", 1, "@aciklama", "Şiddetli yağış nedeniyle dere taşkını ve iki mahallede ulaşım kesintisi yaşandı.");

        Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-007", "@tur", "Fırtına", "@il", "İstanbul", "@ilce", "Silivri",
            "@tarih", "2026-10-29", "@siddet", "Düşük", "@etkilenen", 120, "@durum", "Kontrol Altında",
            "@acil", 0, "@aciklama", "Şiddetli lodos nedeniyle çatı uçmaları ve enerji hattı arızaları büyük ölçüde giderildi.");

        long olay8 = Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-008", "@tur", "Heyelan", "@il", "Artvin", "@ilce", "Hopa",
            "@tarih", "2026-11-06", "@siddet", "Orta", "@etkilenen", 95, "@durum", "Müdahale Sürüyor",
            "@acil", 1, "@aciklama", "Karayolu kenarındaki yamaçta toprak kayması oluştu, 12 hane tedbiren tahliye edildi.");

        Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-009", "@tur", "Deprem", "@il", "Malatya", "@ilce", "Yeşilyurt",
            "@tarih", "2026-11-19", "@siddet", "Yüksek", "@etkilenen", 740, "@durum", "Müdahale Sürüyor",
            "@acil", 1, "@aciklama", "5.3 büyüklüğündeki artçı sarsıntı sonrası çadır kent ve mobil sağlık noktaları kuruldu.");

        Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-010", "@tur", "Çığ", "@il", "Van", "@ilce", "Bahçesaray",
            "@tarih", "2026-12-05", "@siddet", "Yüksek", "@etkilenen", 65, "@durum", "Aktif",
            "@acil", 1, "@aciklama", "Yoğun kar yağışı sonrası yüksek geçitte çığ düştü, yol açma ve tahliye çalışması sürüyor.");

        Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-011", "@tur", "Sel / Su Baskını", "@il", "Mersin", "@ilce", "Tarsus",
            "@tarih", "2026-12-14", "@siddet", "Yüksek", "@etkilenen", 310, "@durum", "Aktif",
            "@acil", 1, "@aciklama", "Kuvvetli kış yağışıyla alçak kesimlerde su baskını oluştu, tahliye pompaları devreye alındı.");

        long olay12 = Ekle(
            "INSERT INTO AfetOlaylari (OlayKodu, OlayTuru, Il, Ilce, Tarih, SiddetSeviyesi, EtkilenenKisi, Durum, AcilYardimGerekli, Aciklama) " +
            "VALUES (@kod, @tur, @il, @ilce, @tarih, @siddet, @etkilenen, @durum, @acil, @aciklama)",
            "@kod", "AFT-2026-012", "@tur", "Deprem", "@il", "Kahramanmaraş", "@ilce", "Elbistan",
            "@tarih", "2026-12-21", "@siddet", "Kritik", "@etkilenen", 920, "@durum", "Aktif",
            "@acil", 1, "@aciklama", "5.6 büyüklüğünde deprem kaydedildi, bölgeye takviye arama kurtarma ve haberleşme ekipleri sevk ediliyor.");

        // --- 8 Müdahale Ekibi (4 görevde [Musait = 0], 4 müsait [Musait = 1, 4 farklı uzmanlık]) ---
        long ekip1 = Ekle(
            "INSERT INTO Ekipler (EkipKodu, EkipAdi, Uzmanlik, LiderAdSoyad, Telefon, PersonelSayisi, Donanimlar, Musait) " +
            "VALUES (@kod, @ad, @uzm, @lider, @tel, @pers, @don, @musait)",
            "@kod", "EKP-001", "@ad", "İzmir Arama Kurtarma Timi", "@uzm", "Arama Kurtarma",
            "@lider", "Kemal Demir", "@tel", "0532 410 11 01", "@pers", 18,
            "@don", "Termal Kamera, Ağır Kurtarma Seti, Uydu Telefonu", "@musait", 0);

        long ekip2 = Ekle(
            "INSERT INTO Ekipler (EkipKodu, EkipAdi, Uzmanlik, LiderAdSoyad, Telefon, PersonelSayisi, Donanimlar, Musait) " +
            "VALUES (@kod, @ad, @uzm, @lider, @tel, @pers, @don, @musait)",
            "@kod", "EKP-002", "@ad", "Ege UMKE Sağlık Ekibi", "@uzm", "Sağlık / UMKE",
            "@lider", "Dr. Zeynep Arslan", "@tel", "0533 520 22 02", "@pers", 12,
            "@don", "İlk Yardım Kiti, Arazi Aracı, Uydu Telefonu", "@musait", 0);

        long ekip3 = Ekle(
            "INSERT INTO Ekipler (EkipKodu, EkipAdi, Uzmanlik, LiderAdSoyad, Telefon, PersonelSayisi, Donanimlar, Musait) " +
            "VALUES (@kod, @ad, @uzm, @lider, @tel, @pers, @don, @musait)",
            "@kod", "EKP-003", "@ad", "Muğla Orman Müdahale Timi", "@uzm", "Yangın Söndürme",
            "@lider", "Murat Kaya", "@tel", "0535 630 33 03", "@pers", 16,
            "@don", "Arazi Aracı, Jeneratör, İlk Yardım Kiti", "@musait", 1);

        long ekip4 = Ekle(
            "INSERT INTO Ekipler (EkipKodu, EkipAdi, Uzmanlik, LiderAdSoyad, Telefon, PersonelSayisi, Donanimlar, Musait) " +
            "VALUES (@kod, @ad, @uzm, @lider, @tel, @pers, @don, @musait)",
            "@kod", "EKP-004", "@ad", "Karadeniz Lojistik Destek Ekibi", "@uzm", "Lojistik / İaşe",
            "@lider", "Selin Yıldız", "@tel", "0536 740 44 04", "@pers", 10,
            "@don", "Arazi Aracı, Jeneratör", "@musait", 0);

        long ekip5 = Ekle(
            "INSERT INTO Ekipler (EkipKodu, EkipAdi, Uzmanlik, LiderAdSoyad, Telefon, PersonelSayisi, Donanimlar, Musait) " +
            "VALUES (@kod, @ad, @uzm, @lider, @tel, @pers, @don, @musait)",
            "@kod", "EKP-005", "@ad", "Ankara Haberleşme ve KBRN Timi", "@uzm", "Haberleşme / KBRN",
            "@lider", "Ahmet Çelik", "@tel", "0537 850 55 05", "@pers", 8,
            "@don", "Uydu Telefonu, Jeneratör, Termal Kamera", "@musait", 0);

        long ekip6 = Ekle(
            "INSERT INTO Ekipler (EkipKodu, EkipAdi, Uzmanlik, LiderAdSoyad, Telefon, PersonelSayisi, Donanimlar, Musait) " +
            "VALUES (@kod, @ad, @uzm, @lider, @tel, @pers, @don, @musait)",
            "@kod", "EKP-006", "@ad", "Marmara Psikososyal Destek Ekibi", "@uzm", "Psikososyal Destek",
            "@lider", "Ayşe Öztürk", "@tel", "0538 960 66 06", "@pers", 9,
            "@don", "İlk Yardım Kiti, Arazi Aracı", "@musait", 1);

        long ekip7 = Ekle(
            "INSERT INTO Ekipler (EkipKodu, EkipAdi, Uzmanlik, LiderAdSoyad, Telefon, PersonelSayisi, Donanimlar, Musait) " +
            "VALUES (@kod, @ad, @uzm, @lider, @tel, @pers, @don, @musait)",
            "@kod", "EKP-007", "@ad", "Anadolu Arama Kurtarma Timi", "@uzm", "Arama Kurtarma",
            "@lider", "Emre Aydın", "@tel", "0534 770 77 07", "@pers", 15,
            "@don", "Termal Kamera, Ağır Kurtarma Seti, Jeneratör", "@musait", 1);

        Ekle(
            "INSERT INTO Ekipler (EkipKodu, EkipAdi, Uzmanlik, LiderAdSoyad, Telefon, PersonelSayisi, Donanimlar, Musait) " +
            "VALUES (@kod, @ad, @uzm, @lider, @tel, @pers, @don, @musait)",
            "@kod", "EKP-008", "@ad", "Akdeniz UMKE Sağlık Timi", "@uzm", "Sağlık / UMKE",
            "@lider", "Dr. Hakan Şahin", "@tel", "0539 880 88 08", "@pers", 11,
            "@don", "İlk Yardım Kiti, Uydu Telefonu, Arazi Aracı", "@musait", 1);

        // --- 10 Acil Yardım Kaynağı (6 kategorinin tamamı, 3 tanesi kritik eşik altında) ---
        long kyn1 = Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-001", "@ad", "Aile Tipi Afet Çadırı", "@kat", "Barınma",
            "@miktar", 240, "@birim", "Adet", "@esik", 50, "@maliyet", 8500.00,
            "@depo", "İzmir Bölge Deposu", "@tarih", "2026-12-18");

        Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-002", "@ad", "Termal Battaniye", "@kat", "Barınma",
            "@miktar", 1200, "@birim", "Adet", "@esik", 300, "@maliyet", 180.00,
            "@depo", "Ankara Merkez Deposu", "@tarih", "2026-12-17");

        long kyn3 = Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-003", "@ad", "Acil Gıda Kumanya Kolisi", "@kat", "Gıda ve Su",
            "@miktar", 650, "@birim", "Koli", "@esik", 150, "@maliyet", 420.00,
            "@depo", "Samsun Lojistik Deposu", "@tarih", "2026-12-19");

        long kyn4 = Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-004", "@ad", "İçme Suyu Paleti (1.5L)", "@kat", "Gıda ve Su",
            "@miktar", 40, "@birim", "Koli", "@esik", 60, "@maliyet", 260.00,
            "@depo", "Trabzon Bölge Deposu", "@tarih", "2026-12-19");

        long kyn5 = Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-005", "@ad", "Travma ve İlk Yardım Çantası", "@kat", "Sağlık / İlaç",
            "@miktar", 145, "@birim", "Set", "@esik", 40, "@maliyet", 1650.00,
            "@depo", "İzmir Bölge Deposu", "@tarih", "2026-12-16");

        long kyn6 = Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-006", "@ad", "Hidrolik Kesme Ayırma Seti", "@kat", "Arama Kurtarma Ekipmanı",
            "@miktar", 12, "@birim", "Set", "@esik", 15, "@maliyet", 42000.00,
            "@depo", "Ankara Merkez Deposu", "@tarih", "2026-12-15");

        long kyn7 = Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-007", "@ad", "Taşınabilir Dizel Jeneratör", "@kat", "Enerji / Isınma",
            "@miktar", 38, "@birim", "Adet", "@esik", 10, "@maliyet", 28500.00,
            "@depo", "İstanbul Avrupa Deposu", "@tarih", "2026-12-14");

        long kyn8 = Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-008", "@ad", "Motorin Yakıt Bidonu", "@kat", "Araç / Yakıt",
            "@miktar", 1800, "@birim", "Litre", "@esik", 500, "@maliyet", 44.50,
            "@depo", "Muğla Saha Deposu", "@tarih", "2026-12-18");

        Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-009", "@ad", "Kışlık Uyku Tulumu", "@kat", "Barınma",
            "@miktar", 25, "@birim", "Adet", "@esik", 40, "@maliyet", 950.00,
            "@depo", "Van Bölge Deposu", "@tarih", "2026-12-20");

        long kyn10 = Ekle(
            "INSERT INTO Kaynaklar (KaynakKodu, KaynakAdi, Kategori, Miktar, Birim, KritikEsik, BirimMaliyet, DepoKonumu, SonGuncelleme) " +
            "VALUES (@kod, @ad, @kat, @miktar, @birim, @esik, @maliyet, @depo, @tarih)",
            "@kod", "KYN-010", "@ad", "Saha Telsiz ve Şarj İstasyonu", "@kat", "Arama Kurtarma Ekipmanı",
            "@miktar", 64, "@birim", "Set", "@esik", 20, "@maliyet", 6800.00,
            "@depo", "Adana Akdeniz Deposu", "@tarih", "2026-12-21");

        // --- 8 Saha Görevlendirmesi (Aktif görevler yalnızca Musait = 0 olan 4 ekipte, Tamamlandı görevler Musait = 1 ekiplerde) ---
        Calistir(
            "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
            "VALUES (@o, @e, @k, @m, @t, @oncelik, @durum, @not)",
            "@o", olay5, "@e", ekip1, "@k", kyn6, "@m", 2,
            "@t", "2026-10-14", "@oncelik", "Kritik", "@durum", "Görevde",
            "@not", "Bayraklı 3. bölge enkaz arama çalışması.");

        Calistir(
            "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
            "VALUES (@o, @e, @k, @m, @t, @oncelik, @durum, @not)",
            "@o", olay5, "@e", ekip2, "@k", kyn5, "@m", 15,
            "@t", "2026-10-14", "@oncelik", "Kritik", "@durum", "Görevde",
            "@not", "Sahra triyaj çadırı sağlık desteği.");

        Calistir(
            "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
            "VALUES (@o, @e, @k, @m, @t, @oncelik, @durum, @not)",
            "@o", olay6, "@e", ekip4, "@k", kyn4, "@m", 25,
            "@t", "2026-10-21", "@oncelik", "Yüksek", "@durum", "Yolda",
            "@not", "Çayeli merkez ve iki köye temiz su ve kumanya sevki.");

        Calistir(
            "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
            "VALUES (@o, @e, @k, @m, @t, @oncelik, @durum, @not)",
            "@o", olay8, "@e", ekip5, "@k", kyn7, "@m", 3,
            "@t", "2026-11-06", "@oncelik", "Normal", "@durum", "Görevde",
            "@not", "Kesintili bölgede kesintisiz telsiz ve uydu iletişimi sağlanıyor.");

        Calistir(
            "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
            "VALUES (@o, @e, @k, @m, @t, @oncelik, @durum, @not)",
            "@o", olay12, "@e", ekip1, "@k", kyn10, "@m", 8,
            "@t", "2026-12-21", "@oncelik", "Kritik", "@durum", "Yolda",
            "@not", "Elbistan takviye arama kurtarma ve haberleşme desteği.");

        Calistir(
            "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
            "VALUES (@o, @e, @k, @m, @t, @oncelik, @durum, @not)",
            "@o", olay3, "@e", ekip3, "@k", kyn8, "@m", 400,
            "@t", "2026-09-12", "@oncelik", "Kritik", "@durum", "Tamamlandı",
            "@not", "Soğutma çalışmaları ve arazöz yakıt ikmali tamamlandı.");

        Calistir(
            "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
            "VALUES (@o, @e, @k, @m, @t, @oncelik, @durum, @not)",
            "@o", olay1, "@e", ekip6, "@k", kyn1, "@m", 30,
            "@t", "2026-08-10", "@oncelik", "Yüksek", "@durum", "Tamamlandı",
            "@not", "Manavgat geçici barınma alanında psikososyal destek tamamlandı.");

        Calistir(
            "INSERT INTO Gorevlendirmeler (OlayId, EkipId, KaynakId, VerilenMiktar, GorevTarihi, Oncelik, Durum, Notlar) " +
            "VALUES (@o, @e, @k, @m, @t, @oncelik, @durum, @not)",
            "@o", olay2, "@e", ekip7, "@k", kyn3, "@m", 40,
            "@t", "2026-08-23", "@oncelik", "Normal", "@durum", "Tamamlandı",
            "@not", "Edremit saha taraması ve kumanya dağıtımı tamamlandı.");
    }

    // ------------------------------------------------------------------
    // Aşağısı hocanın Hafta 11 Veritabani.cs çekirdek metotlarıdır.
    // Parametreler sırayla verilir: "@ad", değer, "@fiyat", değer, ...
    // ------------------------------------------------------------------

    // INSERT, UPDATE, DELETE, CREATE → etkilenen satır sayısını döndürür
    public static int Calistir(string sql, params object[] p)
    {
        using (SqliteConnection b = Ac())
        using (SqliteCommand k = Komut(b, sql, p))
        {
            return k.ExecuteNonQuery();
        }
    }

    // SELECT → bütün sonucu tablo olarak döndürür (DataGridView.DataSource, ComboBox.DataSource)
    public static DataTable Tablo(string sql, params object[] p)
    {
        using (SqliteConnection b = Ac())
        using (SqliteCommand k = Komut(b, sql, p))
        using (SqliteDataReader o = k.ExecuteReader())
        {
            // Satır satır doldururuz: DataTable.Load, JOIN'li sorgularda tablodaki
            // UNIQUE/anahtar kurallarını sonuca taşıyıp "Failed to enable constraints" hatası verebilir.
            DataTable t = new DataTable();
            for (int i = 0; i < o.FieldCount; i++)
                t.Columns.Add(o.GetName(i), typeof(object));
            while (o.Read())
            {
                object[] satir = new object[o.FieldCount];
                o.GetValues(satir);
                t.Rows.Add(satir);
            }
            return t;
        }
    }

    // Tek değer: COUNT(*), SUM(...), MAX(...), bir Ad... Sonuç yoksa null döner
    public static object Deger(string sql, params object[] p)
    {
        using (SqliteConnection b = Ac())
        using (SqliteCommand k = Komut(b, sql, p))
        {
            object v = k.ExecuteScalar();
            return v == DBNull.Value ? null : v;
        }
    }

    // INSERT yapar ve yeni satırın Id'sini döndürür
    public static long Ekle(string sql, params object[] p)
    {
        using (SqliteConnection b = Ac())
        {
            using (SqliteCommand k = Komut(b, sql, p)) k.ExecuteNonQuery();
            using (SqliteCommand k = Komut(b, "SELECT last_insert_rowid()", new object[0]))
                return Convert.ToInt64(k.ExecuteScalar());
        }
    }

    private static SqliteConnection Ac()
    {
        SqliteConnection b = new SqliteConnection(Baglanti);
        b.Open();
        using (SqliteCommand k = b.CreateCommand())
        {
            k.CommandText = "PRAGMA foreign_keys = ON";   // tablolar arası bağları denetle
            k.ExecuteNonQuery();
        }
        return b;
    }

    private static SqliteCommand Komut(SqliteConnection b, string sql, object[] p)
    {
        if (p.Length % 2 != 0)
            throw new ArgumentException("Parametreler çift çift verilmeli: \"@ad\", değer, \"@fiyat\", değer ...");
        SqliteCommand k = b.CreateCommand();
        k.CommandText = sql;
        for (int i = 0; i < p.Length; i += 2)
            k.Parameters.AddWithValue((string)p[i], p[i + 1] ?? DBNull.Value);
        return k;
    }
}
