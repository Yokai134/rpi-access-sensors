using Serilog;
using Sensors.Api.DTO;
using Sensors.Core.Abstractions;
using Sensors.Core.Enums;
using Sensors.Core.Models;
using Sensors.Core.Services;
using Sensors.Core.Settings;
using Sensors.Infrastructure.Persistence;
using Sensors.Infrastructure.Sensors;


var builder = WebApplication.CreateBuilder(args);

// Настройка логирования Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/sensors.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

// Настройки и БД
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=sensors.db";
builder.Services.AddSingleton(new AccessSettings());
builder.Services.AddSingleton(new DatabaseInitializer(connectionString));
builder.Services.AddSingleton<IUserRepository>(sp => new SqliteUserRepository(connectionString));
builder.Services.AddSingleton<IEventRepository>(sp => new SqliteEventRepository(connectionString));

// Сервисы
builder.Services.AddSingleton<AccessService>();
builder.Services.AddSingleton<EventValidator>();
builder.Services.AddTransient<ISensor, SimulatedSensor>();

// Swagger и CORS
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().Initialize();
}

/// <summary>
/// Получить историю событий (с ФИО пользователей).
/// </summary>
/// <param name="repo">Репозиторий событий.</param>
/// <param name="userRepo">Репозиторий пользователей.</param>
/// <returns>Список событий.</returns>
app.MapGet("/api/events", async (IEventRepository repo, IUserRepository userRepo) =>
{
    var events = await repo.GetAllAsync();
    var dtos = new List<AccessEventLogDto>();

    foreach (var ev in events)
    {
        var user = ev.UserId.HasValue ? await userRepo.GetByIdAsync(ev.UserId.Value) : null;
        dtos.Add(new AccessEventLogDto
        {
            Id = ev.Id,
            Timestamp = ev.Timestamp,
            UserFullName = user?.FullName ?? "Неизвестный",
            DeviceId = ev.DeviceId,
            IsGranted = ev.IsGranted,
            Reason = ev.Reason.ToString()
        });
    }
    return Results.Ok(dtos);
}).WithTags("Events");

/// <summary>
/// Авторизация пользователя и выдача токена.
/// </summary>
/// <param name="req">DTO с логином и паролем.</param>
/// <param name="userRepo">Репозиторий для проверки пользователя в БД.</param>
/// <returns>Токен и данные пользователя, либо 401.</returns>
app.MapPost("/api/auth/login", async (LoginRequest req, IUserRepository userRepo) =>
{
    // Ищем пользователя по номеру карты
    var user = await userRepo.GetByCardNumberAsync(req.Login);

    // Если пользователь не найден или заблокирован - отказ
    if (user == null || !user.IsActive)
        return Results.Unauthorized();

    // Генерируем токен (в реальной системе здесь был бы JWT)
    var token = Guid.NewGuid().ToString();

    return Results.Ok(new LoginResponse
    {
        Token = token,
        FullName = user.FullName,
        Role = user.Role.ToString()
    });
}).WithTags("Auth");

/// <summary>
/// Добавить нового пользователя в базу данных (для тестов).
/// </summary>
/// <param name="user">Объект пользователя.</param>
/// <param name="repo">Репозиторий пользователей.</param>
/// <returns>Результат операции.</returns>
app.MapPost("/api/users", async (User user, IUserRepository repo) =>
{
    await repo.AddAsync(user);
    return Results.Ok(new { status = "created", id = user.Id });
}).WithTags("Users");

/// <summary>
/// Принять новое событие (с валидацией).
/// </summary>
/// <param name="req">DTO запроса.</param>
/// <param name="repo">Репозиторий событий.</param>
/// <param name="validator">Валидатор правил.</param>
/// <returns>Результат операции.</returns>
app.MapPost("/api/events", async (CreateAccessEventRequest req, IEventRepository repo, EventValidator validator) =>
{
    var ev = new AccessEvent
    {
        UserId = req.UserId,
        DeviceId = req.DeviceId,
        Type = (AccessType)req.Type,
        IsGranted = req.IsGranted,
        Reason = (DenialReason)req.Reason,
        Description = req.Description
    };

    var (isValid, error) = await validator.ValidateAsync(ev);
    if (!isValid) return Results.BadRequest(new { error });

    await repo.AddAsync(ev);
    return Results.Ok(new { id = ev.Id });
}).WithTags("Events");

app.Run();