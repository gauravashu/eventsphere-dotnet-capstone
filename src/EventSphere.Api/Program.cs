using System.Text;
using EventSphere.Api.Data;
using EventSphere.Api.Models;
using EventSphere.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<TokenService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Auto-apply migrations & seed initial demo data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Users.Any())
    {
        var admin = new User { FullName = "XYZ Super Admin", Email = "admin@xyzevents.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), Role = "SuperAdmin" };
        var organiser = new User { FullName = "Priya Organiser", Email = "organiser@xyzevents.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Org@123"), Role = "EventOrganiser" };
        var participant = new User { FullName = "Rahul Participant", Email = "user@xyzevents.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"), Role = "Participant" };
        db.Users.AddRange(admin, organiser, participant);
        db.SaveChanges();

        db.Events.AddRange(
            new Event
            {
                Title = ".NET & Azure Cloud Summit 2026",
                Description = "Hands-on technical conference on ASP.NET Core, microservices, and Azure cloud deployment.",
                Category = "Conference",
                Location = "Auditorium A, Bhopal",
                EventDate = DateTime.UtcNow.AddDays(10),
                Capacity = 50,
                Status = "Published",
                OrganiserId = organiser.Id
            },
            new Event
            {
                Title = "AI & Full-Stack Hackathon",
                Description = "24-hour rapid prototyping hackathon for internal engineering teams.",
                Category = "Hackathon",
                Location = "Innovation Lab 2",
                EventDate = DateTime.UtcNow.AddDays(18),
                Capacity = 2,
                Status = "Published",
                OrganiserId = organiser.Id
            }
        );
        db.SaveChanges();
    }
}

app.UseCors("AllowAll");
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }));

app.Run();
