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
builder.Services.AddSingleton<IDeviceRepository>(sp => new SqliteDeviceRepository(connectionString));

// Сервисы
builder.Services.AddSingleton<AccessService>();
builder.Services.AddSingleton<EventValidator>();
builder.Services.AddTransient<ISensor, SimulatedSensor>();

// Swagger и CORS
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// Регистрируем HttpClient для связи с Actuator
builder.Services.AddHttpClient("Actuator", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Actuator"] ?? "https://localhost:7002");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
});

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
        UserId = user.Id,
        Token = token,
        FullName = user.FullName,
        Role = (int)user.Role // <--- ИЗМЕНЕНИЕ ЗДЕСЬ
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
/// Получить историю событий (с фильтрацией по пользователю, дате, статусу и пагинацией).
/// </summary>
/// <param name="repo">Репозиторий событий.</param>
/// <param name="userRepo">Репозиторий пользователей.</param>
/// <param name="userId">ID пользователя (если передан - показываем только его события).</param>
/// <param name="dateFrom">Фильтр по дате (опционально).</param>
/// <param name="granted">Фильтр по статусу (опционально).</param>
/// <param name="page">Номер страницы (по умолчанию 1).</param>
/// <param name="pageSize">Размер страницы (по умолчанию 20).</param>
/// <returns>Список событий.</returns>
app.MapGet("/api/events", async (IEventRepository repo, IUserRepository userRepo, Guid? userId, DateTime? dateFrom, bool? granted, int page = 1, int pageSize = 20) =>
{
    // Получаем события с учетом пагинации и фильтров из базы
    var events = await repo.GetAllAsync(dateFrom, granted, page, pageSize);
    var dtos = new List<AccessEventLogDto>();

    foreach (var ev in events)
    {
        // Если передан userId (студент), фильтруем (показываем только его события)
        if (userId.HasValue && ev.UserId != userId) continue;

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
/// Запрос на открытие двери с Дашборда (по ID пользователя).
/// </summary>
/// <param name="userId">ID пользователя, запрашивающего доступ.</param>
/// <param name="httpClientFactory">Фабрика для отправки команды в Actuator.</param>
/// <param name="userRepo">Репозиторий пользователей.</param>
/// <param name="eventRepo">Репозиторий событий.</param>
/// <returns>Результат операции.</returns>
app.MapPost("/api/access/request", async (AccessRequestDto req, IHttpClientFactory httpClientFactory, IUserRepository userRepo, IEventRepository eventRepo, HttpContext context) =>
{
    var token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

    var user = await userRepo.GetByIdAsync(req.UserId);
    if (user == null || !user.IsActive)
        return Results.BadRequest(new { error = "Доступ запрещен" });

    try
    {
        var client = httpClientFactory.CreateClient("Actuator");
        client.DefaultRequestHeaders.Authorization =
          new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        var response = await client.PostAsJsonAsync("/api/open", new { UserId = user.Id });

        if (!response.IsSuccessStatusCode)
            return Results.Problem("Ошибка при открытии двери в Actuator");

        var ev = new AccessEvent
        {
            UserId = user.Id,
            DeviceId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Type = AccessType.Api,
            IsGranted = true,
            Reason = DenialReason.None,
            Description = "Удаленное открытие с Дашборда"
        };
        await eventRepo.AddAsync(ev);

        return Results.Ok(new { status = "opened" });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Ошибка связи: {ex.Message}");
    }
}).WithTags("Access");

/// <summary>
/// Получить список всех устройств (дверей).
/// </summary>
/// <param name="repo">Репозиторий устройств.</param>
/// <returns>Список устройств в формате JSON.</returns>
app.MapGet("/api/devices/list", async (IDeviceRepository repo) =>
    Results.Ok(await repo.GetAllAsync())).WithTags("Devices");

/// <summary>
/// Создать новое устройство (дверь).
/// </summary>
/// <param name="device">Объект устройства (ID, Name, Type).</param>
/// <param name="repo">Репозиторий устройств.</param>
/// <returns>Результат создания с ID устройства.</returns>
app.MapPost("/api/devices/create", async (Device device, IDeviceRepository repo) =>
{
    await repo.AddAsync(device);
    return Results.Ok(new { status = "created", id = device.Id });
}).WithTags("Devices");

app.Run();

public partial class Program { }