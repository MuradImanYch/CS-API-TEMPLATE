using CS_PROJ_TEST_NEW.Data;
using CS_PROJ_TEST_NEW.Services.Auth;
using CS_PROJ_TEST_NEW.Services.Teams;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Load .env
Env.Load();

// Make .env available via IConfiguration too
builder.Configuration.AddEnvironmentVariables();

// ===== DB (Windows Auth) =====
var dbServer = Environment.GetEnvironmentVariable("DB_SERVER");
var dbName = Environment.GetEnvironmentVariable("DB_NAME");

if (string.IsNullOrWhiteSpace(dbServer) || string.IsNullOrWhiteSpace(dbName))
    throw new Exception("DB_SERVER or DB_NAME not given in .env");

var csb = new SqlConnectionStringBuilder
{
    DataSource = dbServer,
    InitialCatalog = dbName,
    IntegratedSecurity = true,
    Encrypt = true,
    TrustServerCertificate = true
};

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(csb.ConnectionString));

// ===== JWT =====
var jwtSecret = builder.Configuration["JWT_SECRET"];
if (string.IsNullOrWhiteSpace(jwtSecret))
    throw new Exception("JWT_SECRET not given in .env");

var jwtKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = jwtKey,

            ValidateIssuer = !string.IsNullOrWhiteSpace(builder.Configuration["JWT_ISSUER"]),
            ValidIssuer = builder.Configuration["JWT_ISSUER"],

            ValidateAudience = !string.IsNullOrWhiteSpace(builder.Configuration["JWT_AUDIENCE"]),
            ValidAudience = builder.Configuration["JWT_AUDIENCE"],

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

// ===== Controllers + Swagger =====
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CS_PROJ_TEST_NEW API", Version = "v1" });

    // JWT button in Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new List<string>()
        }
    });
});

// ===== DI (Services) =====
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<ITeamService, TeamService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// IMPORTANT ORDER
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
