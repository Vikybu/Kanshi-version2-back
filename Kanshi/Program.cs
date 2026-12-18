
using Kanshi.Data;
using Kanshi.Data.Seeders;
using Kanshi.Repositories;
using Kanshi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<KanshiDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("Svelte", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Services
builder.Services.AddControllers();
builder.Services.AddScoped<UsersRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RawMaterialRepository>();
builder.Services.AddScoped<RawMaterialService>();
builder.Services.AddScoped<FinalProductService>();
builder.Services.AddScoped<FinalProductRepository>();
builder.Services.AddScoped<MachineService>();
builder.Services.AddScoped<MachineRepository>();
builder.Services.AddScoped<ProductionOrderService>();
builder.Services.AddScoped<ProductionOrderRepository>();

// JWT
var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException(
        "La clé JWT est introuvable dans la configuration."
    );
}

Console.WriteLine("Clé JWT chargée correctement.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            ),

            RoleClaimType = System.Security.Claims.ClaimTypes.Role
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Middleware
app.UseCors("Svelte");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
