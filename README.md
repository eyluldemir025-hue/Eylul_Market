# Eylul_market (Eylül Market) — C# WinForms + SQL Server

**Proje adı:** `Eylul_market` · **Görünen uygulama adı:** Eylül Market · **Çıktı:** `Eylul_market.exe`

Bu proje, **VTYS Hafta 12-13 Otomasyon Geliştirme** slaytlarındaki adımlar izlenerek hazırlanmıştır.
Slaytlardaki örnek `YBS2B` veri tabanı yerine, aynı mantıkla **5 tablolu bir market otomasyonu** (`MarketDB`) oluşturulmuştur.

## 1. Proje Yapısı

```
deneme_otomasyon/
├── MarketAutomation.sln              -> Visual Studio çözüm dosyası (proje adı: Eylul_market)
├── MarketAutomation/
│   ├── MarketAutomation.csproj       -> Proje dosyası (AssemblyName: Eylul_market)
│   ├── App.config                    -> SQL bağlantı cümleciği
│   ├── Program.cs                    -> Uygulama giriş noktası
│   ├── Form1.cs / Form1.Designer.cs  -> Giriş ekranı (SİSTEME GİRİŞ butonu)
│   ├── Form_Main.cs / .Designer.cs   -> 5 sekmeli ana otomasyon ekranı
│   └── Properties/AssemblyInfo.cs
├── SQL/
│   ├── MarketDB.sql                  -> Veri tabanı + 5 tablo + örnek veri + stored procedure'ler
│   └── migrations/
│       ├── 001_reports.sql           -> Mevcut veritabanına rapor procedure'lerini ekler
│       └── 002_stock_alerts.sql      -> Mevcut veritabanına stok uyarı procedure'lerini ekler
├── docs/
│   └── proje-diyagrami.png           -> 5 tablo ve ilişkilerini gösteren veritabanı diyagramı
└── README.md
```

> **Not:** Projenin görünen adı ve çıktı dosyası `Eylul_market` / `Eylul_market.exe` şeklindedir.
> Visual Studio'da kaydetme sorunu yaşanmaması için kök klasör (`MarketAutomation/`) ve `.sln` dosya adı değiştirilmemiştir.

## 2. Veri Tabanı (5 Tablo)

| Tablo | Açıklama | İlişki |
|---|---|---|
| `Table_Categories` | Ürün kategorileri | - |
| `Table_Products` | Ürünler (fiyat, stok) | `category_id` -> `Table_Categories` |
| `Table_Customers` | Müşteriler | - |
| `Table_Employees` | Personel (maaş) | - |
| `Table_Sales` | Satışlar (adet, birim fiyat, tarih, toplam) | `product_id`, `customer_id`, `employee_id` |

`Table_Sales.sale_total` alanı **hesaplanmış (computed) sütundur**: `sale_quantity * sale_unit_price`.

### Veri Tabanı Diyagramı

![Eylül Market veri tabanı diyagramı](docs/proje-diyagrami.png)

Diyagram, 5 tabloyu ve aralarındaki foreign key ilişkilerini gösterir:

- `Table_Products.category_id` -> `Table_Categories.category_id`
- `Table_Sales.product_id` -> `Table_Products.product_id`
- `Table_Sales.customer_id` -> `Table_Customers.customer_id`
- `Table_Sales.employee_id` -> `Table_Employees.employee_id`

Diyagramı SSMS'de **Databases -> MarketDB -> Database Diagrams** altından da açabilirsiniz.

## 3. Kurulum Adımları (Slaytlardaki Sıra)

### Adım 1 - Veri tabanını oluştur
1. SQL Server Management Studio (SSMS) programını açın.
2. **New Query** ile `SQL/MarketDB.sql` dosyasının içeriğini açın.
3. **Execute (F5)** ile çalıştırın.

Script şunları yapar:
- `MarketDB` veri tabanını oluşturur.
- 5 tabloyu ve aralarındaki foreign key ilişkilerini kurar.
- Örnek kategori, ürün, müşteri, personel ve satış verilerini ekler.
- Her tablo için **insert / select / update / delete** stored procedure'lerini oluşturur (20 adet).
- **Raporlar** sekmesi için 3 adet satış raporu stored procedure'ü oluşturur.
- **Stok Uyarı** sekmesi için 3 adet stok procedure'ü oluşturur (özet, kritik liste, hızlı stok ekleme).

> Daha önce kurulmuş bir `MarketDB` veritabanınız varsa ve tabloları sıfırlamak istemiyorsanız, yeni stored procedure'leri `SQL/migrations/` klasöründeki dosyaları sırayla çalıştırarak ekleyebilirsiniz:
> ```bash
> sqlcmd -S . -E -d MarketDB -f 65001 -b -i SQL\migrations\001_reports.sql
> sqlcmd -S . -E -d MarketDB -f 65001 -b -i SQL\migrations\002_stock_alerts.sql
> ```

### Adım 2 - App.config bağlantı bilgisini kontrol et
`MarketAutomation/App.config` dosyasını açın:

