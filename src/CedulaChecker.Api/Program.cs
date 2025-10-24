using System.Text.Json;
using CedulaChecker.Api.Data;
using CedulaChecker.Api.Services;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Configuration
var configuration = builder.Configuration;

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(configuration.GetSection("Redis").GetValue<string>("ConnectionString") ?? "localhost:6379"));

// JWT Authentication
var jwtSection = configuration.GetSection("Jwt");
var jwtKey = jwtSection.GetValue<string>("Key") ?? "REPLACE_WITH_A_LONG_RANDOM_KEY";
var issuer = jwtSection.GetValue<string>("Issuer") ?? "CedulaChecker";
var audience = jwtSection.GetValue<string>("Audience") ?? "CedulaCheckerUsers";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddSingleton<JwtTokenService>();

// Hangfire (SQL Server storage)
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
    {
        PrepareSchemaIfNecessary = true,
        SchemaName = configuration.GetSection("Hangfire").GetValue<string>("Schema") ?? "hangfire"
    }));
builder.Services.AddHangfireServer();

// App services
// Use Google OCR adapter by default (requires GOOGLE_APPLICATION_CREDENTIALS env var set)
builder.Services.AddScoped<IOcrAdapter, GoogleOcrAdapter>();
builder.Services.AddScoped<ICedulaParser, CedulaParser>();
builder.Services.AddScoped<IExternalVerificationClient, ExternalVerificationClient>();
builder.Services.AddScoped<UploadProcessor>();

// Make sure authentication middleware is available
builder.Services.AddAuthorization();

// Configure options
builder.Services.Configure<StorageOptions>(configuration.GetSection("Storage"));
builder.Services.Configure<ExternalProviderOptions>(configuration.GetSection("ExternalProvider"));

var app = builder.Build();

// Ensure storage folder exists
var storagePath = app.Configuration.GetSection("Storage").GetValue<string>("BasePath") ?? "Storage";
Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, storagePath));

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Hangfire dashboard (basic, no auth in scaffold)
app.UseHangfireDashboard();

app.Run();
