using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlincaSoftApi.Configurations;

internal static class LocalizedMapping
{
    public static void OwnsText<T>(this EntityTypeBuilder<T> builder, Expression<Func<T, LocalizedText?>> property)
        where T : class
    {
        builder.OwnsOne(property);
        builder.Navigation(property).IsRequired();
    }

    public static void OwnsList<T>(this EntityTypeBuilder<T> builder, Expression<Func<T, LocalizedList?>> property)
        where T : class
    {
        builder.OwnsOne(property);
        builder.Navigation(property).IsRequired();
    }
}

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.Property(x => x.Slug).HasMaxLength(100);
        builder.Property(x => x.Icon).HasMaxLength(50);
        builder.HasIndex(x => x.Slug).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.OwnsText(x => x.Tag);
        builder.OwnsText(x => x.Title);
        builder.OwnsText(x => x.Text);
        builder.OwnsList(x => x.Points);
        builder.OwnsText(x => x.MetaTitle);
        builder.OwnsText(x => x.MetaDescription);
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(x => x.Slug).HasMaxLength(100);
        builder.Property(x => x.Kind).HasMaxLength(50);
        builder.Property(x => x.Name).HasMaxLength(150);
        builder.Property(x => x.Accent).HasMaxLength(20);
        builder.HasIndex(x => x.Slug).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.OwnsText(x => x.Tag);
        builder.OwnsText(x => x.Text);
        builder.OwnsList(x => x.Features);
        builder.OwnsText(x => x.MetaTitle);
        builder.OwnsText(x => x.MetaDescription);
    }
}

public class StatConfiguration : IEntityTypeConfiguration<Stat>
{
    public void Configure(EntityTypeBuilder<Stat> builder)
    {
        builder.Property(x => x.Suffix).HasMaxLength(20);
        builder.OwnsText(x => x.Label);
    }
}

public class ContentBlockConfiguration : IEntityTypeConfiguration<ContentBlock>
{
    public void Configure(EntityTypeBuilder<ContentBlock> builder)
    {
        builder.Property(x => x.Icon).HasMaxLength(50);
        builder.HasIndex(x => x.Section);
        builder.OwnsText(x => x.Title);
        builder.OwnsText(x => x.Subtitle);
        builder.OwnsText(x => x.Text);
    }
}

public class TechGroupConfiguration : IEntityTypeConfiguration<TechGroup>
{
    public void Configure(EntityTypeBuilder<TechGroup> builder)
    {
        builder.Property(x => x.Slug).HasMaxLength(100);
        builder.HasIndex(x => x.Slug).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.OwnsText(x => x.Label);
    }
}
