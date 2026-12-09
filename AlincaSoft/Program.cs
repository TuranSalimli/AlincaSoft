using System.Text.Json;
using System.Text.Json.Serialization;
using AlincaSoftApi.Extensions;
using AlincaSoftApi.Middlewares;
using AlincaSoftApi.SeedData;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(options =>
    {
        options.Filters.Add<ValidateModelFilter>();
        // Required fields are checked by FluentValidation, which returns localized messages.
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        options.AllowInputFormatterExceptionMessages = false; // do not leak type names to clients
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAllowedOrigins(builder.Configuration);

builder.Services.AddServices(builder.Configuration);

builder.Services.AddSwaggerConfiguration();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseRouting();
app.UseCors();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<SecurityStampValidationMiddleware>();
app.UseMiddleware<UserDeactivationMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseSwagger();
//app.UseSwaggerUI();

app.MapControllers();

await DatabaseInitializer.InitializeAsync(app.Services, app.Configuration);

app.Run();
