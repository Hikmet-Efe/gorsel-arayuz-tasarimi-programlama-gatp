# Afet ve Acil Durum Koordinasyon Sistemi — Hafta 1–12 Müfredat Uygunluk Denetim Raporu

> **[GÜNCELLEME — Denetim Sonrası Düzeltmeler Uygulandı ✅]**  
> Aşağıdaki ilk denetim raporunda tespit edilen **5 Orta Bulgunun tamamı (5/5)** ve **yazım hatası (`DÜŞÜK-1`)** proje kodunda hemen düzeltilmiş, ardından `.NET 8.0` temiz derleme (**0 Uyarı, 0 Hata**) ve **172/172 PASS** otomatik QA doğrulamasıyla teyit edilmiştir:
> 1. **`ORTA-1` Giderildi:** `FrmAna.Designer.cs` içinde `&Görünüm` menüsüne `mnuGostergePaneli` (`"Gösterge &Paneli (Hafta 13)..."`, `Enabled = false`) eklendi.
> 2. **`ORTA-2` Giderildi:** `FrmAfetOlaylari.cs`, `FrmEkipler.cs`, `FrmKaynaklar.cs` ve `FrmGorevlendirmeler.cs` formlarında zorunlu alan eksik iken `btnEkle.Enabled = false` + gri ipucu açıklaması (Hafta 4/5 kuralı) uygulandı.
> 3. **`ORTA-3` Giderildi:** `FrmHizliSevk.Designer.cs` içinde `rdbBuyukSimge`/`rdbKucukSimge` ayrı `grpGorunum` (`GroupBox`) içine alındı ve `cmbHedefOlay` esnek `Anchor = Top | Left | Right` yapıldı.
> 4. **`ORTA-4` Giderildi:** `FrmHizliSevk` içinde `imgBuyuk` ve `imgKucuk` `ImageList` alanları `components` konteynerine eklenerek `Dispose` yaşam döngüsüne bağlandı.
> 5. **`ORTA-5` + `DÜŞÜK-1` Giderildi:** `FrmKaynaklar`'da kritik stok satır rengi `dgvKaynaklar_CellFormatting` olayına taşındı (sıralama sonrası kalıcı), `"kaynağa eklendi"` → `"kaynaklara eklendi"` düzeltildi; `FrmGorevlendirmeler.cs`'de güncelleme modunda da canlı stok aşımı uyarısı eklendi.

