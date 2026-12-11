using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using backend.Auth;
using backend.Data;
using backend.Exceptions;
using backend.Models;
using backend.Services;
using backend.Stores;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000");

// Строгий режим валидации моделей через DataAnnotations + [ApiController]
builder.Services
    .AddControllers(options =>
    {
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = false;
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = false;
        options.InvalidModelStateResponseFactory = context =>
        {
            var problemDetails = new ValidationProblemDetails(context.ModelState)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Ошибка проверки полей",
                Detail = "Проверьте корректность и обязательность переданных полей."
            };
            return new BadRequestObjectResult(problemDetails);
        };
    });

// Глобальный обработчик исключений без дублирующего middleware
builder.Services.AddProblemDetails(o =>
{
    o.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
    };
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// CORS для фронтенда Vue 3 (http://localhost:5173)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5173", "http://127.0.0.1:5173"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Настройка JWT (ключ читается из dotnet user-secrets или переменной окружения JWT__SIGNINGKEY — не в Git)
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey))
{
    jwtOptions.SigningKey = Environment.GetEnvironmentVariable("JWT__SIGNINGKEY") ?? string.Empty;
}

var usingEphemeralKey = false;
if (jwtOptions.SigningKey.Length < 32)
{
    if (builder.Environment.IsDevelopment())
    {
        // Если ключ не задан в локальной среде разработки, генерируется случайный одноразовый ключ в памяти
        jwtOptions.SigningKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        usingEphemeralKey = true;
    }
    else
    {
        throw new InvalidOperationException(
            "Не задан ключ подписи JWT (Jwt:SigningKey / JWT__SIGNINGKEY длиной не менее 32 символов).");
    }
}

builder.Services.AddSingleton(jwtOptions);
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

// Официальный PasswordHasher из ASP.NET Core Identity (PBKDF2 с криптографической солью)
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Единый способ аутентификации — стандартный JWT в заголовке Authorization: Bearer <token>
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Требуется аутентификация",
                    Detail = "Передайте действующий JWT-токен в заголовке Authorization: Bearer <token>."
                });
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "Доступ запрещён",
                    Detail = "У вашей учётной записи недостаточно прав для выполнения этого действия."
                });
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TaskControl API (ПАО «Таттелеком» — ЕЦУиМС)",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Введите JWT-токен, полученный из POST /api/auth/login (формат: Bearer <token>)",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Строка подключения читается по ключу ConnectionStrings:Default из user-secrets или переменных окружения
var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = Environment.GetEnvironmentVariable("CONNECTIONSTRINGS__DEFAULT")
        ?? "Host=localhost;Port=5432;Database=course_assignments;Username=postgres";
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Слой Store и сервис бизнес-логики через DI
builder.Services.AddScoped<IAssignmentStore, EfAssignmentStore>();
builder.Services.AddScoped<IUserStore, EfUserStore>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    if (usingEphemeralKey)
    {
        logger.LogWarning("Jwt:SigningKey не задан в user-secrets; используется временный ключ в памяти для Development.");
    }

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

    try
    {
        await db.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        logger.LogWarning(
            "Database migration skipped on startup (tables may already exist from schema.sql); error={ErrorType}; message={Message}",
            ex.GetType().Name,
            ex.Message);
    }

    try
    {
        await DbSeeder.SeedIfEmptyAsync(db, passwordHasher);
    }
    catch (Exception ex)
    {
        logger.LogWarning(
            "Database seed failed on startup; error={ErrorType}; message={Message}",
            ex.GetType().Name,
            ex.Message);
    }
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
