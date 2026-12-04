using AlincaSoftApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.Context
{
    public class AlincaSoftDbContext : DbContext
    {
        public AlincaSoftDbContext(   
            DbContextOptions<AlincaSoftDbContext> options)
            : base(options)
        {
        }

        public DbSet<ContactUs> ContactUss { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<ContactInfo> ContactInfos { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectImage> ProjectImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AlincaSoftDbContext).Assembly);
        }
    }
}