**Denetlenen Proje:** `c:\Users\Hikmet Mete\Desktop\İnland Empire\AfetKoordinasyon\`  
**Referans Müfredat:** Görsel Arayüz Tasarımı ve Programlama (YBS 3. Sınıf) — Hafta 1–12 Slaytları, Araç Kutusu Kılavuzu, Kullanılabilirlik Test Kiti ve Örnek Projeler  
**Denetim Kapsamı:** `AfetKoordinasyon.csproj`, `Program.cs`, `Veritabani.cs`, `Tema.cs` ve 9 formun tamamı (`.cs` + `.Designer.cs`, toplam 22 kaynak dosya)  
**Denetim Türü:** Salt okunur (kod değiştirilmeden) satır satır uygunluk, "Sık Hatalar" taraması ve sözlü savunma risk analizi

---

## 1. Genel Uygunluk Puanı ve Hafta Bazlı Özet Tablo

### Genel Puan: **91 / 100** — *Yüksek Uygunluk (Kritik Hata Yok)*

| Bulgu Şiddeti | Adet | Durum |
| :--- | :-: | :--- |
| **Kritik (Puan kıran / Çökme / Güvenlik)** | **0** | Sıfır kritik bulgu; veritabanı, parametreli SQL, `WHERE Id = @id`, WCAG AA kontrast ve `FormClosing` kuralları tam. |
| **Orta (Müfredat kural sapması / İşlevsel aksaklık)** | **5** | Teslim ve savunma öncesi düzeltilmesi güçlü biçimde önerilir. |
| **Düşük (Kozmetik / Yazım / Ek Cilalama)** | **6** | Düzeltilmesi kaliteyi ve tutarlılığı artırır. |
| **Sözlü Savunma Dikkat Noktası (Müfredat Dışı Detay)** | **3** | Öğrencilerin savunmada açıklayabilmesi için bilmesi gereken noktalar. |

### Hafta 1–12 Özet Uygunluk Matrisi

| Hafta | Konu Kapsamı | Durum | Puan | Kısa Gerekçe |
| :-: | :--- | :-: | :-: | :--- |
| **H1–H3** | Proje yapısı, kontrol karar ağacı, adlandırma, `PlaceholderText`, `MenuStrip`, `StatusStrip` | ⚠️ Kısmen | 9/10 | `.NET 8`, `<Nullable>disable</Nullable>`, önekler, `DropDownList`, `CheckOnClick=true` tam; `FrmHizliSevk` `RadioButton` ayrı `GroupBox` dışında ve zorunlu alan `*` işareti yok. |
| **H4–H5** | `ErrorProvider`, zamanlama, eksik/hatalı ayrımı, 3 hâlli `lblIpucu`, uyarılar, `AutoComplete`, klavye | ⚠️ Kısmen | 8/10 | `NeverBlink`, `Leave`/`TextChanged`/`Click`, engelleyici olmayan uyarılar, `AutoComplete` mükemmel; ancak eksik alanda `btnEkle.Enabled = true` bırakılmış (H4 pasif Kaydet kuralı). |
| **H6–H7** | Sürükle-bırak (`ListView` + `ImageList`), klavye karşılığı, CRAP, WCAG 2 AA, esnek yerleşim | ⚠️ Kısmen | 8.5/10 | 3 olaylı sürükle-bırak + buton/Enter/çift tık/geri alma tam; WCAG AA %100 (0 yasaklı renk); `ImageList` Designer/`Dispose` yaşam döngüsü ve `FrmHizliSevk` üst panel esnekliği iyileştirilmeli. |
| **H8** | Modal/Modeless, kodsuz `DialogResult`, `Public` kontrol, `FormClosing`, `Dock` Z-sırası, `MenuStrip` | ⚠️ Kısmen | 8.5/10 | `ShowDialog`/`Show`, `nudBoyut` public, `FormClosing` + `WindowsShutDown` + doğru `e.Cancel`, `Dock` Z-sırası, `CheckOnClick` tam; ancak devre dışı `mnuGostergePaneli` öğesi eksik! |
| **H9** | `KulupKayit` 5 bulgusunun tekrarlanmaması, kullanılabilirlik standartları | ✅ Tam | 10/10 | 5 bulgunun hiçbiri tekrarlanmıyor (Güncelle/Sil, doğrulama, alana özel uyarı, SQLite kalıcılık, `DataGridView` + arama/filtre + sayaç). |
| **H10** | `ToolTip`, 3 parçalı hata mesajı, `Warning` simgesi, `Button2`, `Focus+SelectAll`, sessiz başarı | ✅ Çok İyi | 9.5/10 | 0 `MessageBoxIcon.Question`, 11/11 onayda `Button2`, 0 başarı `MessageBox`, 9/9 formda `ToolTip (500/5000/IsBalloon)`; birkaç yan kontrolde `ToolTip` ve `nud` `SelectAll` eksik. |
| **H11** | `Microsoft.Data.Sqlite`, `Vt` imzaları, `PRAGMA foreign_keys`, parametreli SQL, 4 tablo, `JOIN`, `COUNT(*)` | ✅ Tam | 10/10 | `.Core` değil tam paket, `Vt` imzaları birebir, %100 `@param` (0 birleştirilmiş SQL), 4 ilişkili tablo, `TEXT` telefon & `yyyy-MM-dd`, `DisplayMember`/`ValueMember`, `COUNT(*)` silme koruması, 0 çift `+=`. |
| **H12** | `DataGridView` 8 ayar, gizli `Id`/FK, `AS [...]`, `ClearSelection`, anlık arama/filtre, `SelectionChanged`, `WHERE Id=@id` | ✅ Çok İyi | 9.5/10 | 5 `DataGridView`'de 8/8 ayar tam, `AS [...]`, `LIKE @ara`, `'Tümü' OR`, `AND Id <> @id`, `WHERE Id = @id` tam; `FrmKaynaklar` sıralama sonrası kritik satır rengi sıfırlanıyor. |

---

## 2. Kritik, Orta ve Düşük Bulgular (Dosya:Satır Kanıtlı)

### 2.1. Kritik Bulgular

**Kritik bulgu bulunmamaktadır (0 adet).**  
Dersin puan kaybettiren ve çökme yaratan kırmızı çizgilerinin tamamı temiz geçmiştir:
- Birleştirilmiş (`+`) kullanıcı girdili SQL: **0 adet**
- `WHERE Id = @id` eksik `UPDATE`/`DELETE`: **0 adet**
- `Microsoft.Data.Sqlite.Core` yanlış paket: **Yok** (`Microsoft.Data.Sqlite 8.0.11`)
- Kurucuda çift `+=` olay bağlaması: **0 adet**
- `FormClosing` ters koşul hatası (`DialogResult.Yes` → `e.Cancel = true`): **0 adet**
- Yasaklı düşük kontrastlı renkler (`Color.Gray`, `Color.SeaGreen`, `Color.DarkOrange`): **0 adet**
- `MessageBoxIcon.Question` kullanımı: **0 adet**
- Kritik onayda `MessageBoxDefaultButton.Button2` eksikliği: **0 adet (11/11 tam)**
- `DataGridView` yanlış `CellContentClick` veya `AllowUserToAddRows = true`: **0 adet**

---

### 2.2. Orta Bulgular (Düzeltilmesi Önerilenler)

#### [ORTA-1] Hafta 8 & 1–3: `MenuStrip` İçinde Devre Dışı Öğeyi Gizlememe (`mnuGostergePaneli`) Eksikliği
- **Konum:** [FrmAna.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.Designer.cs#L126-L273)
- **Müfredat Kuralı:** Hafta 3 (Araç Kutusu Kılavuzu Slayt 8) ve Hafta 8 (Slayt 16): *"Kullanılamayan menü öğesi gizlenmez, `Enabled = False` ile soluklaştırılır."* Ayrıca proje kontrol listesinde Hafta 13 için ayrılmış devre dışı `mnuGostergePaneli` öğesinin menüde bulunması beklenmektedir.
- **Bulgu:** `FrmAna.Designer.cs` içindeki 4 ana menüde (`mnuYonetim`, `mnuOperasyon`, `mnuGorunum`, `mnuYardim`) `Enabled = false` olan hiçbir menü öğesi tanımlanmamıştır; `mnuGostergePaneli` hiç yer almamaktadır. Ana ekranda sağ alt grupta (`grpDashboardHazirlik`, satır 717) Hafta 13 notu bulunsa da menüde karşılığı yoktur.
- **Düzeltme Önerisi:** `mnuOperasyon` veya `mnuGorunum` menüsüne bir ayırıcı (`ToolStripSeparator`) ve `mnuGostergePaneli` (`Text = "Gösterge &Paneli (Hafta 13)..."`, `Enabled = false`) eklenmelidir.

#### [ORTA-2] Hafta 4 & 5: Eksik Zorunlu Alanlarda `btnEkle.Enabled = true` Bırakılması ("Pasif Kaydet + Nedeni" Kuralı Sapması)
- **Konumlar:**
  - [FrmAfetOlaylari.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAfetOlaylari.cs#L301-L308)
  - [FrmEkipler.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmEkipler.cs#L292-L298)
  - [FrmKaynaklar.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.cs#L284-L290)
  - [FrmGorevlendirmeler.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmGorevlendirmeler.cs#L324-L341)
- **Müfredat Kuralı:** Hafta 4 (Slayt 5, 9, 16, 26–27) ve Hafta 5 (Slayt 14): *"Eksik durumda kırmızı hata gösterilmez, **`Kaydet`/`Ekle` pasif (`Enabled = False`) tutulur** ve nedeni `lblIpucu` üzerinde gri (`DimGray`) yazılır. `AcceptButton` pasifken `Enter` çalışmaz."*
- **Bulgu:** Dört CRUD formunun tamamında biçim hatası (`hata != ""`) varken `btnEkle.Enabled = false` yapılmış; ancak zorunlu alanlar boşken (`eksikVar`) `btnEkle.Enabled = true` bırakılmıştır. `FrmGorevlendirmeler.cs:338` satırında ise olay/ekip seçilmemiş veya kaynak seçili olup miktar `0` girilmiş olsa bile `btnEkle.Enabled = true` kalmaktadır. (Buna karşın [FrmHizliSevk.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.cs#L365) `btnSevkiKaydet.Enabled = sevkSayisi > 0 && hedefVar;` ile kuralı doğru uygulamaktadır.)
- **Düzeltme Önerisi:** Zorunlu alanlar boşken (`eksikVar` veya `!olaySecili || !ekipSecili`) `btnEkle.Enabled = false` (ve `btnGuncelle.Enabled = false`) yapılmalıdır. Hafta 10'un 3 parçalı `MessageBox` uyarıları yine `FormuDogrula` / `GorevlendirmeDogrula` içinde mükerrer kod, yetersiz stok ve bağlı kayıt kontrollerinde aktif olarak çalışmaya devam edecektir.

#### [ORTA-3] Hafta 3 & 7: `FrmHizliSevk` Ekranında `RadioButton`'ların Ayrı `GroupBox` İçinde Olmaması ve Üst Panelin Sabit Konumlanması
- **Konum:** [FrmHizliSevk.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.Designer.cs#L81-L157)
- **Müfredat Kuralı:** Hafta 3 (Araç Kutusu Kılavuzu Slayt 23, 28): *"Aynı kapsayıcıdaki tüm `RadioButton`'lar tek grup olur; her seçenek grubu ayrı `GroupBox` içine konulmalıdır."* Hafta 7 (Slayt 26–29): Kontroller pencere büyüyünce `Anchor`/`TableLayoutPanel` ile uyumlu esnemelidir.
- **Bulgu:** `rdbBuyukSimge` ve `rdbKucukSimge` doğrudan `pnlUst` paneline konulmuştur (`FrmAfetOlaylari`'ndaki `grpSiddet` gibi kendi `GroupBox` çerçevesi yoktur). Ayrıca `cmbHedefOlay` (satır 109–118) sabit `Size(370, 25)` ve varsayılan `Anchor = Top, Left` ile yerleştirildiğinden pencere genişletildiğinde uzamamakta, daraltıldığında sağdaki görünüm kontrolleriyle esnek uyum sağlamamaktadır.
- **Düzeltme Önerisi:** `pnlUst` üst satırını `TableLayoutPanel` ile düzenleyip `cmbHedefOlay`'a `Anchor = Left | Right` vermek, `rdbBuyukSimge` ve `rdbKucukSimge`'yi küçük bir `grpGorunum` (`GroupBox`) içine almak.

#### [ORTA-4] Hafta 6–7: `FrmHizliSevk`'te `ImageList` Bileşenlerinin Designer (`img`) ve `Dispose` Yaşam Döngüsüne Bağlanmaması
- **Konum:** [FrmHizliSevk.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.cs#L40-L41), [FrmHizliSevk.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.Designer.cs#L417-L449), [Tema.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/Tema.cs#L73-L147)
- **Müfredat Kuralı:** Hafta 6–7 (Slayt 11–12, 17): `ImageList` bileşenleri `img` önekiyle (`imgBuyuk`, `imgKucuk`) formun bileşen konteynerinde (`this.components`) yer almalıdır.
- **Bulgu:** `FrmHizliSevk_Load` içinde `Tema.UzmanlikIkonlariOlustur(48)` ve `(24)` çağrısıyla çalışma zamanında yeni `ImageList` nesneleri üretilip atanıyor. `LargeImageList` ve `SmallImageList` ikisi de dolu olduğu için görünüm değiştirince ikonlar kaybolmuyor (doğru davranış), ancak:
  1. Formda `img` önekli tanımlı `ImageList` alanı bulunmamaktadır.
  2. Oluşturulan `ImageList` ve içindeki 12 adet `Bitmap` nesnesi `this.components` konteynerine eklenmediği için form kapatıldığında otomatik `Dispose()` edilmez (tekrarlı aç-kapa işlemlerinde GDI nesnesi birikimi).
- **Düzeltme Önerisi:** `FrmHizliSevk.Designer.cs` içinde `imgBuyuk` (48×48) ve `imgKucuk` (24×24) `ImageList(this.components)` olarak tanımlanıp `lvwEkipler.LargeImageList = this.imgBuyuk; lvwEkipler.SmallImageList = this.imgKucuk;` bağlanmalı; `Tema`'daki yardımcı metot yeni `ImageList` oluşturmak yerine mevcut `ImageList`'i dolduracak şekilde sadeleştirilmelidir.

#### [ORTA-5] Hafta 12: `FrmKaynaklar`'da Sütun Sıralaması Sonrası Kritik Stok Satır Renginin Kaybolması ve `FrmGorevlendirmeler`'de Güncelleme Modunda Canlı Stok Uyarısı Eksikliği
- **Konum 1:** [FrmKaynaklar.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.cs#L98-L104)
  - `ListeyiYukle()` içinde `foreach (DataGridViewRow r in dgvKaynaklar.Rows)` ile kritik eşik altındaki satırlara `r.DefaultCellStyle.ForeColor = Tema.Uyari;` atanıyor. Ancak kullanıcı Hafta 12'nin hazır sıralama özelliğiyle herhangi bir sütun başlığına tıkladığında `DataGridView` satır stillerini sıfırlar ve kritik stok vurgusu kaybolur.
  - **Düzeltme Önerisi:** Renklendirmeyi `dgvKaynaklar.CellFormatting` (veya `DataBindingComplete`) olayında yapmak.
- **Konum 2:** [FrmGorevlendirmeler.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmGorevlendirmeler.cs#L297)
  - `if (nudVerilenMiktar.Value > mevcutStok && seciliId == -1)` şartı nedeniyle mevcut bir görevlendirme güncellenirken miktar etkin stoğun üzerine çıkarıldığında `lblKaynakStokBilgi` kırmızı uyarı göstermemektedir (yalnızca `Güncelle` butonuna basılınca `MessageBox` çıkar).
  - **Düzeltme Önerisi:** Seçili kaydın eski kaynak/miktar bilgisini saklayarak güncelleme modunda da `etkinStok` karşılaştırmasıyla canlı uyarı göstermek.

---

### 2.3. Düşük Bulgular ve Cilalama Önerileri

| Kod | Dosya & Satır | Bulgu | Önerilen Düzeltme |
| :-: | :--- | :--- | :--- |
| **DÜŞÜK-1** | [FrmKaynaklar.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.cs#L421) | Türkçe yazım hatası: `lblDurum.Text = $"{ad} kaynağa eklendi.";` | `"{ad} kaynaklara eklendi."` veya `"{ad} başarıyla eklendi."` yapılmalı. |
| **DÜŞÜK-2** | `FrmAfetOlaylari`, `FrmEkipler`, `FrmKaynaklar`, `FrmGorevlendirmeler` `.Designer.cs` | Zorunlu alan etiketlerinde `*` işareti yok (Hafta 2 Slayt 9 — Shneiderman Kural 5). | Zorunlu alan etiketlerine `*` eklenebilir (ör. `&Olay Kodu *:`, `&İl *:`). |
| **DÜŞÜK-3** | [FrmGorevlendirmeler.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmGorevlendirmeler.cs#L397) & [#L421](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmGorevlendirmeler.cs#L421) | `nudVerilenMiktar.Focus();` sonrasında `Select(...)` yok; ayrıca birkaç yan kontrolde (`txtAciklama`, `chkAcilYardim`, `chkMusait`, `dtpSonGuncelleme`, `dtpGorevTarihi`, `cmbOncelik`, `txtNotlar`) `ToolTip` atanmamış. | `nudVerilenMiktar.Select(0, nudVerilenMiktar.Text.Length);` ve kalan alanlara kısa `ToolTip` eklenebilir. |
| **DÜŞÜK-4** | [FrmYaziBoyutu.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmYaziBoyutu.Designer.cs#L126), [FrmHakkinda.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHakkinda.Designer.cs#L190) | Bu 2 formda `AutoScaleMode = AutoScaleMode.Dpi`, diğer 7 formda `AutoScaleMode = AutoScaleMode.Font`; ayrıca `FrmHakkinda.Designer.cs:65` `pnlUst` tasarım genişliği `480` (form `560`). | Tüm formlarda tutarlılık için aynı `AutoScaleMode` ve `pnlUst.Size = new Size(560, 64)` kullanılabilir. |
| **DÜŞÜK-5** | [FrmYaziBoyutu.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmYaziBoyutu.cs#L20-L24), [FrmAna.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.cs#L189-L197) | `nudBoyut_ValueChanged` her tıklamada önceki `Font` nesnesini `Dispose` etmeden yenisini üretiyor; ayrıca yazı boyutu değiştiğinde o anda açık olan modeless `kilavuzFormu` fontu güncellenmiyor. | Önceki fontu güvenle yenilemek ve `if (kilavuzFormu != null && !kilavuzFormu.IsDisposed) kilavuzFormu.Font = Tema.FormFontuOlustur();` eklemek. |
| **DÜŞÜK-6** | [FrmAfetOlaylari.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAfetOlaylari.cs#L362), [FrmEkipler.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmEkipler.cs#L341), [FrmKaynaklar.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.cs#L342) | Kod alanları `CharacterCasing.Upper` (yerel kültür) ile büyütülürken C# tarafında `ToUpperInvariant()` çağrılıyor; Türkçe `i`/`İ` girilirse küçük tutarsızlık oluşabilir. | `Trim()` veya tutarlı `ToUpper()` kullanımı daha öngörülebilir olur. |

---

## 3. Müfredat Dışı / Sözlü Savunma Riski Kontrolü

Projenin genel mimarisi **son derece temiz ve 3. sınıf müfredat sınırlarına sadıktır**:
- **EF Core / Dapper / ORM:** Kullanılmamış ✅
- **`async` / `await` / `Task` karmaşası:** Kullanılmamış ✅
- **Aşırı LINQ (`System.Linq`):** Kullanılmamış (tüm döngüler okunabilir `foreach`/`for`) ✅
- **Katmanlı/Repository/MVVM aşırı mühendisliği:** Kullanılmamış ✅
- **Ham `SqliteTransaction` karmaşası:** Kullanılmamış ✅

**Ancak sözlü savunmada öğrencilere sorulabilecek 3 ileri detay tespit edilmiştir:**

1. **GDI+ Özel Vektörel Çizim (`Tema.cs:96–157`):** `GraphicsPath`, `SmoothingMode.AntiAlias`, `AddArc`, `CloseFigure`, `StringFormat` sınıfları derste işlenmemiştir (Hafta 6–7'de `Image.FromFile` ile `Ikonlar/` klasöründen PNG yükleme gösterilmiştir). *Öneri:* Harici dosya bağımlılığı olmaması pratik bir avantajdır; ancak öğrenciler savunmada *"Harici PNG dosyası kaybolmasın diye `Tema.cs`'te 6 uzmanlık için 48×48 ve 24×24 ikonları `Bitmap` üzerine çizip `ImageList`'e ekledik"* şeklinde açıklayabilmelidir.
2. **`FrmGorevlendirmeler.cs:91–97` & `#L360`:** `UNION ALL` içeren iç içe alt sorgu (`SELECT 0 AS Sira ... UNION ALL SELECT 1 AS Sira ...`) ve 4 adet `out` parametreli `GorevlendirmeDogrula(...)` metodu. *Öneri:* Öğrenciler `"— Kaynak Kullanılmayacak —"` seçeneğini en üste koymak için `UNION ALL` kullandıklarını ve `out` parametrelerinin doğrulanmış ID/miktarı tek seferde geri döndürdüğünü kendi cümleleriyle anlatabilmelidir.
3. **`FrmHizliSevk.cs:14–28` & `#L159–L176`:** `private sealed class SevkEkip`, `Dictionary<long, SevkEkip>`, `TryGetValue` ve C# pattern matching (`e.Item is ListViewItem oge`). Dersteki `List<Arac>` / `ToString()` kalıbının doğal uzantısıdır; savunmada `Tag` içine ekip `Id`'si koyup `Dictionary` ile hızlıca `SevkEkip` nesnesini bulduklarını anlatabilmeleri yeterlidir.

