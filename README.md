# 🚀 B2B Order & Stock Management System (Full-Stack .NET 8)

Bu proje, işletmeler arası (B2B) sipariş yönetimini ve stok kontrol süreçlerini dijitalleştirmek amacıyla geliştirilmiş, **uçtan uca (Full-Stack)** bir çözümdür. 

Görünürde şık ve modern bir arayüze sahip olsa da, projenin asıl gücü arka planda çalışan **N-Katmanlı Mimari (N-Tier Architecture)**, katı iş kuralları (Business Logic) ve güvenli veri yönetimi altyapısında yatmaktadır.

## 🏗️ Mimari Yaklaşım (Under the Hood)
Proje, spagetti kodlamadan uzak, tamamen SOLID prensiplerine ve kurumsal geliştirme standartlarına uygun olarak 4 bağımsız katmana ayrılmıştır:

*   **`Core` (Çekirdek):** Sistemin kalbidir. Dışa bağımlılığı sıfırdır. Veritabanı varlıkları (Entities) ve DTO (Data Transfer Object) modelleri burada tanımlanmıştır.
*   **`Data` (Veri Erişim):** Entity Framework Core (Code-First) kullanılarak veritabanı işlemleri (ORM) yönetilir. `IDesignTimeDbContextFactory` ile güvenli Migration süreçleri yapılandırılmıştır.
*   **`Business` (İş Kuralları):** Sistemdeki "Beyin" katmanıdır. Gelen bir sipariş doğrudan veritabanına yazılmaz; önce bu katmandaki `OrderService` tarafından stok yeterliliği ve şirket (Foreign Key) validasyonları denetlenir. 
*   **`API & MVC` (Sunum):** RESTful standartlarında geliştirilen Web API ve bu API'yi `HttpClient` ile asenkron olarak tüketen (consume eden) ASP.NET Core MVC arayüzünden oluşur.

## ✨ Öne Çıkan Özellikler & İş Kuralları

*   🛡️ **Gerçek Zamanlı Stok Kontrolü:** Sipariş anında ürün stoğu denetlenir. Stok yetersizse işlem durdurulur ve "Yetersiz Stok" exception/uyarısı fırlatılır.
*   🔗 **İlişkisel Veri Bütünlüğü:** Yabancı Anahtar (Foreign Key) kontrolleri sayesinde sistemde kayıtlı olmayan bir şirket ID'si ile sipariş oluşturulması arka planda engellenir.
*   💉 **Dependency Injection (DI):** Servisler ve veritabanı bağlamı (DbContext), sisteme gevşek bağlı (loosely coupled) bir şekilde enjekte edilmiştir.
*   🎨 **Modern Kullanıcı Deneyimi:** MVC arayüzünde Glassmorphism tasarım dili, asenkron form gönderimi ve SweetAlert2 ile animasyonlu iş kuralı bildirimleri kullanılmıştır.
*   📖 **Swagger Entegrasyonu:** API uç noktalarının (Endpoints) kolayca test edilebilmesi için OpenAPI dokümantasyonu hazırdır.

## 🛠️ Kullanılan Teknolojiler

*   **Backend:** .NET 8, C#, ASP.NET Core Web API
*   **Frontend:** ASP.NET Core MVC, HTML5, CSS3 (Glassmorphism UI), SweetAlert2, FontAwesome
*   **Database & ORM:** MS SQL Server, Entity Framework Core (Code-First)

## ⚙️ Kurulum ve Çalıştırma

Projeyi yerel ortamınızda (Localhost) ayağa kaldırmak için aşağıdaki adımları izleyin:

1.  Projeyi klonlayın.
2.  `B2BManager.API` ve `B2BManager.Data` projeleri içerisindeki bağlantı metinlerinde (`appsettings.json` ve `B2BDbContextFactory.cs`) yer alan `YOUR_SERVER_NAME` kısmını kendi SQL Server adınızla değiştirin.
3.  Package Manager Console (PMC) üzerinden "Default project" olarak `B2BManager.Data`'yı seçin ve veritabanını oluşturun:
    ```powershell
    Update-Database -Project B2BManager.Data -StartupProject B2BManager.API
    ```
4.  Visual Studio'da Solution'a sağ tıklayıp **"Multiple startup projects"** ayarını seçin. `B2BManager.API` ve `B2BManager.MVC` projelerini aynı anda **Start** konumuna getirin.
5.  F5 ile projeyi çalıştırın. Swagger ekranından `add-dummy-data` endpoint'ini tetikleyerek test verilerinizi yükleyip arayüzü kullanmaya başlayabilirsiniz.
