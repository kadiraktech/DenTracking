using System.Text;
using DenTracking.Api.Options;
using DenTracking.Api.Services;
using DenTracking.Business.Extensions;
using DenTracking.Business.Options;
using DenTracking.Data.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
const string connectionStringName = "DefaultConnection";
const string devCorsPolicy = "DevCors";

var connectionString = builder.Configuration.GetConnectionString(connectionStringName)
    ?? throw new InvalidOperationException($"Connection string '{connectionStringName}' is missing.");

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt configuration is missing.");
var smtpOptions = builder.Configuration.GetSection("Smtp").Get<SmtpSettings>() ?? new SmtpSettings();

if (string.IsNullOrWhiteSpace(jwtOptions.Key) || jwtOptions.Key.Length < 32)
{
    throw new InvalidOperationException("Jwt:Key must be configured and at least 32 characters.");
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DenTrackingDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddBusinessLayer();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy(devCorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.Logger.LogInformation(
        "SMTP settings loaded. Host:{Host} Port:{Port} EnableSsl:{EnableSsl} From:{FromEmail}",
        smtpOptions.Host,
        smtpOptions.Port,
        smtpOptions.EnableSsl,
        MaskEmail(smtpOptions.FromEmail));
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors(devCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () =>
    Results.Content(
        "<html><body><h2>DenTracking API</h2><p>Open <a href=\"/swagger\">Swagger UI</a>.</p></body></html>",
        "text/html"));

app.Run();

static string MaskEmail(string? email)
{
    if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
    {
        return "***";
    }

    var parts = email.Split('@', 2);
    if (parts[0].Length <= 2)
    {
        return $"**@{parts[1]}";
    }

    return $"{parts[0][0]}***{parts[0][^1]}@{parts[1]}";
}
