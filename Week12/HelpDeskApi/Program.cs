using System.Text;
using HelpDeskApi.Data;
using HelpDeskApi.Models;
using HelpDeskApi.Repositories;
using HelpDeskApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<HelpDeskDbContext>(options =>
options.UseSqlServer(
    builder.Configuration.GetConnectionString("HelpDesk")
));

builder.Services
    .AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddSignInManager()
    .AddEntityFrameworkStores<HelpDeskDbContext>();

// builder.Services.AddSingleton<ITicketRepository, InMemoryTicketRepository>();

var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];
var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience) ||
    string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException(
        "JWT yapılandırması eksik. Issuer, Audience ve Key gereklidir.");
}

var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key en az 32 byte uzunluğunda olmalıdır.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(keyBytes),

                ValidateLifetime = true,

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanManageTickets", policy =>
        policy.RequireRole(Roles.Agent, Roles.Admin));

    options.AddPolicy("CanDeleteTickets", policy =>
        policy.RequireRole(Roles.Admin));
});

builder.Services.AddScoped<ITicketRepository, EFCoreTicketRepository>();

var prioritySuggester = builder.Configuration["PrioritySuggester"] ?? "Keyword";
switch (prioritySuggester)
{
    case "Keyword":
        builder.Services.AddSingleton<IPrioritySuggestionService, KeywordPrioritySuggestionService>();

        break;
    case "Fake":
        builder.Services.AddSingleton<IPrioritySuggestionService, FakePrioritySuggestionService>();
        break;

    case "Failing":
        builder.Services.AddSingleton<
            IPrioritySuggestionService,
            FailingPrioritySuggestionService>();
        break;

    default:
        throw new InvalidOperationException(
            $"Geçersiz PrioritySuggester değeri: {prioritySuggester}. " +
            "Geçerli değerler: Keyword, Fake, Failing.");
}

builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<JwtTokenService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    await DatabaseInitializer.InitializeAsync(app.Services);
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
