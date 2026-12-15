using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;
using AlincaSoftApi.Abstractions.InternalService;
using AlincaSoftApi.Authorization;
using AlincaSoftApi.Concretes.ExternalService;
using AlincaSoftApi.Concretes.InternalService;
using AlincaSoftApi.Interceptors;
using AlincaSoftApi.Security;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;

namespace AlincaSoftApi.Extensions;

public static class ServicesRegistration
{
    public static void AddServices(this IServiceCollection services, ConfigurationManager configurations)
    {
        var tokenOptions = configurations.GetSection(TokenOptions.Section).Get<TokenOptions>() ?? new();
        if (Encoding.UTF8.GetByteCount(tokenOptions.SecretKey) < 32)
            throw new InvalidOperationException("Jwt:SecretKey configuration is required (at least 32 bytes).");

        //Database
        services.AddScoped<AuditableEntitySaveChangesInterceptor>();
        services.AddDbContext<AlincaSoftDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(
                configurations.GetConnectionString("DefaultConnection"),
                sql => sql.EnableRetryOnFailure()); // the database is remote: retry transient network errors
            options.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntitySaveChangesInterceptor>());
        });

        //Settings
        services.Configure<CloudinarySettings>(configurations.GetSection("CloudinarySettings"));
        services.Configure<TokenOptions>(configurations.GetSection(TokenOptions.Section));
        services.Configure<MailKitOptions>(configurations.GetSection(MailKitOptions.Section));

        //External Services
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IHasher, Hasher>();
        services.AddScoped<ITokenService, JWTService>();

        //Internal Services
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAboutService, AboutService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IContactInfoService, ContactInfoService>();
        services.AddScoped<IContactUsService, ContactUsService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IServiceService, ServiceService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IStatService, StatService>();
        services.AddScoped<IPartnerService, PartnerService>();
        services.AddScoped<IContentBlockService, ContentBlockService>();
        services.AddScoped<ITechGroupService, TechGroupService>();
        services.AddScoped<ISiteService, SiteService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IBlogService, BlogService>();
        services.AddScoped<ISeoService, SeoService>();

        //RateLimit
        services.AddRateLimiter(options =>
        {
            AddPerIpPolicy(options, RateLimitPolicies.Auth, 10);
            AddPerIpPolicy(options, RateLimitPolicies.Contact, 5);

            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                const string message = "Sorğu limiti aşıldı. Bir az sonra yenidən cəhd edin.";
                await context.HttpContext.Response.WriteAsJsonAsync(
                    Response<NoContent>.GetFailureResponse(message, [message], StatusCodes.Status429TooManyRequests), token);
            };
        });

        //Validation and mapping
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddFluentValidationAutoValidation();
        services.AddAutoMapper(cfg => { }, typeof(ServicesRegistration).Assembly);

        //Authentication
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.Zero,
                ValidIssuer = tokenOptions.Issuer,
                ValidAudience = tokenOptions.Audience,
                IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecretKey),
                NameClaimType = UserClaims.UserName,
                RoleClaimType = UserClaims.Role
            };
        });

        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.AdminOnly, policy =>
                policy.RequireClaim(UserClaims.Role, nameof(Roles.Admin)));

            options.AddPolicy(Policies.Staff, policy =>
                policy.RequireAssertion(context =>
                    context.User.HasClaim(UserClaims.Role, nameof(Roles.Admin)) ||
                    context.User.HasClaim(claim => claim.Type == UserClaims.Permission)));

            foreach (var permission in Permissions.All)
                options.AddPolicy(permission, policy =>
                    policy.Requirements.Add(new PermissionRequirement(permission)));
        });
    }

    private static void AddPerIpPolicy(RateLimiterOptions options, string policy, int permitsPerMinute) =>
        options.AddPolicy(policy, context => RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = permitsPerMinute, Window = TimeSpan.FromMinutes(1) }));
}
