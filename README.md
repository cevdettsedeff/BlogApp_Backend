# 📝 Blog Platform – Backend

Bu proje; teknoloji, gezi, kariyer gibi kategorilerde içerik üretilebilen, admin paneli bulunan, ölçeklenebilir bir **Blog Platformu Backend** uygulamasıdır.

Backend; **.NET 8**, **Entity Framework Core**, **PostgreSQL** ve **Clean Architecture + Feature-based** yaklaşımı ile geliştirilmiştir.

---

## 🚀 Teknoloji Stack

Bu projede kullanılan ana teknolojiler:

- **.NET 8** (ASP.NET Core Web API)
- **PostgreSQL**
- **Entity Framework Core**
- **EFCore.NamingConventions** (snake_case)
- **JWT Authentication**
- **FluentValidation**
- **Bogus** (fake data / seed)
- **Scrutor** (handler otomatik register)

---

## 🧱 Mimari Yaklaşım

Proje **Clean Architecture** prensiplerine uygun olarak tasarlanmıştır.

**Temel yaklaşımlar:**

- Feature-based klasörleme
- Controller → Handler → DbContext akışı
- Repository katmanı kullanılmaz (EF Core doğrudan kullanılır)
- Validation işlemleri Application katmanındadır
- Authorization API katmanında yapılır
- DTO / Contract sınıfları DI container'a eklenmez
- Handler'lar Scrutor ile otomatik register edilir

---

## 📂 Klasör Yapısı

```
src/
│
├── Blog.Domain
│   ├── Entities              → Core domain entity'ler
│   ├── Enums                 → Role, Status vb.
│   └── Common                → BaseEntity, SoftDelete, Audit
│
├── Blog.Application
│   ├── Abstractions
│   │   ├── Auth              → Token, CurrentUser, PasswordHasher
│   │   └── Persistence       → IAppDbContext
│   │
│   ├── Common
│   │   ├── Contracts         → Paging ve ortak response yapıları
│   │   └── Exceptions        → NotFound, Conflict vb.
│   │
│   ├── Features
│   │   ├── Auth
│   │   ├── Posts
│   │   ├── Categories
│   │   ├── Comments
│   │   ├── Favorites
│   │   ├── Profile
│   │   └── Settings
│   │       ├── Contracts     → Request / Response / DTO
│   │       ├── Handlers      → Use-case'ler
│   │       └── Validation    → FluentValidation
│   │
│   └── DependencyInjection.cs
│
├── Blog.Infrastructure
│   ├── Persistence
│   │   ├── AppDbContext.cs
│   │   ├── Configurations    → EF Fluent Config
│   │   └── Migrations
│   │
│   ├── Auth                  → JWT, PasswordHasher
│   ├── Seeding               → Bogus seed işlemleri
│   └── DependencyInjection.cs
│
└── Blog.Api
    ├── Controllers
    ├── Middlewares
    ├── Auth                  → CurrentUser
    ├── Program.cs
    └── appsettings.json
```

---

## 🔐 Authentication & Authorization

Uygulama **JWT Bearer Authentication** kullanır.

### Roller

| Rol   | Açıklama              |
|-------|----------------------|
| User  | Normal kullanıcı     |
| Admin | Admin panel erişimi  |

Admin endpoint'leri role bazlı korunur:

```csharp
[Authorize(Roles = "Admin")]
```

JWT içinde role claim şu şekilde tutulur:

```json
"role": "Admin"
```

---

## ⚠️ Global Exception Handling

Tüm hatalar merkezi olarak `ExceptionHandlingMiddleware` üzerinden yönetilir.

| Hata Türü                  | HTTP Status |
|----------------------------|-------------|
| ValidationException        | 400         |
| UnauthorizedAccessException| 401         |
| NotFoundException          | 404         |
| ConflictException          | 409         |
| Diğer tüm hatalar          | 500         |

---

## 📦 Endpoint'ler

### 🔑 Auth

| Method | Endpoint              | Açıklama                      |
|--------|-----------------------|-------------------------------|
| POST   | `/api/auth/register`  | Kullanıcı kayıt işlemi        |
| POST   | `/api/auth/login`     | Kullanıcı girişi              |
| POST   | `/api/auth/google`    | Google ile giriş              |
| POST   | `/api/auth/refresh`   | Access token yenileme         |
| POST   | `/api/auth/logout`    | Çıkış                         |
| GET    | `/api/auth/me`        | Giriş yapan kullanıcı bilgisi |

### 📝 Posts

#### Public

