using HelpDeskApi.Data;
using HelpDeskApi.Models;
using HelpDeskApi.Repositories;
using HelpDeskApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
    .AddEntityFrameworkStores<HelpDeskDbContext>();

// builder.Services.AddSingleton<ITicketRepository, InMemoryTicketRepository>();

builder.Services.AddScoped<ITicketRepository,EFCoreTicketRepository>();

builder.Services.AddScoped<TicketService>();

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
