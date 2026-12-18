namespace AlincaSoftApi.Extensions;

public static class OriginExtension
{
    public static IServiceCollection AddAllowedOrigins(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                      ?? ["https://alincasoft.com", "https://admin.alincasoft.com", "http://localhost:5173"];

        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

        return services;
    }
}
