using AlincaSoftApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlincaSoftApi.Configuration
{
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
}