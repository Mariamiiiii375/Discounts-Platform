using Discounts.API.Middleware;
using Discounts.API.Workers;
using Discounts.Application.Authentication;
using Discounts.Domain.Common.Contracts;
using Discounts.Infrastructure.Repositories;
using Discounts.Infrastructure.Services;
using Discounts.Persistence.Context;
using Discounts.Persistence.Seed;
using Microsoft.OpenApi.Models;
using Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureDbContext(builder.Configuration);

builder.Services.AddHealthChecks()
    .AddDbContextCheck<DiscountsDbContext>("database");
builder.Services.ConfigureJwtSettings(builder.Configuration);
builder.Services.ConfigureIdentity();
builder.Services.ConfigureJwtAuthentication(builder.Configuration);

builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

builder.Services.AddRepositories();

builder.Services.AddApplicationServices();

builder.Services.AddScoped<ICurrentUserContext, CurrentUserContext>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<DiscountsSeeder>();

builder.Services.AddHostedService<ReservationCleanupWorker>();
builder.Services.AddHostedService<OfferExpirationWorker>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Enter JWT token (e.g. Bearer eyJ...)",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DiscountsSeeder>();
    await seeder.SeedAsync();
}

app.MapHealthChecks("/health");

app.MapGet("/test-db", async (DiscountsDbContext db) =>
{
    try
    {
        var canConnect = await db.Database.CanConnectAsync();
        return Results.Ok(new { success = canConnect, message = "Connection successful!" });
    }
    catch (Exception ex)
    {
        return Results.Json(new { success = false, message = ex.Message }, statusCode: 500);
    }
})
.WithName("TestDatabaseConnection")
.WithOpenApi();

app.MapControllers();

app.Run();
