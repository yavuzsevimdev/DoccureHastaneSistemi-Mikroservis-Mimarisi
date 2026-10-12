# 🏥 Doccure – Mikroservis Mimarisi ile Hastane Yönetim Sistemi

**ASP.NET Core | Microservices Architecture | Ocelot API Gateway | JWT | SignalR | Docker**

Doccure, modern .NET teknolojileri kullanılarak geliştirilen, hastane yönetim süreçlerini mikroservis mimarisiyle ele alan kapsamlı bir web uygulamasıdır. Proje; hasta, doktor, branş, randevu ve hastane operasyonları gibi farklı iş alanlarını modüler bir yapı içerisinde yönetmeyi hedeflemektedir.

Bu proje, **M&Y Yazılım Eğitim Akademi Danışmanlık – 12. Dönem Kuluçka Dönemi** kapsamında, Murat Yücedağ hocanın Udemy eğitimi doğrultusunda geliştirilmiştir.

Projenin temel amacı; mikroservis mimarisini gerçekçi bir iş senaryosu üzerinde uygulamak, farklı veri tabanı teknolojileriyle çalışmak, güvenli API altyapısı oluşturmak ve gerçek zamanlı iletişim mekanizmalarını deneyimlemektir.

---

## 📸 Proje Ekran Görüntüleri

<img width="1350" height="1264" alt="1-Doccure-Admin-SignUp" src="https://github.com/user-attachments/assets/7244dd57-1906-44d7-b343-a7e635295ed1" />
<img width="1365" height="945" alt="2-Doccure-Admin-SignIn" src="https://github.com/user-attachments/assets/13f39a02-203a-4100-bef6-50366908928e" />
<img width="1350" height="1113" alt="3-Doccure-404-Page" src="https://github.com/user-attachments/assets/40e7a634-47dc-49b6-9675-2ca59aa92f64" />
<img width="1389" height="945" alt="4-Doccure-Admin-aQueueList" src="https://github.com/user-attachments/assets/6337f67a-ffcc-42dd-b5c5-0e08c6288e0a" />
<img width="1389" height="1506" alt="4-Doccure-Admin-DoctorList" src="https://github.com/user-attachments/assets/b53ba948-ea43-4cd5-853f-3dc5173f95f8" />
<img width="1389" height="1205" alt="5-Doccure-Admin-CreateDoctor" src="https://github.com/user-attachments/assets/58a6b7b9-3c04-4600-9c57-32bfb051bf49" />
<img width="1363" height="944" alt="6-Doccure-Admin-UpdateDoctor" src="https://github.com/user-attachments/assets/31cdf3fc-0742-4442-b4d9-671ad6986992" />
<img width="1389" height="2492" alt="7-Doccure-Admin-BranchList" src="https://github.com/user-attachments/assets/8593a3e5-59e3-464e-9db4-3e2713a9d00f" />
<img width="1389" height="1438" alt="8-Doccure-Admin-CreateBranch" src="https://github.com/user-attachments/assets/ae5c9350-4727-485b-b444-f4fcb9d9b418" />
<img width="1389" height="1438" alt="9-Doccure-Admin-UpdateBranch" src="https://github.com/user-attachments/assets/0555af16-54b2-4659-8ead-8fb47850aea7" />
<img width="1412" height="1560" alt="10-Doccure-Admin-AppointmentList" src="https://github.com/user-attachments/assets/6ea26d22-101e-45ee-8130-f1b2896f8897" />
<img width="1364" height="945" alt="11-Doccure-Admin-CreateAppointment" src="https://github.com/user-attachments/assets/a7cb1e81-8274-4955-b732-cd1f5d9da28d" />
<img width="1365" height="945" alt="12-Doccure-Admin-AppointmentDetail" src="https://github.com/user-attachments/assets/78499df3-3285-467b-8bf3-69ccb68fc622" />
<img width="1389" height="3880" alt="13-Doccure-Admin-MedicineList" src="https://github.com/user-attachments/assets/75a13be6-e782-4362-88a2-906b15ddef88" />
<img width="1389" height="1061" alt="14-Doccure-Admin-CreateMedicine" src="https://github.com/user-attachments/assets/7361d785-544d-4f85-b21e-03769b9b6297" />
<img width="1389" height="945" alt="15-Doccure-Admin-PatientList" src="https://github.com/user-attachments/assets/7a9c565a-3fbb-4843-95e1-4a3772898823" />
<img width="1389" height="1948" alt="16-Doccure-Admin-NurseList" src="https://github.com/user-attachments/assets/0db8d139-51c5-43b7-b780-db88fbe7682d" />
<img width="1350" height="3813" alt="17-Doccure-Product-ProductList" src="https://github.com/user-attachments/assets/c66bed64-8234-465c-8550-78d8f1935dcc" />