| Method | Endpoint            | Açıklama                                                        |
|--------|---------------------|-----------------------------------------------------------------|
| GET    | `/api/posts`        | Yayınlanan postları listeler (paging, kategori, tag filtreli)   |
| GET    | `/api/posts/{slug}` | Post detayını getirir, okunma sayısını artırır, related posts döner |

#### Admin

| Method | Endpoint               | Açıklama                   |
|--------|------------------------|----------------------------|
| POST   | `/api/admin/posts`     | Yeni post oluşturur        |
| PUT    | `/api/admin/posts/{id}`| Post günceller             |
| DELETE | `/api/admin/posts/{id}`| Post siler (soft delete)   |
| GET    | `/api/admin/posts`     | Admin post listesi         |
| GET    | `/api/admin/posts/{id}`| Admin post detayı          |

### 📂 Categories

#### Public

| Method | Endpoint          | Açıklama            |
|--------|-------------------|---------------------|
| GET    | `/api/categories` | Kategorileri listeler |

#### Admin

| Method | Endpoint                    | Açıklama           |
|--------|-----------------------------|--------------------|
| POST   | `/api/admin/categories`     | Kategori oluşturur |
| PUT    | `/api/admin/categories/{id}`| Kategori günceller |
| DELETE | `/api/admin/categories/{id}`| Kategori siler     |

### 💬 Comments

#### Public

| Method | Endpoint                      | Açıklama                      |
|--------|-------------------------------|-------------------------------|
| POST   | `/api/comments`               | Yorum ekler                   |
| GET    | `/api/posts/{postId}/comments`| Post'a ait yorumları listeler |

#### Admin

| Method | Endpoint                          | Açıklama                  |
|--------|-----------------------------------|---------------------------|
| GET    | `/api/admin/comments/pending`     | Onay bekleyen yorumlar    |
| PATCH  | `/api/admin/comments/{id}/status` | Yorum durumunu değiştirir |
| DELETE | `/api/admin/comments/{id}`        | Yorum siler               |

### ⭐ Favorites (User)

| Method | Endpoint                  | Açıklama                    |
|--------|---------------------------|-----------------------------|
| POST   | `/api/me/favorites`       | Post'u favorilere ekler     |
| DELETE | `/api/me/favorites/{postId}` | Favorilerden çıkarır     |
| GET    | `/api/me/favorites`       | Favori postları listeler    |
| GET    | `/api/me/favorites/{postId}` | Post favori mi kontrol eder |

### 👤 Profile

| Method | Endpoint               | Açıklama               |
|--------|------------------------|------------------------|
| GET    | `/api/profile`         | Profil bilgileri       |
| PUT    | `/api/profile/email`   | Email güncelleme       |
| PUT    | `/api/profile/password`| Şifre güncelleme       |
| PUT    | `/api/profile/socials` | Sosyal medya linkleri  |

### ⚙️ Settings

#### Public

| Method | Endpoint              | Açıklama          |
|--------|-----------------------|-------------------|
| GET    | `/api/settings/public`| Site genel ayarları |

#### Admin

| Method | Endpoint                         | Açıklama                 |
|--------|----------------------------------|--------------------------|
| GET    | `/api/admin/settings`            | Admin ayarları           |
| PUT    | `/api/admin/settings`            | Ayar güncelleme          |
| PUT    | `/api/admin/settings/featured-post` | Öne çıkan post belirleme |

---

## 🗄️ Database

- **PostgreSQL** kullanılır
- Tüm tablo ve kolonlar **snake_case**
- Soft delete (`deleted_date`) uygulanır
- Global query filter aktiftir

**Connection string örneği:**

```json
"ConnectionStrings": {
  "Postgres": "Host=localhost;Port=5432;Database=blog_db;Username=postgres;Password=postgres"
}
```

---

## 🧪 Seed (Bogus)

Development ortamında otomatik olarak çalışır:

- Admin kullanıcı
- Normal kullanıcılar
- Kategoriler
- Postlar
- Tag'ler
- Yorumlar
- Favoriler
- Featured post

---

## ▶️ Çalıştırma

```bash
dotnet restore
dotnet build
dotnet run --project src/Blog.Api
```

**Swagger arayüzü:**

```
https://localhost:5001/swagger
```

---

## 📌 Notlar

- DTO / Contract sınıfları DI container'a eklenmez
- Handler'lar Scrutor ile otomatik register edilir
- Migration'lar Infrastructure katmanındadır
- Proje canlı ortama çıkmaya uygundur
