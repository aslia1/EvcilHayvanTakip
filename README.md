# 🐾 Evcil Hayvan Takip Otomasyonu

**Kayıtlar düzenli, süreç net.**

Evcil Hayvan Takip Otomasyonu; sahip, evcil hayvan ve randevu kayıtlarını tek bir masaüstü panelinde toplamak amacıyla geliştirilmiş bir otomasyon uygulamasıdır. Yönetim Bilişim Sistemleri (YBS) kapsamında veritabanı tasarımı ve masaüstü uygulama entegrasyonu pratiklerini bir araya getirir[cite: 1, 3, 4, 5, 6, 7, 8].

## 🎯 Projenin Amacı

Evcil hayvan sahiplerini, hayvanların tür, kilo ve randevu durumu bilgilerini dağınık notlar yerine ilişkisel bir yapıda yönetmek; randevu eklendiğinde hayvan durumunu otomatik güncelleyen kurallı bir sistem sunmak amaçlanmıştır[cite: 1, 3, 8].

## 🛠️ Kullanılan Teknolojiler

* C# Windows Forms
* .NET Framework 4.7.2
* Microsoft SQL Server
* SQL Server Management Studio (SSMS)
* ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`)
* Visual Studio
* GitHub[cite: 1, 5, 6, 7, 8]

## 🗄️ Veritabanı Tasarımı

Veritabanı, `EvcilHayvanTakipOtomasyonu` altında Primary Key ve Foreign Key ilişkileriyle kurgulanan temel tablolar üzerinden yapılandırılmıştır[cite: 1].

| Tablo | Görevi |
| :--- | :--- |
| `Table_Owners` | Sahip bilgileri (`owner_id`, `full_name`, `phone`) |
| `Table_Pets` | Evcil hayvan kayıtları (`pet_id`, `owner_id`, `pet_name`, `species`, `weight_kg`, `status`) |
| `Table_Appointments` | Randevu kayıtları (`appointment_id`, `pet_id`, `appointment_date`, `cost`)[cite: 1] |

Tüm tablolar `owner_id` ve `pet_id` üzerinden yabancı anahtarlarla birbirine bağlanmıştır; `Table_Pets` üzerinde `IX_Table_Pets_OwnerId` indeksi tanımlıdır[cite: 1].

### Veritabanı Diyagramı

![Veritabanı Diyagramı](Ekran görüntüsü 2026-12-22 113753.png)[cite: 17]

## ⚙️ Teknik Özellikler

| SQL Yapısı | Sayı | Kullanım Amacı |
| :--- | :---: | :--- |
| Stored Procedure | 5 | CRUD işlemleri ve özet listeleme (`sp_Pets_Listele`, `sp_Pet_Ekle`, `sp_Pet_Guncelle`, `sp_Pet_Sil`, `sp_GetPetSummary`) |
| Trigger | 1 | Yeni randevuda hayvan durumunu otomatik `Randevulu` yapma (`TR_Table_Appointments_Insert`) |
| Index | 1 | Sahip bazlı sorgu erişimini destekleme (`IX_Table_Pets_OwnerId`) |
| Özel Sorgu | 3 | Sahip-hayvan listesi, randevu yoğunluğu ve tür bazlı adet/ortalama kilo analizi[cite: 1, 2, 8] |

* Hayvan tablosunda ekleme, listeleme, güncelleme ve silme işlemleri Stored Procedure yapılarıyla yürütülür.
* `TR_Table_Appointments_Insert` tetikleyicisiyle `Table_Appointments` üzerine kayıt eklendiğinde ilgili hayvanın `status` alanı otomatik olarak `Randevulu` değerine çekilir[cite: 1, 8].

## 📊 İstatistiksel Analizler

* Sahiplere göre tüm evcil hayvanların listelenmesi
* Randevu durumuna ve randevu sayısına göre kayıtların özetlenmesi
* Tür bazlı hayvan adedi ve ortalama kilo (`AVG(weight_kg)`) hesaplamaları[cite: 1, 2]

## 🖼️ Uygulama Ekranları

### Giriş Ekranı

![Giriş Ekranı](Ekran görüntüsü 2026-12-22 175741.png)[cite: 4]

### Ana Sayfa

![Ana Sayfa]()Ekran görüntüsü 2026-12-22 140735.png[cite: 3]

## 📁 Proje Dosyaları

* `evcilhayvanotomasyonu.slnx` ve `evcilhayvanotomasyonu/`: C# Windows Forms çözüm ve kaynak dosyaları (`Form1.cs`, `Form1.Designer.cs`, `App.config`)
* `01_Setup.sql`: Veritabanı, tablolar, indeks, trigger, stored procedure ve örnek veri betiği
* `02_Ozel_Sorgular.sql`: Raporlama ve analiz SQL sorguları
* `assets/`: README içinde kullanılan diyagram ve ekran görüntüleri (`diagram.png`, `giris.jpg`, `anasayfa.jpg`)[cite: 1, 2, 3, 4, 5, 6, 7, 8, 9, 17]

## 🚀 Kurulum ve Çalıştırma

1. Projeyi GitHub üzerinden indirin veya klonlayın.
2. SSMS üzerinde `01_Setup.sql` dosyasını çalıştırarak `EvcilHayvanTakipOtomasyonu` veritabanını oluşturun.
3. İsteğe bağlı olarak `02_Ozel_Sorgular.sql` içindeki rapor sorgularını test edin.
4. Gerekirse `App.config` dosyasındaki `EvcilHayvanConn` bağlantı dizesinde sunucu adını (`LENOVO\SQLEXPRESS01`) kendi ortamınıza göre güncelleyin.
5. `evcilhayvanotomasyonu.slnx` dosyasını Visual Studio ile açın.
6. Uygulamayı derleyip çalıştırın[cite: 1, 2, 5, 6, 7, 8].

## ✅ Proje Geliştirme Planı

* [x] Proje konusunun ve tablo yapısının belirlenmesi
* [x] İlişkisel veritabanı şeması ve örnek kayıtların oluşturulması
* [x] CRUD Stored Procedure yapılarının yazılması
* [x] Trigger ve Index yapılarının eklenmesi
* [x] Özel rapor sorgularının hazırlanması
* [x] C# Windows Forms arayüz ve veri bağlantısının kurulması
* [ ] `Form1.Designer.cs` kontrol eşleşmelerinin ve ek ekranların tamamlanması[cite: 1, 2, 3, 4, 6, 8, 9]
