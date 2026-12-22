# 🐾 Evcil Hayvan Takip Otomasyonu

Patili dostların sahip bilgilerini, sağlık/kayıt durumlarını ve randevularını tek ekrandan düzenli şekilde yönetebilmen için hazırlanmış C# Windows Forms ve Microsoft SQL Server tabanlı masaüstü uygulaması. Karmaşık defterler ya da dağınık notlar yerine; hızlı kayıt, ilişkisel veritabanı yapısı ve otomatik durum takibi sunar.

## ✨ Neler Yapıyor?
- **Sahip ve hayvan kayıtlarını bir arada tutar:** Her dostun sahibini ve temel bilgilerini ilişkili yapıda saklar.
- **Randevu akışını otomatikleştirir:** Yeni randevu eklendiğinde veritabanı trigger'ı devreye girer ve ilgili hayvanın durumunu otomatik olarak *Randevulu* yapar.
- **Özet ve CRUD işlemlerini hızlandırır:** Listeleme, ekleme, güncelleme, silme ve özet alma işlerini Stored Procedure'lar üzerinden yürütür.

## 🛠️ Kullanılan Teknolojiler
- C# Windows Forms
- .NET Framework 4.7.2
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`)
- Visual Studio
- GitHub

## 🗄️ Veritabanı Tasarımı
Veritabanı, `EvcilHayvanTakipOtomasyonu` altında Primary Key ve Foreign Key ilişkileriyle kurgulanan temel tablolar üzerinden yapılandırılmıştır.

| Tablo | Görevi |
| :--- | :--- |
| `Table_Owners` | Sahip bilgileri (`owner_id`, `full_name`, `phone`) |
| `Table_Pets` | Evcil hayvan kayıtları (`pet_id`, `owner_id`, `pet_name`, `species`, `weight_kg`, `status`) |
| `Table_Appointments` | Randevu kayıtları (`appointment_id`, `pet_id`, `appointment_date`, `cost`) |

Tüm tablolar `owner_id` ve `pet_id` üzerinden yabancı anahtarlarla birbirine bağlanmıştır; `Table_Pets` üzerinde `IX_Table_Pets_OwnerId` indeksi tanımlıdır.

### Veritabanı Diyagramı
![Veritabanı Diyagramı](https://raw.githubusercontent.com/aslia1/EvcilHayvanTakip/main/read.me/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-22%20113753.png)

## 📸 Ekran Görüntüleri

### Anasayfa Ekranı
![Anasayfa Ekranı](https://raw.githubusercontent.com/aslia1/EvcilHayvanTakip/main/read.me/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-22%20140735.png)

### Giriş Ekranı
![Giriş Ekranı](https://raw.githubusercontent.com/aslia1/EvcilHayvanTakip/main/read.me/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-22%20175741.png)

## ⚙️ Teknik Özellikler

| SQL Yapısı | Sayı | Kullanım Amacı |
| :--- | :---: | :--- |
| Stored Procedure | 5 | CRUD işlemleri ve özet listeleme (`sp_Pets_Listele`, `sp_Pet_Ekle`, `sp_Pet_Guncelle`, `sp_Pet_Sil`, `sp_GetPetSummary`) |
| Trigger | 1 | Yeni randevuda hayvan durumunu otomatik Randevulu yapma (`TR_Table_Appointments_Insert`) |
