# 🐾 Evcil Hayvan Takip Otomasyonu

![C#](https://img.shields.io/badge/C%23-WinForms-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL%20Server-SSMS-CC2927?style=flat-square)
![T-SQL](https://img.shields.io/badge/Stored%20Procedures-CRUD-0078D4?style=flat-square)
![GitHub](https://img.shields.io/badge/Repo-EvcilHayvanTakip-181717?style=flat-square)

> **EvcilHayvanTakipDB** veritabanı üzerinde çalışan, C# Windows Forms arayüzü ve SQL Server saklı yordamlarıyla (stored procedures) geliştirilmiş masaüstü evcil hayvan takip uygulaması.

---

## 📌 Yapılanlar Özeti

* **Arayüz ve Masaüstü Mantığı:** `Form1.cs`, `Form1.Designer.cs`, `Form1.resx`, `Program.cs`, `App.config` ve `Evcilhayvantakipotomasyon.csproj` dosyaları derlenebilir ve temiz (`bin`/`obj` hariç) şekilde repoya aktarıldı.
* **Veritabanı Bağlantı Katmanı:** `DbHelper.cs` ile uygulama ve SQL Server arasındaki bağlantı/komut akışı düzenlendi.
* **Şema ve Sorgular:** `01_Setup.sql` içine tablo/veri kurulumuna ek olarak CRUD saklı yordamları eklendi; `02_Ozel_Sorgular.sql` ve `diagram.png` dosyaları repoya dahil edildi.
* **Sürüm Takibi:** İlk yüklemenin ardından `01_Setup.sql` güncellemesiyle repodaki şema ve kod tarafı hizalandı.

---

## 📂 Proje Dosya Yapısı

| Dosya / Görsel | Açıklama |
| :--- | :--- |
| `01_Setup.sql` | Veritabanı kurulumu, örnek kayıtlar ve CRUD saklı yordamları |
| `02_Ozel_Sorgular.sql` | Ek raporlama ve özel SQL sorguları |
| `diagram.png` | Veritabanı ilişkilerini gösteren şema görseli |
| `DbHelper.cs` | SQL Server bağlantı ve sorgu yardımcı sınıfı |
| `Form1.cs` | Ana form olayları ve iş mantığı |
| `Form1.Designer.cs` | Windows Forms arayüz yerleşimi |
| `Form1.resx` | Form kaynak dosyası |
| `Program.cs` | Uygulama giriş noktası |
| `App.config` | Yapılandırma ve bağlantı ayarları |
| `Evcilhayvantakipotomasyon.csproj` | Visual Studio proje dosyası |

---

## 🗄️ Veritabanı Şeması ve Saklı Yordamlar

![Veritabanı Şeması](diagram.png)

`01_Setup.sql` dosyasına eklenen temel CRUD yordamları:

* `sp_Pets_Listele` — Kayıtlı evcil hayvanları listeler.
* `sp_Pet_Ekle` — Yeni evcil hayvan kaydı ekler.
* `sp_Pet_Guncelle` — Mevcut evcil hayvan kaydını günceller.
* `sp_Pet_Sil` — Seçilen evcil hayvan kaydını siler.

---

## 🚀 Kurulum ve Çalıştırma

1. **Veritabanını Hazırla:** SSMS üzerinde `EvcilHayvanTakipDB` ortamında önce `01_Setup.sql`, ardından `02_Ozel_Sorgular.sql` dosyasını çalıştır.
2. **Bağlantıyı Güncelle:** `DbHelper.cs` (ve gerekirse `App.config`) içindeki sunucu/bağlantı bilgisini kendi SQL Server örneğine göre ayarla.
3. **Projeyi Aç ve Çalıştır:** `Evcilhayvantakipotomasyon.csproj` dosyasını Visual Studio ile açıp **F5** ile başlat.
