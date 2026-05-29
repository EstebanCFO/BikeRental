using BikeRental.Application.UseCases.RegisterUser;
using Microsoft.EntityFrameworkCore;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Interfaces;
using BikeRental.Infrastructure.Persistence;
using BikeRental.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Base de datos ---
// Desarrollo local: SQLite (archivo bikerental.db en la carpeta de la API)
// Producción: cambiar a UseSqlServer con connection string en variables de entorno
builder.Services.AddDbContext<BikeRentalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Repositorios ---
builder.Services.AddScoped<IUserRepository, UserRepository>();

// --- Use Cases ---
builder.Services.AddScoped<RegisterUserHandler>();

// --- Password Hasher ---
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// --- API ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- CORS para frontend React (localhost:5173 = Vite dev server) ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("FrontendPolicy");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Exponer Program para tests de integración NUnit
public partial class Program { }
