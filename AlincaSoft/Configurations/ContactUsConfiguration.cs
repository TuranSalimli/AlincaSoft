using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlincaSoftApi.Configurations;

public class ContactUsConfiguration : IEntityTypeConfiguration<ContactUs>
{
    public void Configure(EntityTypeBuilder<ContactUs> builder)
    {
        builder.Property(x => x.Company).HasMaxLength(200);
        builder.Property(x => x.Budget).HasMaxLength(100);
        builder.HasIndex(x => new { x.Status, x.CreatedAt });
    }
}
