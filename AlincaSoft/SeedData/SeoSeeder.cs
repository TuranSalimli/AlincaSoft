using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.SeedData;

/// <summary>Default SEO values (the texts the landing page used so far) and the slugs of existing projects.</summary>
public static class SeoSeeder
{
    private const string DefaultSiteUrl = "https://alinca-soft-landing.vercel.app";

    public static SeoSettings CreateSettings(IConfiguration configuration)
    {
        var settings = new SeoSettings
        {
            SiteName = "AlincaSoft",
            SiteUrl = (configuration["Seo:SiteUrl"] ?? DefaultSiteUrl).Trim().TrimEnd('/')
        };
        settings.DefaultTitle.CopyFrom(Text(
            "AlincaSoft · Proqram təminatı və İT xidmətləri",
            "AlincaSoft · Software development and IT services",
            "AlincaSoft · Разработка ПО и ИТ-услуги"));
        settings.DefaultDescription.CopyFrom(Text(
            "AlincaSoft — Bakıda proqram təminatı şirkəti. Startaplar üçün MVP, korporativ veb sayt və mobil tətbiqlər, 7/24 İT dəstək və SaaS platformaları.",
            "AlincaSoft is a software company in Baku. MVPs for startups, corporate websites and mobile apps, 24/7 IT support and SaaS platforms.",
            "AlincaSoft — компания по разработке программного обеспечения в Баку. MVP для стартапов, корпоративные сайты и мобильные приложения, ИТ-поддержка 24/7 и SaaS-платформы."));
        return settings;
    }

    private static readonly Dictionary<PageKey, (LocalizedText Title, LocalizedText Description)> Pages = new()
    {
        [PageKey.Home] = (
            Text("AlincaSoft · Proqram təminatı və İT xidmətləri", "AlincaSoft · Software development and IT services", "AlincaSoft · Разработка ПО и ИТ-услуги"),
            Text("AlincaSoft — Bakıda proqram təminatı şirkəti. Startaplar üçün MVP, korporativ veb sayt və mobil tətbiqlər, 7/24 İT dəstək və SaaS platformaları.",
                 "AlincaSoft is a software company in Baku. MVPs for startups, corporate websites and mobile apps, 24/7 IT support and SaaS platforms.",
                 "AlincaSoft — компания по разработке программного обеспечения в Баку. MVP для стартапов, корпоративные сайты и мобильные приложения, ИТ-поддержка 24/7 и SaaS-платформы.")),
        [PageKey.Services] = (
            Text("Xidmətlər · AlincaSoft", "Services · AlincaSoft", "Услуги · AlincaSoft"),
            Text("Startaplar üçün məhsul hazırlanması, korporativ rəqəmsal həllər və 7/24 İT dəstək. Üç istiqamət, bir komanda, vahid məsuliyyət.",
                 "Product development for startups, corporate digital solutions and 24/7 IT support. Three directions, one team, single accountability.",
                 "Разработка продуктов для стартапов, корпоративные цифровые решения и ИТ-поддержка 24/7. Три направления, одна команда, единая ответственность.")),
        [PageKey.Products] = (
            Text("Məhsullar · AlincaSoft", "Products · AlincaSoft", "Продукты · AlincaSoft"),
            Text("AlincaSoft-un SaaS platformaları və hazır həlləri: CRM, HR, monitorinq, POS, onlayn rezervasiya və elektron sənəd dövriyyəsi.",
                 "AlincaSoft SaaS platforms and ready-made solutions: CRM, HR, monitoring, POS, online booking and document management.",
                 "SaaS-платформы и готовые решения AlincaSoft: CRM, HR, мониторинг, POS, онлайн-запись и электронный документооборот.")),
        [PageKey.Projects] = (
            Text("Layihələr · AlincaSoft", "Projects · AlincaSoft", "Проекты · AlincaSoft"),
            Text("AlincaSoft-un müxtəlif sahələr üzrə hazırlayıb təhvil verdiyi layihələr.",
                 "Selected projects AlincaSoft has built and delivered across industries.",
                 "Избранные проекты, которые AlincaSoft разработала и сдала в разных отраслях.")),
        [PageKey.About] = (
            Text("Haqqımızda · AlincaSoft", "About · AlincaSoft", "О компании · AlincaSoft"),
            Text("AlincaSoft startaplar və şirkətlər üçün proqram təminatı hazırlayan komandadır. Dəyərlərimiz, iş prosesimiz və texnologiyalarımız.",
                 "AlincaSoft builds software for startups and companies. Our values, our process and our technology.",
                 "AlincaSoft разрабатывает программное обеспечение для стартапов и компаний. Наши ценности, процесс работы и технологии.")),
        [PageKey.Contact] = (
            Text("Əlaqə · AlincaSoft", "Contact · AlincaSoft", "Контакты · AlincaSoft"),
            Text("Layihənizi müzakirə edək. AlincaSoft ilə əlaqə: e-poçt, telefon, ünvan və müraciət forması.",
                 "Let’s discuss your project. Contact AlincaSoft: email, phone, address and request form.",
                 "Обсудим ваш проект. Свяжитесь с AlincaSoft: e-mail, телефон, адрес и форма заявки."))
    };

    private static LocalizedText Text(string az, string en, string ru) => new() { Az = az, En = en, Ru = ru };

    public static async Task SeedAsync(AlincaSoftDbContext context, IConfiguration configuration)
    {
        if (!await context.SeoSettings.IgnoreQueryFilters().AnyAsync())
            context.SeoSettings.Add(CreateSettings(configuration));

        // Only missing pages: texts an admin has cleared on purpose are not brought back.
        var existing = await context.PageSeos.IgnoreQueryFilters().Select(x => x.Page).ToListAsync();
        foreach (var (key, texts) in Pages.Where(p => !existing.Contains(p.Key)))
        {
            var page = new PageSeo { Page = key };
            page.MetaTitle.CopyFrom(texts.Title);
            page.MetaDescription.CopyFrom(texts.Description);
            context.PageSeos.Add(page);
        }

        await context.SaveChangesAsync();
        await BackfillProjectSlugsAsync(context);
    }

    /// <summary>Projects created before slugs existed get one made from their title.</summary>
    private static async Task BackfillProjectSlugsAsync(AlincaSoftDbContext context)
    {
        var missing = await context.Projects.Where(x => x.Slug == "").OrderBy(x => x.CreatedAt).ToListAsync();
        if (missing.Count == 0) return;

        var taken = (await context.Projects.Where(x => x.Slug != "").Select(x => x.Slug).ToListAsync()).ToHashSet();
        foreach (var project in missing)
        {
            project.Slug = await SlugHelper.ResolveAsync(null, [project.Title], "project", "Layihə", slug => Task.FromResult(taken.Contains(slug)));
            taken.Add(project.Slug);
        }

        await context.SaveChangesAsync();
      
    }
}
