# Blog Platformu Backend

Bu proje .NET 8, PostgreSQL ve Clean Architecture yaklaşımıyla geliştirilmiş bir blog backend uygulamasıdır.

## Teknoloji Stack

- .NET 8 (ASP.NET Core Web API)
- PostgreSQL
- Entity Framework Core
- JWT Authentication
- FluentValidation
- Bogus (seed)
- Scrutor (handler auto-registration)

## Mimari

- Clean Architecture + Feature-based yapı
- Controller -> Handler -> DbContext akışı
- Repository katmanı yok (EF Core direkt)
- Validation Application katmanında
- Authorization API katmanında

## Endpointler (Güncel)

### Auth

| Method | Endpoint                         | Not |
|--------|----------------------------------|-----|
| POST   | `/api/auth/register`             | Kayıt |
| POST   | `/api/auth/login`                | Giriş (refresh token HttpOnly cookie) |
| POST   | `/api/auth/google`               | Google ile giriş |
| POST   | `/api/auth/refresh`              | Refresh (cookie) |
| POST   | `/api/auth/logout`               | Çıkış (cookie) |
| GET    | `/api/auth/me`                   | Me |
| POST   | `/api/auth/email/verification-request` | Email doğrulama iste |
| POST   | `/api/auth/email/verify`         | Email doğrula |
| POST   | `/api/auth/password/reset-request` | Şifre sıfırlama iste |
| POST   | `/api/auth/password/reset`       | Şifre sıfırla |
| POST   | `/api/auth/2fa/setup`            | 2FA kurulum (Auth) |
| POST   | `/api/auth/2fa/verify`           | 2FA etkinleştir (Auth) |
| POST   | `/api/auth/2fa/disable`          | 2FA kapat (Auth) |

### Posts (Public)
| Method | Endpoint                   | Not |
|--------|----------------------------|-----|
| GET    | `/api/{lang}/posts`        | Post listesi |
| GET    | `/api/{lang}/posts/{slug}` | Post detayı |

### Posts (Admin)
| Method | Endpoint                         | Not |
|--------|----------------------------------|-----|
| GET    | `/api/admin/posts?language=tr`   | Liste (language zorunlu) |
| POST   | `/api/admin/posts`               | Oluştur |
| PUT    | `/api/admin/posts/{id}`          | Güncelle |
| DELETE | `/api/admin/posts/{id}`          | Sil |
| GET    | `/api/admin/posts/{id}`          | Detay |

### Categories (Public)
| Method | Endpoint                         | Not |
|--------|----------------------------------|-----|
| GET    | `/api/{lang}/categories`         | Liste |
| GET    | `/api/{lang}/categories/{slug}`  | Detay |

### Categories (Admin)
| Method | Endpoint                             | Not |
|--------|--------------------------------------|-----|
| GET    | `/api/admin/categories?language=tr`  | Liste (language zorunlu) |
| POST   | `/api/admin/categories`              | Oluştur (body’de language) |
| PUT    | `/api/admin/categories/{id}`         | Güncelle (body’de language) |
| DELETE | `/api/admin/categories/{id}`         | Sil |

### Comments (Public)
| Method | Endpoint                                | Not |
|--------|-----------------------------------------|-----|
| POST   | `/api/comments`                         | Yorum ekle (guest olabilir) |
| GET    | `/api/posts/{postId}/comments`          | Root yorumlar (paging) |
| GET    | `/api/comments/{commentId}/replies`     | Yanıtlar (depth 2) |
| POST   | `/api/comments/{commentId}/like`        | Like (Auth) |
| POST   | `/api/comments/{commentId}/dislike`     | Dislike (Auth) |

### Comments (Admin)
| Method | Endpoint                          | Not |
|--------|-----------------------------------|-----|
| GET    | `/api/admin/comments/pending`     | Onay bekleyenler |
| PATCH  | `/api/admin/comments/{id}/status` | Moderasyon |
| DELETE | `/api/admin/comments/{id}`        | Sil |

### Favorites (User)
| Method | Endpoint                      | Not |
|--------|-------------------------------|-----|
| POST   | `/api/me/favorites`           | Favoriye ekle |
| DELETE | `/api/me/favorites/{postId}`  | Favoriden çıkar |
| GET    | `/api/me/favorites`           | Liste |
| GET    | `/api/me/favorites/{postId}`  | Kontrol |

### Profile
| Method | Endpoint                    | Not |
|--------|-----------------------------|-----|
| GET    | `/api/profile`              | Profil |
| PUT    | `/api/profile/email`        | Email güncelle |
| PUT    | `/api/profile/password`     | Şifre güncelle |
| PUT    | `/api/profile/socials`      | Sosyal medya linkleri |

### Settings (Public)
| Method | Endpoint                      | Not |
|--------|-------------------------------|-----|
| GET    | `/api/{lang}/settings/public` | Public settings |

### Settings (Admin)
| Method | Endpoint                                | Not |
|--------|-----------------------------------------|-----|
| GET    | `/api/admin/settings?language=tr`       | Admin settings (language zorunlu) |
| PUT    | `/api/admin/settings`                   | Güncelle |
| PUT    | `/api/admin/settings/featured-post`     | Öne çıkan post |

## TODO (Security)

- Email doğrulama ve şifre sıfırlama için gerçek mail gönderimi
- Response security headers (HSTS, CSP, X-Frame-Options vb.)
- Refresh session listesi ve cihaz bazlı revoke
- Access token süresini kısaltma (10-15 dk)

## Çalıştırma

```bash
dotnet restore
dotnet build
dotnet run --project src/Blog.Api
```

## Docker

- Backend için `Dockerfile` eklendi.
- Tüm stack (frontend + backend + postgres) için `docker-compose.yml` dosyası frontend repo kökünde yer alır:
  `C:\Users\Cevsev\Desktop\BlogApp_Frontend\docker-compose.yml`

Çalıştırma:

```bash
cd C:\Users\Cevsev\Desktop\BlogApp_Frontend
docker compose up --build
```
