namespace AlincaSoftApi.Extensions;

public static class OriginExtension
{
    public static IServiceCollection AddAllowedOrigins(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                      ?? ["https://alinca-soft-landing.vercel.app", "https://admin-alincasoft.vercel.app", "http://localhost:5173"];

        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

        return services;
    }
}
