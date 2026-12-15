# AlincaSoft API

ASP.NET Core 8 + EF Core (SQL Server). Swagger: `/swagger` (yalnız Development). Admin panel API-si: `/api/Admin/*` və `/api/dashboard/*`.

## Quruluş
`Abstractions` (interfeyslər) · `Concretes` (servislər) · `Common` (Response wrapper, filter, settings) · `Controllers` ·
`DTOs` · `Entities` · `Configurations` · `Contexts` · `Extensions` (`ServicesRegistration`) · `Interceptors` (audit + soft delete) ·
`Mappings` (AutoMapper) · `Middlewares` · `Validators` · `Migrations` · `SeedData`

## Cavab formatı
Bütün endpoint-lər eyni formatda cavab verir:
```json
{ "data": {}, "message": "…", "statusCode": 200, "isSuccess": true, "errors": null }
```
Səhifələnən siyahılarda `data = { "items": [], "meta": { "page", "pageSize", "totalItems", "totalPages", "hasNext", "hasPrevious" } }`.

## Deploy-dan əvvəl (vacib)
1. Bazanın ehtiyat nüsxəsini çıxarın.
2. Migration-ları tətbiq edin: `dotnet ef database update --project AlincaSoft` (Package Manager Console: `Update-Database`)
   (və ya konfiqurasiyada `Database:AutoMigrate = true`). Tətbiq olunmayıbsa, API işə düşmür.
3. `appsettings*.json` və `*.pubxml` git-də izlənir. Oradakı baza, Cloudinary, JWT və admin
   məlumatlarını dəyişin və sirləri environment variable / user-secrets-ə köçürün.
4. API-ni çağıran saytın ünvanını CORS siyahısına yazın: `"Cors": { "AllowedOrigins": ["https://..."] }`.
5. AutoMapper 15+ production üçün lisenziya açarı tələb edir (luckypennysoftware.com).

İlk açılışda boş cədvəllər saytın hazırkı AZ/EN/RU mətnləri ilə doldurulur.

## Email bildirişi
Saytdan sual və ya müraciət gələndə bazaya yazılır və `ReceiverEmails` ünvanlarına email gedir (cavab birbaşa göndərənə yazılır).
Email alınmasa, müraciət yenə saxlanılır, xəta log-a yazılır.
```json
"MailKitOptions": {
  "Mail": "göndərən@domen.az",
  "Password": "",
  "Host": "smtp.domen.az",
  "Port": 587,
  "ReceiverEmails": [ "qebul@domen.az" ]
}
```
Şifrəni git-ə yazmayın: lokalda `dotnet user-secrets`, serverdə `MailKitOptions__Password` environment variable.

## Endpoint-lər
| Kim | Yol |
|---|---|
| Hamı | `GET /api/site/{services,products,about,content}?lang=az\|en\|ru`, `GET /api/site/partners` |
| Hamı | `GET /api/{Abouts,Categories,Projects,ContactInfos}` |
| Hamı | `POST /api/ContactUss/apply`, `POST /api/ContactUss/question` |
| Hamı | `POST /api/Account/{sign-in,refresh-token,logout}` |
| Daxil olmuş | `POST /api/Account/change-password`, `GET /api/Account/my-information` |
| Admin | `POST /api/Account/sign-up` |
| Admin | `/api/Admin/users`, `PUT /api/Admin/users/{id}/permissions`, `GET /api/Admin/permissions` |
| İcazə üzrə | `/api/Admin/*` və `/api/dashboard/*` (aşağıdakı cədvələ bax) |

## Rollar və icazələr
| Rol (API-də) | Kimdir | Standart icazələri |
|---|---|---|
| `admin` | Rəhbərlik, CTO, sistem administratoru | hamısı + istifadəçilər |
| `projectManager` | Layihə meneceri | dashboard, messages, projects |
| `sales` | Satış / biznes inkişafı | dashboard, messages, partners |
| `contentManager` (əvvəlki `moderator`) | Marketinq | dashboard, content, services, partners, blogs |
| `developer` | Proqramçı | dashboard, technologies, blogs |
| `user` | Panelə girişi yoxdur | yoxdur |

| İcazə | Bölmələr |
|---|---|
| `dashboard` | `dashboard/content-stats`, `dashboard/message-stats` |
| `messages` | `Admin/messages`, `dashboard/latest-messages` |
| `projects` | `Admin/projects`, `Admin/categories` |
| `services` | `Admin/services`, `Admin/products` |
| `technologies` | `Admin/tech-groups` |
| `content` | `Admin/abouts`, `Admin/content-blocks`, `Admin/stats`, `Admin/contact-info` |
| `partners` | `Admin/partners` |
| `blogs` | `Admin/blogs` |
| `seo` | `Admin/seo`, `Admin/seo/pages/{page}` |

Admin istifadəçinin icazələrini fərdi dəyişə bilər: `{ "permissions": ["dashboard","projects"] }`; `null` rolun standartını qaytarır.
Rol dəyişəndə fərdi icazələr sıfırlanır, icazə dəyişəndə istifadəçi yenidən daxil olmalıdır.
Panel menyusu üçün `GET /api/Account/my-information` cavabındakı `permissions` siyahısından istifadə edin.

## SEO

- Admin: `GET/PUT /api/Admin/seo` (sayt adı, domen, title/description, OG şəkli, favicon, loqo; AZ/EN/RU), `PUT /api/Admin/seo/pages/{home|about|contact|services|products|projects}` (səhifə meta-sı).
- Xidmət, məhsul və layihə formalarında `slug`, `metaTitle`, `metaDescription`; şəkillərdə `imageAlt` (AZ/EN/RU). Slug boş buraxılsa başlıqdan yaranır, məşğuldursa `-2`, `-3` əlavə olunur.
- Boş meta sahəsi üçün ardıcıllıq: öz meta → başlıq + sayt adı → ümumi SEO ayarı.
- Ictimai: `GET /api/site/meta?lang=&path=` (title, description, canonical, hreflang, OG, JSON-LD), `GET /sitemap.xml` (yeni xidmət/məhsul/layihə avtomatik düşür, 5 dəq keş), `GET /robots.txt` (sitemap linki ilə).
- `/api` və `/swagger` cavablarına `X-Robots-Tag: noindex` əlavə olunur.
- Ilk açılışda `SeoSeeder` ümumi ayarı, səhifə meta-larını yaradır və slug-sız layihələrə slug verir. Domen: appsettings-də `Seo:SiteUrl` və ya admin paneldə "SEO ayarları".
