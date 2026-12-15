using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AlincaSoftApi.Contexts;

public class AlincaSoftDbContext(DbContextOptions<AlincaSoftDbContext> options) : DbContext(options)
{
    public DbSet<ContactUs> ContactUss => Set<ContactUs>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<About> Abouts => Set<About>();
    public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectImage> ProjectImages => Set<ProjectImage>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Stat> Stats => Set<Stat>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<ContentBlock> ContentBlocks => Set<ContentBlock>();
    public DbSet<TechGroup> TechGroups => Set<TechGroup>();
    public DbSet<Blog> Blogs => Set<Blog>();
    public DbSet<SeoSettings> SeoSettings => Set<SeoSettings>();
    public DbSet<PageSeo> PageSeos => Set<PageSeo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AlincaSoftDbContext).Assembly);

        // Soft delete: deleted rows are hidden from every query unless IgnoreQueryFilters() is used.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(type => typeof(AuditableEntity).IsAssignableFrom(type.ClrType)))
        {
            var parameter = Expression.Parameter(entityType.ClrType, "entity");
            var notDeleted = Expression.Not(Expression.Property(parameter, nameof(AuditableEntity.IsDeleted)));
            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(Expression.Lambda(notDeleted, parameter));
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    private sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        value => value,
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
