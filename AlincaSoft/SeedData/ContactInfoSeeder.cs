using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.SeedData;

public static class ContactInfoSeeder
{
    public static async Task SeedAsync(AlincaSoftDbContext context)
    {
        if (await context.ContactInfos.AnyAsync())
            return;

        context.ContactInfos.Add(new ContactInfo
        {
            PhoneNumber = "+994000000000",
            Email = "info@alincasoft.az",
            Address = "Bakı, Azərbaycan"
        });
        await context.SaveChangesAsync();
    }
}