### 🏠 Ana Sayfa

<!-- Ana sayfa ekran görüntüsünü buraya ekleyin -->

![Doccure Ana Sayfa](screenshots/homepage.png)

### 🩺 Doktor ve Branş Yönetimi

<!-- Doktor ve branş ekran görüntülerini buraya ekleyin -->

![Doktor ve Branş Yönetimi](screenshots/doctors-branches.png)

### 📅 Randevu ve Hasta İşlemleri

<!-- Randevu ve hasta ekran görüntülerini buraya ekleyin -->

![Randevu ve Hasta İşlemleri](screenshots/appointments-patients.png)

### 🔐 Kimlik Doğrulama ve Yönetim Paneli

<!-- Giriş ve yönetim paneli ekran görüntülerini buraya ekleyin -->

![Yönetim Paneli](screenshots/admin-panel.png)

### 📡 Gerçek Zamanlı Hasta Sıra Takibi

<!-- SignalR ile çalışan hasta sıra ekranının görüntüsünü buraya ekleyin -->

![Gerçek Zamanlı Hasta Sıra Takibi](screenshots/queue-tracking.png)

---

## 🎯 Projenin Amacı

Doccure projesi kapsamında aşağıdaki konularda uygulamalı deneyim kazanılması hedeflenmiştir:

- Mikroservis mimarisiyle modüler uygulama geliştirme.
- API Gateway üzerinden merkezi istek yönlendirme.
- JWT tabanlı kimlik doğrulama ve rol bazlı yetkilendirme.
- ASP.NET Core Identity ile kullanıcı yönetimi.
- Farklı mikroservislerde farklı veri tabanı teknolojilerinin kullanılması.
- SignalR ile gerçek zamanlı veri akışı ve bildirim sistemleri.
- Redis ile hızlı veri erişimi ve sepet yönetimi.
- Docker ile servislerin ve veri tabanlarının konteyner ortamında çalıştırılması.
- ASP.NET Core MVC ile kullanıcı ve yönetim arayüzlerinin geliştirilmesi.
- Servisler arası bağımlılıkların azaltılması ve sorumlulukların ayrıştırılması.

---

## 🏗️ Mimari Yaklaşım

Uygulama, tek bir büyük uygulama yerine farklı iş sorumluluklarına ayrılmış mikroservislerden oluşacak şekilde tasarlanmıştır.

Her servis kendi iş alanına odaklanır ve ihtiyaç duyduğu veri erişim teknolojileriyle çalışabilir. İstemcilerden gelen API istekleri Ocelot API Gateway üzerinden ilgili servislere yönlendirilir.

### Mimari yapının temel bileşenleri

- **API Gateway:** İsteklerin merkezi bir noktadan ilgili servislere yönlendirilmesi.
- **Mikroservisler:** Hastane sisteminin farklı iş alanlarının birbirinden ayrılması.
- **Identity ve JWT:** Kullanıcı kimlik doğrulama ve yetkilendirme süreçleri.
- **Veri katmanı:** Servis ihtiyaçlarına göre farklı veri tabanı teknolojilerinin kullanılması.
- **Gerçek zamanlı iletişim:** SignalR üzerinden hasta sıra bilgilerinin anlık güncellenmesi.
- **Container altyapısı:** Docker ve Portainer ile geliştirme ortamının yönetilmesi.

