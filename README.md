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
│   ├── Form1.cs / Form1.Designer.cs  -> Bağlantı ekranı (BAĞLAN butonu)
│   ├── Form_Main.cs / .Designer.cs   -> 5 sekmeli ana otomasyon ekranı
│   └── Properties/AssemblyInfo.cs
├── SQL/
│   ├── MarketDB.sql                  -> Veri tabanı + 5 tablo + örnek veri + stored procedure'ler
│   └── migrations/
│       └── 001_reports.sql           -> Mevcut veritabanına rapor procedure'lerini ekler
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

> Daha önce kurulmuş bir `MarketDB` veritabanınız varsa ve tabloları sıfırlamak istemiyorsanız, yeni stored procedure'leri `SQL/migrations/` klasöründeki dosyaları sırayla çalıştırarak ekleyebilirsiniz:
> ```bash
> sqlcmd -S . -E -d MarketDB -f 65001 -b -i SQL\migrations\001_reports.sql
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
3. Açılan ilk formda **BAĞLAN** butonuna tıklayın.
4. Bağlantı başarılıysa `"1 saniye sonra yönlendirileceksiniz"` mesajı çıkar.
5. Mesajı kapattıktan 1 saniye sonra ana otomasyon ekranı açılır.

## 4. Ana Ekran (6 Sekme)

Her sekmede slaytlardaki mantıkla şu butonlar vardır:

| Buton | Görevi |
|---|---|
| **EKLE** | Formdaki bilgileri stored procedure ile veri tabanına ekler. |
| **LİSTELE** | `sp_new_select_...` procedure'ünü çalıştırıp kayıtları `DataGridView`'a getirir. |
| **GÜNCELLEME BAŞLAT** | DataGridView'da seçilen satırdaki bilgileri form bileşenlerine aktarır. |
| **GÜNCELLE** | Değiştirilen bilgileri stored procedure ile günceller. |
| **SİL** | Seçilen kaydı stored procedure ile siler. |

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

## 5. Slaytlardaki Adımlarla Eşleşme

| Slayttaki konu | Bu projedeki karşılığı |
|---|---|
| SQL veri tabanını C# form'a bağlama | `App.config` + `SqlConnection` |
| `App.config` içinde `ConnectionString` | `MarketDBConnectionString` |
| BAĞLAN butonu, `MessageBox`, `Thread.Sleep(1000)`, yönlendirme | `Form1.cs` |
| `Data Sources` / DataSet yerine doğrudan SQL bağlantısı | `SqlConnection`, `SqlCommand`, `SqlDataAdapter` |
| ComboBox'ları SQL'den doldurma (`ComboLoadData`) | `Form_Main.ComboLoadData()` |
| Stored procedure ile insert | `sp_new_insert_Table_...` |
| Stored procedure ile select + DataGridView | `sp_new_select_Table_...` |
| DataGridView'dan forma aktarma | `btn_..._start_update_Click` |
| Stored procedure ile update | `sp_new_update_Table_...` |
| Stored procedure ile delete | `sp_new_delete_Table_...` |
| Parametreli stored procedure ile raporlama | `sp_new_report_SalesSummary`, `sp_new_report_TopProducts`, `sp_new_report_CategorySales` |
| Rapor ekranında özet kartları + DataGridView | **Raporlar** sekmesi (`Form_Main.LoadReports`) |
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
