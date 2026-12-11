using backend.Data;
using backend.Exceptions;
using backend.Security;
using backend.Services;
using backend.Stores;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000");

// Issue 5.3: строгий режим валидации моделей через DataAnnotations + [ApiController]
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

// Issue 4.2: глобальный обработчик ошибок без дублирующего middleware
builder.Services.AddProblemDetails(o =>
{
    o.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
    };
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Issue 1.8: настройка CORS для сквозных запросов с фронтенда Vue 3 (http://localhost:5173)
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

// Issue 1.4, 3.2, 5.2: аутентификация и авторизация по ролям Manager / Executor / Viewer
builder.Services.AddSingleton<ITokenService, HmacTokenService>();
builder.Services
    .AddAuthentication(BearerTokenAuthOptions.DefaultScheme)
    .AddScheme<BearerTokenAuthOptions, BearerTokenAuthHandler>(
        BearerTokenAuthOptions.DefaultScheme, _ => { });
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
        Description = "Введите Bearer-токен (из POST /api/auth/login или учебный токен: dev-manager / dev-executor / dev-viewer)",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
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

// Issue 4.1: регистрация слоя Store (IAssignmentStore, IUserStore) и бизнес-сервиса через DI
builder.Services.AddScoped<IAssignmentStore, EfAssignmentStore>();
builder.Services.AddScoped<IUserStore, EfUserStore>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        await DbSeeder.SeedIfEmptyAsync(db);
    }
    catch (Exception ex)
    {
        logger.LogWarning(
            "Database migration/seed skipped or failed on startup; error={ErrorType}; message={Message}",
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
