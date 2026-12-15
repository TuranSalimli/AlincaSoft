using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlincaSoftApi.Configurations;

public class PartnerConfiguration : IEntityTypeConfiguration<Partner>
{
    public void Configure(EntityTypeBuilder<Partner> builder)
    {
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.LogoUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.OwnsText(x => x.LogoAlt);

        builder.Property(x => x.Website)
            .HasMaxLength(500);
    }
}
