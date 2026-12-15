using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlincaSoftApi.Configurations
{
    public class BlogConfiguration : IEntityTypeConfiguration<Blog>
    {
        public void Configure(EntityTypeBuilder<Blog> builder)
        {
            builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

            builder.Property(x => x.Subtitle)
                .IsRequired(false)
                .HasMaxLength(300);

            builder.Property(x => x.Description)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            builder.OwnsText(x => x.ImageAlt);

            builder.Property(x => x.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);
        }
    }
}
