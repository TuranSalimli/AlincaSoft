using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlincaSoftApi.Configurations;

public class AboutConfiguration : IEntityTypeConfiguration<About>
{
    public void Configure(EntityTypeBuilder<About> builder) => builder.OwnsText(x => x.ImageAlt);
}

public class SeoSettingsConfiguration : IEntityTypeConfiguration<SeoSettings>
{
    public void Configure(EntityTypeBuilder<SeoSettings> builder)
    {
        builder.Property(x => x.SiteName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.SiteUrl).IsRequired().HasMaxLength(200);
        builder.Property(x => x.LogoUrl).HasMaxLength(1000);
        builder.Property(x => x.OgImageUrl).HasMaxLength(1000);
        builder.Property(x => x.FaviconUrl).HasMaxLength(1000);
        builder.OwnsText(x => x.DefaultTitle);
        builder.OwnsText(x => x.DefaultDescription);
        builder.OwnsText(x => x.OgImageAlt);
    }
}

public class PageSeoConfiguration : IEntityTypeConfiguration<PageSeo>
{
    public void Configure(EntityTypeBuilder<PageSeo> builder)
    {
        builder.HasIndex(x => x.Page).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.OwnsText(x => x.MetaTitle);
        builder.OwnsText(x => x.MetaDescription);
    }
}
