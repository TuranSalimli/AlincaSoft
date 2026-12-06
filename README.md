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
| Admin | `/api/Admin/{abouts,categories,projects,services,products,stats,partners,content-blocks,tech-groups,contact-info,messages,users}` |
| Admin | `GET /api/dashboard/{content-stats,message-stats,latest-messages}` |
