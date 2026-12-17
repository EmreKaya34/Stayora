# Stayora

Milano için geliştirilmiş, yapay zekâ destekli konaklama ve rezervasyon platformu. Ziyaretçiler evleri filtreleyip rezervasyon talebi gönderir; yönetici konaklamaları, rezervasyonları, müşterileri ve yorumları tek panelden yönetir.

M&Y Akademi 12. Dönem Bootcamp, 3. proje çalışmasıdır.

![Ana sayfa](MYAcademy_AirbnbProject/docs/screenshots/01-ana-sayfa.png)

## İçindekiler

- [Özellikler](#özellikler)
- [Teknolojiler](#teknolojiler)
- [Kurulum](#kurulum)
- [Mimari](#mimari)
- [Veri modeli](#veri-modeli)
- [Rezervasyon kuralları](#rezervasyon-kuralları)
- [Yapay zekâ](#yapay-zekâ)
- [Çoklu dil desteği](#çoklu-dil-desteği)
- [Ekran görüntüleri](#ekran-görüntüleri)

## Özellikler

**Ziyaretçi arayüzü**

- Popüler bölgeler, kategoriler, öne çıkan konaklamalar ve misafir yorumlarının yer aldığı ana sayfa
- Bölge, kategori, fiyat, kapasite, tarih, puan ve olanak filtreleri; fiyat, puan, yorum sayısı ve eklenme tarihine göre sıralama
- Filtrelenen evleri fiyat etiketleriyle gösteren harita
- Galeri, müsaitlik takvimi, tarih bazlı ücret hesabı, yorumlar ve benzer konaklamaları içeren detay sayfası
- Üyelik gerektirmeyen rezervasyon talebi

**Yönetim paneli**

- 10 dinamik istatistik ile gelir, doluluk, bölge ve puan grafiklerinden oluşan dashboard
- Konaklama, kategori, bölge ve olanak yönetimi; aktif/pasif, yayın, vitrin ve öne çıkarma
- Rezervasyon listesi, aylık takvim, zaman çizelgesi ve önümüzdeki 7 günün girişleri
- Filtrelenen rezervasyonları Excel dosyası olarak indirme
- Rezervasyon sayısı, toplam harcama, son konaklama ve otomatik VIP segmentiyle müşteri yönetimi
- Yorum onaylama ve gizleme, puan dağılımı, olumlu oran ve son 30 gün istatistikleri

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Uygulama | ASP.NET Core MVC (.NET 9) |
| Veritabanı | MongoDB, MongoDB.Driver 3.12 |
| Nesne eşleme | AutoMapper 13 |
| Yapay zekâ | Google Gemini API |
| Çoklu dil | ASP.NET Core Localization, `.resx` |
| Kimlik doğrulama | Cookie Authentication |
| Excel | ClosedXML |
| Harita | Leaflet, OpenStreetMap |

## Kurulum

**Gerekenler:** [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) ve `localhost:27017` adresinde çalışan bir [MongoDB](https://www.mongodb.com/try/download/community).

1. Repoyu indirin ve proje klasörüne girin:

   ```bash
   git clone https://github.com/EmreKaya34/Stayora.git
   cd Stayora/MYAcademy_AirbnbProject
   ```

2. Yapay zekâ özellikleri için [Google AI Studio](https://aistudio.google.com) üzerinden ücretsiz bir API anahtarı alıp User Secrets'a ekleyin:

   ```bash
   dotnet user-secrets set "Gemini:ApiKey" "API_ANAHTARINIZ"
   ```

   Bu adım isteğe bağlıdır. Anahtar yoksa yalnızca yapay zekâ bölümleri uyarı gösterir, diğer her şey çalışır.

3. Uygulamayı başlatın:

   ```bash
   dotnet run --launch-profile https
   ```

4. Tarayıcıda açın:

   | Sayfa | Adres |
   |---|---|
   | Ziyaretçi sitesi | https://localhost:7289 |
   | Yönetim paneli | https://localhost:7289/Auth/Login |

Veritabanı boşsa ilk açılışta örnek kayıtlar, çevirileri ve index'ler kendiliğinden oluşur. Ayrıca veri yüklemek gerekmez.

**Demo yönetici hesabı:** kullanıcı adı `admin`, şifre `Admin123!`. Bu hesap yalnızca yerel deneme içindir.

Farklı bir MongoDB adresi kullanacaksanız `appsettings.json` içindeki `MongoDbSettings` bölümünü değiştirin.

## Mimari

Katmanlar tek projede, sorumluluklarına göre ayrılmıştır:

```
Controllers      İstekleri karşılar, servisleri çağırır
Services         Abstract (arayüzler) ve Concrete (iş kuralları, MongoDB sorguları)
Entities         MongoDB belgeleri ve durum sabitleri
Dtos             Sayfa ve form modelleri, doğrulama kuralları
Mapping          AutoMapper profili
Data             Örnek veri, içerik çevirileri, index oluşturma
Helpers          Dil, biçim ve segment yardımcıları
Resources        tr / en / it çeviri dosyaları
ViewComponents   Panel düzeni ve yorum bileşenleri
Views            Razor sayfaları
```

- Servisler arayüzleri üzerinden dependency injection ile kullanılır, sorgular asenkrondur.
- Yönetim controller'ları `[Authorize]` ile korunur. Form gönderimlerinde antiforgery doğrulaması vardır. Art arda 5 hatalı girişte hesap 5 dakika kilitlenir.
- Hatalar ve bulunamayan adresler üç dilli bir hata sayfasına yönlendirilir.

## Veri modeli

| Koleksiyon | Örnek kayıt | İçerik |
|---|---:|---|
| `Categories` | 6 | Konaklama türleri |
| `Districts` | 8 | Milano semtleri |
| `Amenities` | 12 | Olanaklar |
| `Houses` | 25 | Konaklamalar |
| `AppUsers` | 30 | Müşteri kayıtları |
| `Reservations` | 50 | Rezervasyonlar |
| `Reviews` | 60 | Değerlendirmeler |
| `Admins` | 1 | Yönetici hesabı |

```mermaid
erDiagram
    Categories ||--o{ Houses : "CategoryId"
    Districts ||--o{ Houses : "DistrictId"
    Amenities }o--o{ Houses : "AmenityIds"
    Houses ||--o{ Reservations : "HouseId"
    AppUsers ||--o{ Reservations : "AppUserId"
    Houses ||--o{ Reviews : "HouseId"
    AppUsers ||--o{ Reviews : "AppUserId"
```

Listelerde kimlik numarası yerine ilişkili kaydın adı gösterilir. İlişkili kayıt silinmişse sayfa hata vermez, "Silinmiş konaklama" gibi bir karşılık yazar. Kullanımda olan kategori, bölge, olanak, konaklama ve müşteriler silinemez.

**Performans:** Durum sayıları, puan dağılımı ve aylık gelir MongoDB Aggregation ile hesaplanır. Çakışma kontrolü, müşteri geçmişi ve yayındaki ev sorguları için index'ler uygulama açılışında oluşturulur.

## Rezervasyon kuralları

- Çıkış tarihi girişten sonra olmalıdır. Geçmiş tarihe yeni rezervasyon açılamaz, bir rezervasyon en fazla 30 gece sürer.
- Kişi sayısı konaklamanın kapasitesini aşamaz.
- Aynı konaklamada tarihleri çakışan ikinci bir rezervasyon oluşturulamaz.
- Toplam tutar sunucuda, gece sayısı ile gecelik fiyat çarpılarak hesaplanır.
- Rezervasyon anındaki gecelik fiyat saklanır; konaklamanın fiyatı değişse de eski kayıt etkilenmez.
- İptal edilen rezervasyonlar doluluğa dahil edilmez ve tarihleri yeniden açılır. Ödenmiş bir rezervasyon iptal edilirse ödeme "İade edildi" olur.
- Durumlar: Beklemede, Onaylandı, Tamamlandı, İptal. Çıkış tarihi geçen onaylı rezervasyonlar otomatik olarak tamamlanır; onaylanmadan girişi geçen talepler iptal edilir.

## Yapay zekâ

İki senaryo Google Gemini API ile çalışır.

**Konaklama asistanı:** Ziyaretçi ne aradığını kendi cümleleriyle yazar. Model cümleden semt, bütçe, kişi sayısı, tarih ve olanakları çıkarır. Sunucu bu ölçütlerle MongoDB'deki yayında ve müsait evleri süzer; model de bu adaylar arasından en uygun olanları gerekçesiyle seçer. Böylece yalnızca gerçekten var olan evler önerilir.

**Yorum analizi:** Yönetici, misafir yorumlarının genel özetini, duygu dağılımını, öne çıkan şikâyetleri, güçlü yönleri ve iyileştirme önerilerini tek tıkla alır. Sonuç 30 dakika önbellekte tutulur.

- API çağrıları `IAiService` arkasındaki tek bir serviste toplanır. Model ve zaman aşımı `appsettings.json` içindeki `Gemini` bölümünden değişir.
- API anahtarı repoda bulunmaz, User Secrets'tan okunur.
- Yorum analizinde müşteri adı, e-posta ve telefon modele gönderilmez.
- Servis yanıt vermezse kullanıcı bir uyarı görür, uygulamanın geri kalanı çalışmaya devam eder.

## Çoklu dil desteği

Arayüz ve yönetim paneli Türkçe, İngilizce ve İtalyanca kullanılabilir. Dil üst menüden değişir, seçim çerezde saklandığı için sayfalar arasında korunur.

- Menü, buton, form, filtre, doğrulama ve bildirim metinleri `Resources/SharedResource.{tr,en,it}.resx` dosyalarındadır.
- Konaklama, kategori, bölge açıklaması ve olanak metinlerinin İngilizce ve İtalyanca karşılıkları MongoDB'de tutulur ve yönetim formlarından düzenlenir. Çevirisi boş bırakılan alanda Türkçe metin gösterilir.
- Tarih, sayı ve yüzde biçimleri seçili dile göre değişir.
- Yapay zekâ yanıtları da seçili dilde gelir.
- Misafir yorumları yazıldıkları dilde kalır.

## Ekran görüntüleri

### Ziyaretçi arayüzü

| Öne çıkan konaklamalar | Listeleme ve filtreler |
|---|---|
| ![Öne çıkan konaklamalar](MYAcademy_AirbnbProject/docs/screenshots/02-bolgeler-ve-one-cikanlar.png) | ![Listeleme ve filtreler](MYAcademy_AirbnbProject/docs/screenshots/03-listeleme-filtreler.png) |

| Harita | Konaklama detayı |
|---|---|
| ![Harita](MYAcademy_AirbnbProject/docs/screenshots/04-listeleme-harita.png) | ![Konaklama detayı](MYAcademy_AirbnbProject/docs/screenshots/05-konaklama-detay.png) |

| Konaklama asistanı | İtalyanca arayüz |
|---|---|
| ![Konaklama asistanı](MYAcademy_AirbnbProject/docs/screenshots/06-ai-konaklama-asistani.png) | ![İtalyanca arayüz](MYAcademy_AirbnbProject/docs/screenshots/17-italyanca-ana-sayfa.png) |

**Mobil görünüm**

<img src="MYAcademy_AirbnbProject/docs/screenshots/07-mobil-gorunum.png" alt="Mobil görünüm" width="280">

### Yönetim paneli

| Giriş | Dashboard |
|---|---|
| ![Giriş](MYAcademy_AirbnbProject/docs/screenshots/08-admin-giris.png) | ![Dashboard](MYAcademy_AirbnbProject/docs/screenshots/09-dashboard.png) |

| Rezervasyon listesi | Takvim |
|---|---|
| ![Rezervasyon listesi](MYAcademy_AirbnbProject/docs/screenshots/10-rezervasyon-listesi.png) | ![Takvim](MYAcademy_AirbnbProject/docs/screenshots/11-takvim.png) |

| Konaklama yönetimi | Bölge yönetimi |
|---|---|
| ![Konaklama yönetimi](MYAcademy_AirbnbProject/docs/screenshots/12-konaklama-yonetimi.png) | ![Bölge yönetimi](MYAcademy_AirbnbProject/docs/screenshots/13-bolge-yonetimi.png) |

| Müşteriler | Yorum analizi |
|---|---|
| ![Müşteriler](MYAcademy_AirbnbProject/docs/screenshots/14-musteriler.png) | ![Yorum analizi](MYAcademy_AirbnbProject/docs/screenshots/15-ai-yorum-analizi.png) |

| İngilizce dashboard |
|---|
| ![İngilizce dashboard](MYAcademy_AirbnbProject/docs/screenshots/16-ingilizce-dashboard.png) |