---

## 🧩 Öne Çıkan Servisler ve Modüller

### 🏥 Hastane Yönetim Modülleri

- **Branch Service:** Hastane branşlarının yönetimi.
- **Doctor Service:** Doktor bilgilerinin ve ilgili detayların yönetimi.
- **Identity Service:** Kullanıcı kayıt, giriş ve token üretimi işlemleri.
- **Queue Service:** Hasta sıra bilgilerinin yönetimi ve gerçek zamanlı takibi.
- **Market ve Basket yapısı:** Ürün, sipariş ve sepet işlemlerinin yönetimi.

> Not: Modüllerin kapsamı ve isimleri, repodaki gerçek servis yapısıyla birlikte değerlendirilebilir.

### 🔐 Kimlik Doğrulama ve Yetkilendirme

- ASP.NET Core Identity ile kullanıcı yönetimi.
- JWT ile token oluşturma ve doğrulama.
- Bearer token üzerinden API erişimi.
- Rol bazlı yetkilendirme.
- Güvenli API erişimi için kimlik doğrulama mekanizmaları.

### 📡 Gerçek Zamanlı Hasta Sıra Takibi

Queue Service içerisinde kullanılan SignalR ile hasta sıra bilgilerinin gerçek zamanlı olarak takip edilmesi amaçlanmıştır.

Bu yapı sayesinde istemcilerin sürekli olarak API isteği göndermesine gerek kalmadan, sunucudan iletilen güncellemeler üzerinden sıra bilgilerinin anlık görüntülenmesi sağlanır.

### 🛒 Market ve Sepet Yönetimi

Sisteme entegre edilen market yapısında ürün ve sipariş işlemlerinin yanında Redis kullanılarak sepet yönetimi gerçekleştirilmiştir.

Redis, hızlı veri erişimi gerektiren sepet verilerinin yönetilmesi için kullanılmıştır.

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Alanı |
|---|---|
| C# / .NET | Uygulama geliştirme |
| ASP.NET Core Web API | Servislerin geliştirilmesi |
| ASP.NET Core MVC | Kullanıcı ve yönetim arayüzleri |
| Microservices Architecture | Modüler servis yapısı |
| Ocelot API Gateway | Merkezi API yönlendirme |
| ASP.NET Core Identity | Kullanıcı ve hesap yönetimi |
| JWT | Kimlik doğrulama ve token tabanlı erişim |
| Role-Based Authorization | Rol bazlı yetkilendirme |
| Entity Framework Core | İlişkisel veri erişimi |
| MongoDB | Doküman tabanlı veri yönetimi |
| PostgreSQL | İlişkisel veri yönetimi |
| Microsoft SQL Server | İlişkisel veri yönetimi |
| MariaDB | İlişkisel veri yönetimi |
| Redis | Hızlı veri erişimi ve sepet yönetimi |
| SignalR | Gerçek zamanlı iletişim |
| AutoMapper | Nesneler arası dönüşümler |
| Docker | Container tabanlı çalışma ortamı |
| Portainer | Container yönetimi |
| RESTful API | Servis iletişimi |

---

## 🗄️ Veri Tabanı Yaklaşımı

Proje içerisinde farklı veri tabanı teknolojileri kullanılarak farklı veri modelleriyle çalışma deneyimi kazanılmıştır.

- **PostgreSQL:** İlişkisel veri yönetimi.
- **Microsoft SQL Server:** İlişkisel veri yönetimi.
- **MariaDB:** İlişkisel veri yönetimi.
- **MongoDB:** Doküman tabanlı veri yönetimi.
- **Redis:** Hızlı erişim gerektiren sepet verilerinin yönetimi.

Bu yaklaşım, her iş alanının ihtiyaçlarına uygun veri saklama teknolojisini değerlendirme ve farklı veri erişim yöntemleriyle çalışma açısından önemlidir.

---

