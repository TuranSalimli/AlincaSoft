using AlincaSoftApi.Context;
using AlincaSoftApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.SeedData
{
    public static class ContactInfoSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AlincaSoftDbContext>();

            bool exists = await context.ContactInfos
                .AnyAsync(x => !x.IsDeleted);

            if (exists)
                return;

            var contactInfo = new ContactInfo
            {
                Id = Guid.NewGuid(),
                PhoneNumber = "+994XXXXXXXXX",
                Email = "info@example.com",
                Address = "Baku, Azerbaijan",
                Instagram = null,
                Facebook = null,
                LinkedIn = null,
                YouTube = null,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await context.ContactInfos.AddAsync(contactInfo);
            await context.SaveChangesAsync();
        }
    }
}
