# Araç Kiralama

Windows için masaüstü araç kiralama uygulaması. Kullanıcılar araçları listeleyip kiralar ve iade eder, yöneticiler araçları ve kullanıcıları yönetir.

C#, Windows Forms (.NET Framework 4.8), Entity Framework 6 ve SQL Server ile yazıldı.

![Araç listesi](docs/araclar.png)

## Özellikler

**Kullanıcı**
- Kayıt olma ve giriş
- Araçları listeleme, yalnızca müsait olanları gösterme
- Tarih seçerek kiralama, toplam ücretin otomatik hesaplanması
- Kiralanan araçları görme ve iade etme

**Yönetici**
- Araç ekleme ve silme
- Kullanıcıları görme ve silme
- Tüm kiralamaları görme

Şifreler veritabanında düz metin olarak değil, PBKDF2-SHA512 ile tuzlanıp hash'lenerek saklanır.

## Ekran görüntüleri

| Giriş | Ana menü |
|---|---|
| ![Giriş ekranı](docs/giris.png) | ![Ana menü](docs/menu.png) |

| Kiralama | Admin paneli |
|---|---|
| ![Kiralama ekranı](docs/kirala.png) | ![Admin paneli](docs/admin.png) |

Görüntülerdeki kullanıcılar ve araçlar örnek veridir.

## Kurulum

### Gerekenler

- Windows
- Visual Studio (".NET masaüstü geliştirme" iş yüküyle) ve .NET Framework 4.8 hedefleme paketi
- SQL Server Express (varsayılan örnek adı `SQLEXPRESS`)

### Çalıştırma

1. Depoyu indirin:

   ```
   git clone https://github.com/HamzaNecare/CarRentalApp.git
   ```

2. `CarRentalApp.sln` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın. NuGet paketleri ilk derlemede indirilir.
4. **Kayıt ol** düğmesiyle bir hesap oluşturun.

`GorselDB` veritabanı ilk kullanımda kendiliğinden oluşur. Sistemde yönetici yokken kayıt olan ilk kişi yönetici olur, sonraki kayıtlar normal kullanıcıdır.

### Farklı bir SQL Server kullanmak

`CarRentalApp/App.config` içindeki `UserDbConnection` bağlantısında sunucu adını değiştirin:

```xml
<add name="UserDbConnection"
     connectionString="Server=.\SQLEXPRESS;Database=GorselDB;Trusted_Connection=True"
     providerName="System.Data.SqlClient" />
```

Bağlantı Windows kimlik doğrulaması kullanır. Bu dosyaya kullanıcı adı veya şifre yazıp depoya göndermeyin.

## Proje yapısı

| Konum | İçerik |
|---|---|
| `CarRentalApp/Form*.cs` | Ekranlar |
| `CarRentalApp/Models` | `User`, `Car` ve `Rental` sınıfları |
| `CarRentalApp/Migrations` | Entity Framework migration'ları |
| `CarRentalApp/UI` | Ortak renkler ve özel kontroller |
| `CarRentalApp/PasswordHasher.cs` | Şifre hash'leme ve doğrulama |

## Lisans

[MIT](LICENSE)