## 🐳 Docker ve Container Yönetimi

Docker kullanılarak uygulama servislerinin ve veri tabanlarının container ortamında çalıştırılması üzerinde çalışılmıştır.

Portainer ile container durumlarının görüntülenmesi ve yönetilmesi süreçleri desteklenmiştir.

Container yaklaşımı, geliştirme ortamının daha düzenli yönetilmesine ve servislerin çalışma ortamlarının birbirinden ayrılmasına yardımcı olur.

---

## 📚 Bu Projede Edinilen Deneyimler

- Mikroservis mimarisinin tasarlanması ve uygulanması.
- Servis sorumluluklarının ayrıştırılması.
- API Gateway üzerinden merkezi yönlendirme.
- JWT ve ASP.NET Core Identity ile kimlik doğrulama.
- Rol bazlı erişim kontrolü.
- Farklı veri tabanı sistemleriyle çalışma.
- Redis ile hızlı veri erişimi ve sepet yönetimi.
- SignalR ile gerçek zamanlı hasta sıra takibi.
- Docker ve Portainer ile container yönetimi.
- ASP.NET Core MVC ve Web API entegrasyonu.
- DTO ve AutoMapper ile veri dönüşümleri.
- Modüler ve sürdürülebilir uygulama geliştirme yaklaşımı.

---

## 🚀 Kurulum

Projeyi yerel ortamınızda çalıştırmak için aşağıdaki adımlar genel bir başlangıç rehberidir. Gerçek kurulum adımları, repodaki yapılandırma dosyalarına göre uyarlanmalıdır.

1. Repoyu bilgisayarınıza klonlayın:

   ```bash
   git clone https://github.com/yavuzsevimdev/DoccureHastaneSistemi-Mikroservis-Mimarisi.git
   ```

2. Projeyi Visual Studio veya kullandığınız .NET geliştirme ortamında açın.

3. İlgili servislerin yapılandırma dosyalarındaki veri tabanı bağlantılarını kendi ortamınıza göre düzenleyin.

4. Gerekli bağlantı adreslerini, portları ve kimlik doğrulama ayarlarını kontrol edin.

5. Projede mevcutsa Docker Compose yapılandırmasını kullanarak gerekli container'ları başlatın.

6. API Gateway ve gerekli servisleri, projenin bağımlılık sırasına uygun şekilde çalıştırın.

> **Önemli:** Servislerin gerçek başlatılma sırası, .NET sürümü, Docker Compose dosyası ve veri tabanı yapılandırmaları depodaki mevcut dosyalara göre kontrol edilmelidir. Hassas bilgileri ve gerçek bağlantı parolalarını GitHub'a yüklemeyin.

---

## 👨‍💻 Geliştirici

**Yavuz Bahadır Sevim**

- GitHub: [yavuzsevimdev](https://github.com/yavuzsevimdev)
- LinkedIn: [Yavuz Bahadır Sevim](https://www.linkedin.com/in/yavuz-bahadir-sevim-dev/)

## 🎓 Eğitim ve Teşekkür

Bu proje, **M&Y Yazılım Eğitim Akademi Danışmanlık 12. Dönem Kuluçka Dönemi** kapsamında, Murat Yücedağ hocanın Udemy eğitimi doğrultusunda geliştirilmiştir.

Bilgi ve deneyimlerini paylaşarak gelişimime katkı sağlayan **Murat Yücedağ hocama** ve süreç boyunca yönlendirme ve desteği için **Mesut Yücedağ hocama** teşekkür ederim.

---

## 📌 Proje Hakkında

Doccure, mikroservis mimarisi ve modern .NET teknolojileri üzerinde uygulamalı deneyim kazanmak amacıyla geliştirilen bir eğitim projesidir. Çalışma boyunca farklı servislerin birlikte çalışması, veri yönetimi, güvenlik ve gerçek zamanlı iletişim gibi konulara odaklanılmıştır.

⭐ Projeyi faydalı bulduysanız GitHub deposuna yıldız bırakabilirsiniz.

