using AlincaSoftApi.Context;
using AlincaSoftApi.Entities;
using AlincaSoftApi.SeedData;
using AlincaSoftApi.Services.Implements.External;
using AlincaSoftApi.Services.Implements.External.Authentication;
using AlincaSoftApi.Services.Implements.Internal;
using AlincaSoftApi.Services.Interfaces.External;
using AlincaSoftApi.Services.Interfaces.Internal;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AlincaSoftDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.Configure<CloudinarySettings>(
    builder.Configuration.GetSection("CloudinarySettings"));
builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssembly(
    typeof(Program).Assembly);



builder.Services.AddScoped<IContactUsService, ContactUsService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAboutService, AboutService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IContactInfoService, ContactInfoService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProjectService, ProjectService>();



builder.Services.AddScoped<JwtTokenService>();
if (string.IsNullOrWhiteSpace(builder.Configuration["Jwt:SecretKey"]))
    throw new InvalidOperationException("Jwt:SecretKey configuration is required.");
builder.Services.AddAuthentication("Bearer")
    .AddScheme<AuthenticationSchemeOptions, JwtAuthenticationHandler>("Bearer", _ => { });
builder.Services.AddAuthorization();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
    app.UseSwagger();
    app.UseSwaggerUI();

//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await ContactInfoSeeder.SeedAsync(app.Services);
await UserSeeder.SeedAsync(app.Services, app.Configuration);


app.Run();