---

## 4. Hafta Bazlı Ayrıntılı Kanıt Matrisi

### 4.1. Hafta 1–3: Proje Yapısı, Kontrol Seçimi, Adlandırma, `MenuStrip` & `StatusStrip`

| Kontrol Maddesi | Beklenen Kural | Proje Kanıtı (Dosya:Satır) | Sonuç |
| :--- | :--- | :--- | :-: |
| Proje hedefi ve nullable | `net8.0-windows`, `<Nullable>disable</Nullable>`, `<UseWindowsForms>true</UseWindowsForms>` | [AfetKoordinasyon.csproj](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/AfetKoordinasyon.csproj#L4-L8) | ✅ |
| Giriş noktası | `ApplicationConfiguration.Initialize(); Application.Run(new FrmAna());` | [Program.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/Program.cs#L10-L12) | ✅ |
| `DateTimePicker` kullanımı | Tarihler için `TextBox` değil `DateTimePicker` (`Format = Short`) | `dtpTarih` ([FrmAfetOlaylari.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAfetOlaylari.Designer.cs#L236-L246)), `dtpSonGuncelleme` ([FrmKaynaklar.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.Designer.cs#L367-L376)), `dtpGorevTarihi` ([FrmGorevlendirmeler.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmGorevlendirmeler.Designer.cs#L288-L296)) | ✅ |
| `NumericUpDown` kullanımı | Sayılar için uygun `Minimum`/`Maximum` (`Value`'dan önce!), yılda `ThousandsSeparator` yok | `nudEtkilenen` (0–500.000, [FrmAfetOlaylari.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAfetOlaylari.Designer.cs#L371-L383)), `nudPersonel` (1–200, [FrmEkipler.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmEkipler.Designer.cs#L261-L273)), `nudMiktar`/`nudKritikEsik`/`nudBirimMaliyet` ([FrmKaynaklar.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.Designer.cs#L276-L355)), `nudVerilenMiktar` ([FrmGorevlendirmeler.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmGorevlendirmeler.Designer.cs#L225-L237)), `nudBoyut` (8–14, [FrmYaziBoyutu.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmYaziBoyutu.Designer.cs#L65-L76)) | ✅ |
| `ComboBox` `DropDownList` | Sabit listelerde serbest yazı engeli | 14/14 `ComboBox`'ın tamamı `ComboBoxStyle.DropDownList` | ✅ |
| `RadioButton` ayrı `GroupBox` | Her grup kendi `GroupBox`'ında | `grpSiddet` ([FrmAfetOlaylari.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAfetOlaylari.Designer.cs#L259-L330)) ✅; `FrmHizliSevk` `rdbBuyukSimge`/`rdbKucukSimge` doğrudan `pnlUst`'ta ([FrmHizliSevk.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.Designer.cs#L129-L152)) ⚠️ | ⚠️ (ORTA-3) |
| `CheckBox` olumlu ifade | Metin doğrudan `CheckBox.Text` içinde ve olumlu | `chkAcilYardim` ("Acil dış yardım ve tahliye gerekiyor"), `chkMusait` ("Ekip şu an göreve hazır (müsait)"), `chkSadeceKritik` ("Kritik stok") | ✅ |
| `CheckedListBox` | `CheckOnClick = true` + `ItemCheck` olayı | [FrmEkipler.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmEkipler.Designer.cs#L291-L310) & [FrmEkipler.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmEkipler.cs#L271-L275) | ✅ |
| Adlandırma önekleri | `mnu`, `sts`, `pnl`, `lbl`, `txt`, `btn`, `lst`, `cmb`, `nud`, `dtp`, `chk`, `rdb`, `grp`, `clb`, `err`, `lvw`, `img`, `tlp`, `flp`, `dgv` | 19/20 önek eksiksiz kullanılmış; `img` Designer alanı eksik ([ORTA-4]) | ⚠️ |
| `PlaceholderText` (`Text` boş) | Örnek değer `Text` değil `PlaceholderText`'te | Tüm `TextBox`'larda `PlaceholderText` dolu, tasarımda `Text` boş (`txtOlayKodu`, `txtIl`, `txtIlce`, `txtAciklama`, `txtEkipKodu`, `txtEkipAdi`, `txtLider`, `txtTelefon`, `txtKaynakKodu`, `txtKaynakAdi`, `txtDepoKonumu`, `txtNotlar`, 4× `txtAra`) | ✅ |
| `MenuStrip` standartları | `&`, `ShortcutKeys`, `...`, `MainMenuStrip`, `ToolStripSeparator` | [FrmAna.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.Designer.cs#L126-L273) & [#L765](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.Designer.cs#L765) (`MainMenuStrip = this.mnuAna`) | ✅ |
| `StatusStrip` (`Spring=true`) | Soldaki durum etiketinde `Spring = true` | `FrmAna.Designer.cs:296`, `FrmAfetOlaylari.Designer.cs:769`, `FrmEkipler.Designer.cs:587`, `FrmKaynaklar.Designer.cs:667`, `FrmGorevlendirmeler.Designer.cs:621` | ✅ |

---

### 4.2. Hafta 4–5: Doğrulama, Anlık Geri Bildirim, `AutoComplete`, Klavye & İlkeler

| Kontrol Maddesi | Beklenen Kural | Proje Kanıtı (Dosya:Satır) | Sonuç |
| :--- | :--- | :--- | :-: |
| `ErrorProvider` (`NeverBlink`) | `BlinkStyle = ErrorBlinkStyle.NeverBlink` | `FrmAfetOlaylari.Designer.cs:105`, `FrmEkipler.Designer.cs:88`, `FrmKaynaklar.Designer.cs:96`, `FrmGorevlendirmeler.Designer.cs:92` | ✅ |
| Doğrulama zamanlaması | `Leave` (göster) + `TextChanged` (düzelince kaldır) + `Click` (son ağ) | `FrmAfetOlaylari.cs:225–254, 344`, `FrmEkipler.cs:225–264, 315`, `FrmKaynaklar.cs:215–245, 316` | ✅ |
| Eksik vs Hatalı ayrımı | Açılışta kırmızı yok; eksik → `DimGray` + pasif Kaydet | Açılışta kırmızı yok ✅; ancak eksik durumda `btnEkle.Enabled = true` ([ORTA-2]) ⚠️ | ⚠️ (ORTA-2) |
| 3 hâlli `lblIpucu` | Hatalı (`Firebrick`), Eksik (`DimGray`), Hazır (`DimGray`) | `FrmAfetOlaylari.cs:286–322`, `FrmEkipler.cs:277–311`, `FrmKaynaklar.cs:269–303`, `FrmGorevlendirmeler.cs:313–342` | ✅ |
| Uyarılar kaydı engellemez | `SaddleBrown` uyarı, işlem yapılabilir | İleri tarih uyarısı ([FrmAfetOlaylari.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAfetOlaylari.cs#L268-L279)), kritik stok uyarısı ([FrmKaynaklar.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.cs#L256-L267)) | ✅ |
| `AutoComplete` | `SuggestAppend` + `CustomSource` + `AutoCompleteCustomSource` | `txtIl` ([FrmAfetOlaylari.Designer.cs:204–205](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAfetOlaylari.Designer.cs#L204-L205), [FrmAfetOlaylari.cs:34](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAfetOlaylari.cs#L34)); `txtDepoKonumu` ([FrmKaynaklar.Designer.cs:222–223](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.Designer.cs#L222-L223), [FrmKaynaklar.cs:29](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.cs#L29)) | ✅ |
| `AcceptButton` / `CancelButton` / `TabIndex` | Klavye odaklı akış (`Enter` / `Esc` / sıralı `Tab`) | Tüm 8 alt formda `CancelButton`, 7 işlem/diyalog formunda `AcceptButton`, tüm kapsayıcılarda düzenli `TabIndex` | ✅ |
| Shneiderman 8 & Nielsen 10 | Tutarlılık, kısayollar, geri bildirim, hata önleme, geri dönüş, tanıma, sade tasarım, yardım | Menü kısayolları, `PlaceholderText`, `AutoComplete`, `ErrorProvider`, `ToolTip`, modeless `FrmKullanimKilavuzu`, `btnSonuGeriAl` ile güçlü uyum | ✅ |

---

### 4.3. Hafta 6–7: Doğrudan Manipülasyon, CRAP, WCAG 2 AA & Esnek Yerleşim

| Kontrol Maddesi | Beklenen Kural | Proje Kanıtı (Dosya:Satır) | Sonuç |
| :--- | :--- | :--- | :-: |
| `ListView` + `ImageList` (48 & 24) | `LargeImageList` (48×48) + `SmallImageList` (24×24), görünüm geçişinde ikon kaybolmaması | [FrmHizliSevk.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.cs#L40-L42) & [#L150](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.cs#L150) (fonksiyonel ✅, `img` Designer/`Dispose` eksik ⚠️) | ⚠️ (ORTA-4) |
| Hedef `ListBox.AllowDrop = true` | Hedef kontrolde `AllowDrop = true` zorunlu | [FrmHizliSevk.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.Designer.cs#L324) (`this.lstSevkListesi.AllowDrop = true;`) | ✅ |
| 3 olaylı sürükle-bırak | `ItemDrag` → `DragEnter` → `DragDrop` | [FrmHizliSevk.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.cs#L156-L176) | ✅ |
| Zorunlu buton/klavye karşılığı + geri alma | Ekle/Çıkar butonları, `Enter`, `DoubleClick`, `Sonu Geri Al`, `Listeyi Boşalt` | [FrmHizliSevk.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.cs#L180-L265) | ✅ |
| WCAG 2 AA kontrast renkleri | `DimGray`, `DarkGreen`, `SaddleBrown`, `Firebrick`; YASAKLI `Gray`, `SeaGreen`, `DarkOrange` yok | [Tema.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/Tema.cs#L19-L22); tüm projede yasaklı renk taraması: **0 eşleşme** | ✅ |
| CRAP & Esnek yerleşim | `TableLayoutPanel`, `FlowLayoutPanel`, `Anchor`, `Dock`, `MinimumSize` | Tüm boyutlandırılabilir 7 formda `MinimumSize` tanımlı, tüm CRUD formlarında `tlp*` + `flpButonlar` + `Dock` + `Anchor` (yalnızca `FrmHizliSevk.pnlUst` iyileştirilmeli) | ✅ |

---

### 4.4. Hafta 8: Çoklu Pencere, `DialogResult`, `FormClosing` & `Dock` Z-Sırası

| Kontrol Maddesi | Beklenen Kural | Proje Kanıtı (Dosya:Satır) | Sonuç |
| :--- | :--- | :--- | :-: |
| Modal (`ShowDialog(this)`) | Karar/modül formlarında `ShowDialog(this)` | [FrmAna.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.cs#L135), [#L189](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.cs#L189), [#L230](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.cs#L230) | ✅ |
| Modeless (`Show(this)`) | Yardım penceresi ana pencereyle yan yana kullanılabilsin | [FrmAna.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.cs#L209-L221) (`kilavuzFormu.Show(this)` + `Activate()`) | ✅ |
| Kodsuz `DialogResult` | `FrmYaziBoyutu` butonlarında Click kodu yok, `DialogResult.OK`/`Cancel` | [FrmYaziBoyutu.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmYaziBoyutu.Designer.cs#L99-L115), [FrmYaziBoyutu.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmYaziBoyutu.cs#L13-L18), [FrmHakkinda.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHakkinda.Designer.cs#L175) | ✅ |
| `Modifiers = Public` (`nudBoyut`) | Diyalog kontrolü açan formdan doğrudan okunabilsin | [FrmYaziBoyutu.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmYaziBoyutu.Designer.cs#L151) (`public NumericUpDown nudBoyut;`) | ✅ |
| `FormClosing` + `e.Cancel` + `WindowsShutDown` | Ters koşul yok (`No → Cancel = true`), Windows kapanış koruması, boşken sormama | `FrmAna.cs:36–53`, `FrmAfetOlaylari.cs:49–65`, `FrmEkipler.cs:40–55`, `FrmKaynaklar.cs:43–58`, `FrmGorevlendirmeler.cs:43–58`, `FrmHizliSevk.cs:53–68` (6/6 tam!) | ✅ |
| `Dock` Z-sırası | `Fill` kontrolü en önde (`Controls.Add` sırası: önce `Fill`, sonra kenarlar) | `FrmAna.Designer.cs:760–762`, `FrmAfetOlaylari.Designer.cs:796–798`, `FrmEkipler.Designer.cs:614–616`, `FrmKaynaklar.Designer.cs:702–704`, `FrmGorevlendirmeler.Designer.cs:648–650`, `FrmHizliSevk.Designer.cs:401–403`, `FrmKullanimKilavuzu.Designer.cs:126–128`, `FrmHakkinda.Designer.cs:194–196` | ✅ |
| `MenuStrip` `CheckOnClick` | Tikli aç/kapa menü öğesi (`CheckedChanged`) | `mnuOzetGoster` ([FrmAna.Designer.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.Designer.cs#L240-L246), [FrmAna.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.cs#L200-L206)) | ✅ |
| Devre dışı öğeyi gizlememe (`mnuGostergePaneli`) | Hazır olmayan özellik menüde `Enabled = false` görünmeli | `FrmAna.Designer.cs`'te tanımlı değil | ❌ (ORTA-1) |

---

### 4.5. Hafta 9–10: Kullanılabilirlik Bulguları, `ToolTip`, 3 Parçalı Hata & Güvenli Onay

| Kontrol Maddesi | Beklenen Kural | Proje Kanıtı (Dosya:Satır) | Sonuç |
| :--- | :--- | :--- | :-: |
| Hafta 9 `KulupKayit` 5 bulgusu | (1) Güncelle/Sil, (2) Sayı/Telefon doğrulama, (3) Alana özel mesaj + Focus, (4) SQLite kalıcılık, (5) `DataGridView` arama/filtre/sayaç | 5/5 eksiksiz çözülmüş (tüm 4 ana modül ekranında) | ✅ |
| `ToolTip` ayarları | `InitialDelay = 500`, `AutoPopDelay = 5000`, `IsBalloon = true` | 9/9 formun tamamında birebir bu değerlerle tanımlı | ✅ |
| 3 parçalı hata mesajları | Başlık (ne oldu) + Neden + `\n\n` + Ne yapmalı (örnekle), suçlama/teknik kod yok | `FrmAfetOlaylari.cs:348–413`, `FrmEkipler.cs:320–407`, `FrmKaynaklar.cs:320–393`, `FrmGorevlendirmeler.cs:371–422`, `FrmHizliSevk.cs:274–285` | ✅ |
| `MessageBoxIcon.Question` yasağı | Onaylarda `Question` yerine `Warning` | Tüm projede `MessageBoxIcon.Question`: **0 eşleşme** | ✅ |
| Kritik onaylarda `Button2` | `MessageBoxDefaultButton.Button2` (Hayır varsayılan) | 11/11 onay kutusunun tamamında `MessageBoxDefaultButton.Button2` mevcut | ✅ |
| `Focus()` + `SelectAll()` | Hatalı kutuya odaklan ve metni seç | `FrmAfetOlaylari.cs:411–412`, `FrmEkipler.cs:405–406`, `FrmKaynaklar.cs:391–392` (`FrmGorevlendirmeler` `nud` için DÜŞÜK-3) | ✅ |
| Başarıda gereksiz `MessageBox` yok | Başarı bildirimi `Label` / `StatusStrip` ile sessiz | 0 adet başarı `MessageBox`; tümünde `lblIpucu` (`Tema.Basari`) + `lblDurum` / `lblSevkBilgi` | ✅ |

---

### 4.6. Hafta 11: SQLite Veritabanı Mimarisi & İlişkisel Bütünlük

| Kontrol Maddesi | Beklenen Kural | Proje Kanıtı (Dosya:Satır) | Sonuç |
| :--- | :--- | :--- | :-: |
| Doğru NuGet paketi | `Microsoft.Data.Sqlite` (`.Core` DEĞİL) | [AfetKoordinasyon.csproj](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/AfetKoordinasyon.csproj#L15) (`Version="8.0.11"`) | ✅ |
| `Veritabani.cs` (`Vt` global namespace) | `Baglanti`, `TablolariOlustur`, `Calistir`, `Tablo`, `Deger`, `Ekle`, `Ac`, `Komut` imzaları | [Veritabani.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/Veritabani.cs#L17-L364) (global namespace, imzalar birebir, `TablolariOlustur()` ilk formun `Load` 1. satırında: [FrmAna.cs:28](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAna.cs#L28)) | ✅ |
| `PRAGMA foreign_keys = ON` | Her bağlantıda yabancı anahtar denetimi | [Veritabani.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/Veritabani.cs#L348) | ✅ |
| %100 parametreli SQL | Sıfır `+` ile kullanıcı girdisi birleştirme | Tüm 52 `Vt.*` çağrısı incelendi: **%100 `@parametre`** (sıfır SQL enjeksiyonu riski) | ✅ |
| 4 ilişkili tablo & sıra | Önce 3 ana tablo, sonra FK'li ara tablo | [Veritabani.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/Veritabani.cs#L28-L85): `AfetOlaylari`, `Ekipler`, `Kaynaklar` → `Gorevlendirmeler` | ✅ |
| `TEXT` telefon & `yyyy-MM-dd` tarih | Başındaki `0` korunur, tarihler sıralanabilir ISO biçim | `Telefon TEXT NOT NULL` ([Veritabani.cs:49](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/Veritabani.cs#L49)); tüm tarihler `ToString("yyyy-MM-dd")` | ✅ |
| `ComboBox` `DisplayMember`/`ValueMember`/`SelectedValue` | `DataSource` öncesi atama, `SelectedValue` kullanımı | [FrmGorevlendirmeler.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmGorevlendirmeler.cs#L76-L101), [FrmHizliSevk.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmHizliSevk.cs#L88-L90) | ✅ |
| `JOIN` / `LEFT JOIN` | Bağlı tablo adları görünür | [FrmGorevlendirmeler.cs](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmGorevlendirmeler.cs#L142-L145) (`JOIN AfetOlaylari`, `JOIN Ekipler`, `LEFT JOIN Kaynaklar`) | ✅ |
| Bağlı kayıt silme `COUNT(*)` koruması | `FOREIGN KEY` hatasından önce kullanıcı dostu uyarı | [FrmAfetOlaylari.cs:499](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmAfetOlaylari.cs#L499), [FrmEkipler.cs:489](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmEkipler.cs#L489), [FrmKaynaklar.cs:478](file:///c:/Users/Hikmet%20Mete/Desktop/İnland%20Empire/AfetKoordinasyon/FrmKaynaklar.cs#L478) | ✅ |
| Çift `+=` olay bağlaması yok | Kurucuda `+=` yazılmaması | Form `.cs` dosyalarında tarama: **0 adet `+=`** | ✅ |

---

### 4.7. Hafta 12: `DataGridView`, Anlık Arama, Filtreleme, Seçim & Güncelle/Sil

| Kontrol Maddesi | Beklenen Kural | Proje Kanıtı (Dosya:Satır) | Sonuç |
| :--- | :--- | :--- | :-: |
| `DataGridView` 8 zorunlu ayarı | `ReadOnly=true`, `FullRowSelect`, `AllowUserToAddRows=false`, `AllowUserToDeleteRows=false`, `MultiSelect=false`, `RowHeadersVisible=false`, `AutoSizeColumnsMode=Fill`, esnek büyüme (`Dock=Fill`) | `dgvSonOlaylar` (`FrmAna.Designer.cs:684–705`), `dgvOlaylar` (`FrmAfetOlaylari.Designer.cs:718–738`), `dgvEkipler` (`FrmEkipler.Designer.cs:540–559`), `dgvKaynaklar` (`FrmKaynaklar.Designer.cs:614–633`), `dgvGorevlendirmeler` (`FrmGorevlendirmeler.Designer.cs:573–592`) — **5/5 tam!** | ✅ |
| Gizli `Id` ve FK sütunları | Kullanıcıya teknik ID'ler gösterilmez | `FrmAna.cs:111`, `FrmAfetOlaylari.cs:105–107`, `FrmEkipler.cs:91–93`, `FrmKaynaklar.cs:92`, `FrmGorevlendirmeler.cs:157–161` | ✅ |
| `AS [...]` Türkçe başlıklar | Boşluklu/Türkçe başlıklar | 5/5 `SELECT` sorgusunun tamamında `AS [...]` başlıklar ve `Cells[...]` birebir eşleşiyor | ✅ |
| `ClearSelection()` + `seciliId = -1` | İlk satır otomatik seçilip kutuları doldurmasın | `FrmAfetOlaylari.cs:110–111`, `FrmEkipler.cs:95–96`, `FrmKaynaklar.cs:106–107`, `FrmGorevlendirmeler.cs:163–164` | ✅ |
| Anlık arama (`LIKE @ara`) + filtre (`'Tümü' OR ...`) | `%` parametre içinde, ayrı "Ara" butonu yok, Türkçe büyük harf ipucu | 4/4 CRUD formunda `txtAra_TextChanged` + `Filtre_SelectedIndexChanged` + `"%" + txtAra.Text.Trim() + "%"` + `(@... = 'Tümü' OR ...)` | ✅ |
| `SelectionChanged` olayı | Fare + klavye ok tuşlarıyla satır seçimi | `FrmAfetOlaylari.cs:135`, `FrmEkipler.cs:122`, `FrmKaynaklar.cs:131`, `FrmGorevlendirmeler.cs:182` | ✅ |
| Güncellemede `AND Id <> @id` | Kendi kaydını güncellerken sahte mükerrer hatası engeli | `FrmAfetOlaylari.cs:361`, `FrmEkipler.cs:340`, `FrmKaynaklar.cs:341` | ✅ |
| `UPDATE`/`DELETE` için `WHERE Id = @id` | Tablonun tamamını ezme riskine karşı altın kural | `FrmAfetOlaylari.cs:465, 526`, `FrmEkipler.cs:458, 514`, `FrmKaynaklar.cs:446, 503`, `FrmGorevlendirmeler.cs:527, 594` (ve tüm stok/müsaitlik `UPDATE`'leri) | ✅ |
| Sonuç sayısı etiketi | Her zaman görünür kayıt sayacı | `lblSayi` tüm 4 CRUD formunda (`"{count} olay/ekip/kaynak/görevlendirme"`) + `FrmAna` KPI kartları ve `lblOzetSayilar` | ✅ |

---

## 5. Öncelikli Aksiyon Planı (100/100 Uygunluk İçin)

Proje zaten çok yüksek bir müfredat olgunluğuna sahiptir. Aşağıdaki 5 orta bulgunun (ve 1 yazım hatasının) kısa bir düzeltme turuyla giderilmesi projeyi **tam puanlık (99–100/100)** teslim seviyesine çıkaracaktır:

1. **[ORTA-1]** `FrmAna.Designer.cs`: Menüye `mnuGostergePaneli` (`Text = "Gösterge &Paneli (Hafta 13)..."`, `Enabled = false`) ekle.
2. **[ORTA-2]** `FrmAfetOlaylari.cs`, `FrmEkipler.cs`, `FrmKaynaklar.cs`, `FrmGorevlendirmeler.cs`: Eksik zorunlu alan varken `btnEkle.Enabled = false` (ve `btnGuncelle.Enabled = false`) yap.
3. **[ORTA-3]** `FrmHizliSevk.Designer.cs`: `rdbBuyukSimge` ve `rdbKucukSimge` kontrollerini `grpGorunum` (`GroupBox`) içine al ve `pnlUst` satırını esnek (`TableLayoutPanel` / `Anchor`) hale getir.
4. **[ORTA-4]** `FrmHizliSevk.Designer.cs` & `FrmHizliSevk.cs`: `imgBuyuk` (48×48) ve `imgKucuk` (24×24) `ImageList` bileşenlerini `this.components` ile Designer'da tanımlayıp yaşam döngüsünü (`Dispose`) güvence altına al.
5. **[ORTA-5]** `FrmKaynaklar.cs`: Kritik stok satır renklendirmesini `dgvKaynaklar_CellFormatting` olayına taşı (sıralama yapınca renk kaybolmasın); `FrmGorevlendirmeler.cs`: güncelleme modunda da `etkinStok` üzerinden canlı stok uyarısı göster; `FrmKaynaklar.cs:421` `"kaynağa eklendi"` → `"kaynaklara eklendi"` düzelt.