```xml
<add name="MarketDBConnectionString"
     connectionString="Data Source=.;Initial Catalog=MarketDB;Integrated Security=True;TrustServerCertificate=True"
     providerName="System.Data.SqlClient" />
```

- **Data Source**: SSMS açılırken görünen *Server Name* bilgisidir.
  `.` ifadesi, bu bilgisayardaki varsayılan SQL Server örneğine bağlanır.
  SQL Server Express kullanıyorsanız `.\SQLEXPRESS` yazınız.
- **Initial Catalog**: Veri tabanının adıdır (`MarketDB`).

> Farklı bir SQL Server örneği kullanıyorsanız (ör. `DESKTOP-ABC\SQLEXPRESS`, `localhost`) sadece `Data Source` kısmını değiştirin.

### Adım 3 - Projeyi açın ve çalıştırın
1. `MarketAutomation.sln` dosyasına çift tıklayın (Solution Explorer'da proje `Eylul_market` olarak görünür).
2. Visual Studio'da **Start (F5)** butonuna basın.
3. Açılan ilk formda **SİSTEME GİRİŞ** butonuna tıklayın.
4. Bağlantı başarılıysa `"1 saniye sonra yönlendirileceksiniz"` mesajı çıkar.
5. Mesajı kapattıktan 1 saniye sonra ana otomasyon ekranı açılır.

## 4. Ana Ekran (7 Sekme)

Her sekmede slaytlardaki mantıkla şu butonlar vardır:

| Buton | Görevi |
|---|---|
| **EKLE** | Formdaki bilgileri stored procedure ile veri tabanına ekler. |
| **LİSTELE** | `sp_new_select_...` procedure'ünü çalıştırıp kayıtları `DataGridView`'a getirir. |
| **GÜNCELLEME BAŞLAT** | DataGridView'da seçilen satırdaki bilgileri form bileşenlerine aktarır. |
| **GÜNCELLE** | Değiştirilen bilgileri stored procedure ile günceller. |
| **SİL** | Seçilen kaydı stored procedure ile siler. |

> **Not:** Kategori, ürün, müşteri, personel ve satış tabloları ekran açıldığında boş gelir; kayıtlar yalnızca **LİSTELE** butonuna basıldığında listelenir.
> Tablo alanında önce "… listesini görmek için LİSTELE butonuna basınız." bilgisi görünür.
> Kayıt ekleme, güncelleme veya silme işleminden sonra ilgili tablo otomatik olarak yenilenir.
> Ürün kategorisi ve satış comboları (ürün, müşteri, personel) açılışta ve her liste yenilemesinde boş gelir; kullanıcı seçim yapmadan kayıt ekleyemez. Raporlar sekmesindeki kategori filtresi varsayılan olarak "Tüm Kategoriler" seçili gelir.

### Çıkış Yap
Ana ekranın sağ üstündeki **ÇIKIŞ YAP** butonu oturumu kapatır: onay verdikten sonra ana ekran kapanır ve giriş ekranına (SİSTEME GİRİŞ) dönülür.
Uygulamayı tamamen kapatmak için giriş ekranı kapatılır (veya ana ekran X ile kapatılır).

### Sekmeler
- **Kategoriler**: Kategori adı ile CRUD.
- **Ürünler**: Ürün adı, kategori (ComboBox), fiyat ve stok.
- **Müşteriler**: Ad, soyad, telefon (MaskedTextBox: `(999) 999 99 99`), e-posta.
- **Personel**: Ad, soyad, telefon, maaş.
- **Satışlar**: Ürün, müşteri ve personel ComboBox'ları; adet, birim fiyat ve tarih.
  - Ürün seçildiğinde birim fiyat otomatik dolar.
  - Satış eklenince ürün stoğu otomatik düşer.
  - Satış silinince / güncellenince stok otomatik geri iade edilir.
- **Raporlar**: Tarih aralığı ve kategori filtresiyle satış raporları.
  - **RAPORU GETİR**: Seçilen tarih aralığı ve kategoriye göre raporu yeniler (varsayılan: son 1 ay, tüm kategoriler).
  - Özet kartları: **toplam satış adedi**, **satılan ürün adedi**, **toplam ciro** ve **ortalama satış tutarı**.
  - Sol tablo: en çok satan ilk 5 ürün (`sp_new_report_TopProducts`).
  - Sağ tablo: kategori bazında satış özeti (`sp_new_report_CategorySales`).
  - Kategori ComboBox'ı SQL'den doldurulur; ilk seçenek "Tüm Kategoriler"dir.
  - **FİLTRELERİ SIFIRLA**: Tarih aralığını son 1 aya döndürür, kategoriyi "Tüm Kategoriler" yapar.
  - Kategori, ürün veya satış kayıtları değiştiğinde raporlar otomatik yenilenir.
- **Stok Uyarı**: Kritik stok seviyesinin altına düşen ürünler ve hızlı stok girişi.
  - **Kritik Stok Eşiği**: `NumericUpDown` (varsayılan **50**); değer değiştiğinde liste kendiliğinden yenilenir.
  - **LİSTEYİ YENİLE**: Eşik değerine göre kritik stok listesini SQL'den yeniler (`sp_new_report_LowStock`).
  - Özet kartları: **tükenen ürün sayısı**, **kritik stoklu ürün sayısı** ve **toplam stok değeri** (`sp_new_report_StockSummary`).
  - Tabloda ürün, kategori, stok, fiyat ve durum (`Tükendi` / `Kritik`) kolonları yer alır.
  - **Hızlı Stok Ekle**: Listeden seçilen ürüne girilen adet kadar stok ekler (`sp_new_add_stock_Table_Products`).
    Stok eklendikten sonra ürün listesi, raporlar ve stok uyarı ekranı otomatik yenilenir.
  - Satış yapıldığında stok düştüğü için bu sekme her zaman güncel kritik stok durumunu gösterir.

### Tema (Pudra Pembesi - Beyaz - Turkuaz)

Projenin arayüz teması **pudra pembesi, beyaz ve turkuaz** renklerinden oluşur:

| Kullanım | Renk | Kodu |
|---|---|---|
| Sayfa ve tablo arka planı | Beyaz | `#FFFFFF` |
| Ana butonlar (EKLE, RAPORU GETİR, SİSTEME GİRİŞ ...) | Turkuaz | `#14A9B8` |
| LİSTELE / YENİLE butonları, tablo başlıkları | Koyu turkuaz | `#0B7F8C` |
| GÜNCELLEME BAŞLAT / FİLTRELERİ SIFIRLA | Pudra pembesi (koyu) | `#D96C8E` |
| GÜNCELLE | Pudra pembesi | `#E58FAE` |
| SİL | Koyu gül | `#B03A63` |
| Özet kart arka planları | Açık turkuaz / açık pudra | `#E0F7F8` / `#FDEBF2` |
| Tabloda seçili satır | Pudra pembesi zemin + koyu gül yazı | `#F7D6E0` / `#C2416E` |
| Giriş ekranı arka planı | Çok açık pudra | `#FDF3F6` |

- Tablolarda başlıklar koyu turkuaz zemin + beyaz yazı, satırlar beyaz, seçili
  satır pudra pembesidir (`Form_Main.ApplyTheme`).
- Giriş ekranındaki açıklama "Sisteme giriş yapmak için aşağıdaki butona
  tıklayınız.", buton ise **SİSTEME GİRİŞ**'tir.

## 5. Slaytlardaki Adımlarla Eşleşme

| Slayttaki konu | Bu projedeki karşılığı |
|---|---|
| SQL veri tabanını C# form'a bağlama | `App.config` + `SqlConnection` |
| `App.config` içinde `ConnectionString` | `MarketDBConnectionString` |
| SİSTEME GİRİŞ butonu, `MessageBox`, `Thread.Sleep(1000)`, yönlendirme | `Form1.cs` |
| `Data Sources` / DataSet yerine doğrudan SQL bağlantısı | `SqlConnection`, `SqlCommand`, `SqlDataAdapter` |
| ComboBox'ları SQL'den doldurma (`ComboLoadData`) | `Form_Main.ComboLoadData()` |
| Stored procedure ile insert | `sp_new_insert_Table_...` |
| Stored procedure ile select + DataGridView | `sp_new_select_Table_...` |
| DataGridView'dan forma aktarma | `btn_..._start_update_Click` |
| Stored procedure ile update | `sp_new_update_Table_...` |
| Stored procedure ile delete | `sp_new_delete_Table_...` |
| Parametreli stored procedure ile raporlama | `sp_new_report_SalesSummary`, `sp_new_report_TopProducts`, `sp_new_report_CategorySales` |
| Rapor ekranında özet kartları + DataGridView | **Raporlar** sekmesi (`Form_Main.LoadReports`) |
| Kritik stok uyarısı + hızlı stok girişi | **Stok Uyarı** sekmesi (`Form_Main.LoadLowStock`) |
| Parametreli stored procedure ile stok sorgulama | `sp_new_report_StockSummary`, `sp_new_report_LowStock`, `sp_new_add_stock_Table_Products` |
| `try-catch` ve `using` blokları | Tüm veri tabanı işlemlerinde kullanıldı |

> **Not:** Slaytlarda `System.Configuration.ConfigurationManager` NuGet paketi ve `System.Management` referansı ekleniyor.
> Bu proje **.NET Framework 4.7.2** hedeflediği için `System.Configuration` referansı doğrudan projeye eklenmiştir; ekstra NuGet paketi gerekmez.
> Projeyi daha yeni bir .NET sürümüne taşırsanız `ConfigurationManager` için NuGet paketini eklemeniz gerekir.

## 6. Kullanım İpucu

- Güncelleme yapmak için önce **LİSTELE** ile kayıtları getirin.
- DataGridView'da satırın en solundaki boş alana tıklayarak tüm satırı seçin.
- **GÜNCELLEME BAŞLAT** ile bilgiler forma gelsin.
- Değişikliği yapıp **GÜNCELLE** butonuna basın.
- Silmek için satırı seçip **SİL** butonuna basın.
