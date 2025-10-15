using DentalSystemDomain.Common;
using DentalSystemApplication.Services.Repositories;
using DentalSystemInfraestructure.Data;
using DentalSystemInfraestructure.Repositories;
using DentalSystemApi.Middlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using DentalSystemApplication.UseCases.Identity;
using DentalSystemApplication.UseCases.Odontologos;
using Audit.Core;
using DentalSystemApplication.UseCases.TipoDocumentoUseCase;
using DentalSystemApplication.UseCases.PacientesUseCase;
using DentalSystemApplication.UseCases.CitasUseCase;
using DentalSystemApplication.UseCases.HorarioUseCase;

var builder = WebApplication.CreateBuilder(args);

// Servicios base

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuración de base de datos

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<DatabaseContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
}
else
{
    builder.Services.AddDbContext<DatabaseContext>(options =>
        options.UseSqlServer(AppConfig.DatabaseConnectionString));
}

// Configuración de Identity

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequiredUniqueChars = 1;
});

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<DatabaseContext>()
    .AddDefaultTokenProviders();

// CORS para conectar con un frontend

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Configuración de Autenticación (JWT)

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

// Inyección de dependencias (Repositorios)

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IRepositorio, Repositorio>();

// Inyección de dependencias (Casos de uso)

builder.Services.AddScoped<LoginUseCase>();
builder.Services.AddScoped<OdontologoUseCase>();
builder.Services.AddScoped<TipoDocumentoUseCase>();
builder.Services.AddScoped<PacientesUseCase>();
builder.Services.AddScoped<CitaUseCase>();
builder.Services.AddScoped<HorarioUseCase>();

// Configuración adicional

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddTransient<GlobalExceptionHandler>();

Configuration.Setup().UseNullProvider();

// Build & Pipeline

var app = builder.Build();

// Swagger solo en desarrollo

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// CORS

app.UseCors("AllowFrontend");

// Seguridad

app.UseAuthentication();
app.UseAuthorization();

//app.UseMiddleware<GlobalExceptionHandler>();

app.MapControllers();

app.Run();
