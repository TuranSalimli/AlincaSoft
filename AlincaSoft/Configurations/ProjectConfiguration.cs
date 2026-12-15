using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlincaSoftApi.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(p => p.Subtitle)
            .IsRequired()
            .HasMaxLength(1024);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.Slug)
            .IsRequired()
            .HasMaxLength(100);

        // Rows without a slug yet (before the startup backfill) do not collide.
        builder.HasIndex(p => p.Slug).IsUnique().HasFilter("[IsDeleted] = 0 AND [Slug] <> ''");

        builder.OwnsText(p => p.MetaTitle);
        builder.OwnsText(p => p.MetaDescription);
        builder.OwnsText(p => p.ImageAlt);

        builder.Property(p => p.Link)
            .HasMaxLength(500);

        builder.Property(p => p.ImageUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Projects)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.ProjectImages)
            .WithOne(pi => pi.Project)
            .HasForeignKey(pi => pi.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
