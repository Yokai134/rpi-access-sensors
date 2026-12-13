using Serilog;
using Sensors.Api.DTO;
using Sensors.Core.Abstractions;
using Sensors.Core.Enums;
using Sensors.Core.Models;
using Sensors.Core.Security;
using Sensors.Core.Services;
using Sensors.Core.Settings;
using Sensors.Infrastructure.Persistence;
using Sensors.Infrastructure.Sensors;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration().WriteTo.Console().WriteTo.File("logs/sensors.txt", rollingInterval: RollingInterval.Day).CreateLogger();
builder.Host.UseSerilog();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=sensors.db";
builder.Services.AddSingleton(new AccessSettings());
builder.Services.AddSingleton(new DatabaseInitializer(connectionString));
builder.Services.AddSingleton<IUserRepository>(sp => new SqliteUserRepository(connectionString));
builder.Services.AddSingleton<IEventRepository>(sp => new SqliteEventRepository(connectionString));
builder.Services.AddSingleton<IDeviceRepository>(sp => new SqliteDeviceRepository(connectionString));
builder.Services.AddSingleton<ISessionRepository>(sp => new SqliteSessionRepository(connectionString));
builder.Services.AddSingleton<AccessService>();
builder.Services.AddTransient<ISensor, SimulatedSensor>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

builder.Services.AddHttpClient("Actuator", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Actuator"] ?? "https://localhost:7002");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { ServerCertificateCustomValidationCallback = (_, _, _, _) => true });

var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseCors("AllowAll");

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().Initialize();

/// <summary>
/// Middleware авторизации. Извлекает UserId из токена и помещает в HttpContext.Items.
/// </summary>
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/swagger") ||
        context.Request.Path.StartsWithSegments("/api/auth/login") ||
        context.Request.Path.StartsWithSegments("/api/auth/logout"))
    {
        await next();
        return;
    }

    var token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (string.IsNullOrEmpty(token))
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsJsonAsync(new { error = "Требуется авторизация" });
        return;
    }

    var sessionRepo = context.RequestServices.GetRequiredService<ISessionRepository>();
    var userId = await sessionRepo.GetUserIdByTokenAsync(token);

    if (!userId.HasValue)
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsJsonAsync(new { error = "Невалидный или истёкший токен" });
        return;
    }

    context.Items["UserId"] = userId.Value;
    await next();
});

/// <summary>
/// Авторизация и создание сессии.
/// </summary>
app.MapPost("/api/auth/login", async (LoginRequest req, IUserRepository userRepo, ISessionRepository sessionRepo) =>
{
    var user = await userRepo.GetByCardNumberAsync(req.Login);
    if (user == null || !user.IsActive) return Results.Unauthorized();

    var token = Guid.NewGuid().ToString();
    await sessionRepo.CreateAsync(token, user.Id, DateTime.UtcNow.AddHours(24));

    return Results.Ok(new LoginResponse { UserId = user.Id, Token = token, FullName = user.FullName, Role = (int)user.Role });
}).WithTags("Auth");

/// <summary>
/// Завершение сессии пользователя (Логаут).
/// </summary>
app.MapPost("/api/auth/logout", async (HttpContext context, ISessionRepository sessionRepo) =>
{
    var token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (!string.IsNullOrEmpty(token)) await sessionRepo.DeleteAsync(token);
    return Results.Ok(new { status = "logged_out" });
}).WithTags("Auth");

/// <summary>
/// Получить список устройств, доступных текущему пользователю.
/// Фильтрация происходит по роли через RolePermissions.CanAccessDevice.
/// </summary>
/// <param name="context">HTTP-контекст для получения UserId из токена.</param>
/// <param name="repo">Репозиторий устройств.</param>
/// <param name="userRepo">Репозиторий пользователей для проверки роли.</param>
/// <returns>Отфильтрованный список устройств.</returns>
app.MapGet("/api/devices/list", async (HttpContext context, IDeviceRepository repo, IUserRepository userRepo) =>
{
    var currentUserId = (Guid)context.Items["UserId"]!;
    var currentUser = await userRepo.GetByIdAsync(currentUserId);
    if (currentUser == null) return Results.Unauthorized();

    var allDevices = await repo.GetAllAsync();
    var allowedDevices = allDevices.Where(d => RolePermissions.CanAccessDevice(currentUser.Role, d)).ToList();
    return Results.Ok(allowedDevices);
}).WithTags("Devices");

/// <summary>
/// Получить историю событий.
/// </summary>
app.MapGet("/api/events", async (HttpContext context, IEventRepository repo, IUserRepository userRepo, DateTime? dateFrom, bool? granted, int page = 1, int pageSize = 20) =>
{
    var currentUserId = (Guid)context.Items["UserId"]!;
    var currentUser = await userRepo.GetByIdAsync(currentUserId);
    if (currentUser == null) return Results.Unauthorized();

    Guid? filterUserId = currentUser.Role == Role.Admin ? null : currentUserId;
    var events = await repo.GetAllAsync(dateFrom, granted, page, pageSize);
    var dtos = new List<AccessEventLogDto>();

    foreach (var ev in events)
    {
        if (filterUserId.HasValue && ev.UserId != filterUserId) continue;
        var user = ev.UserId.HasValue ? await userRepo.GetByIdAsync(ev.UserId.Value) : null;
        dtos.Add(new AccessEventLogDto { Id = ev.Id, Timestamp = ev.Timestamp, UserFullName = user?.FullName ?? "Неизвестный", DeviceId = ev.DeviceId, IsGranted = ev.IsGranted, Reason = ev.Reason.ToString() });
    }
    return Results.Ok(dtos);
}).WithTags("Events");

/// <summary>
/// Запрос на открытие двери.
/// </summary>
app.MapPost("/api/access/request", async (AccessRequestDto req, HttpContext context, IHttpClientFactory httpClientFactory, IUserRepository userRepo, IEventRepository eventRepo, AccessService accessService) =>
{
    var requesterId = (Guid)context.Items["UserId"]!;
    var requester = await userRepo.GetByIdAsync(requesterId);
    if (requester == null) return Results.Unauthorized();

    if (!RolePermissions.HasPermission(requester.Role, Permission.OpenDoor))
    {
        await eventRepo.AddAsync(new AccessEvent { UserId = requesterId, DeviceId = req.DeviceId, Type = AccessType.Api, IsGranted = false, Reason = DenialReason.NoPermission });
        return Results.Forbid();
    }

    Guid targetUserId = (req.UserId != null && req.UserId != Guid.Empty) ? req.UserId.Value : requesterId;
    var targetUser = await userRepo.GetByIdAsync(targetUserId);

    if (targetUser == null || !targetUser.IsActive)
    {
        await eventRepo.AddAsync(new AccessEvent { UserId = targetUserId, DeviceId = req.DeviceId, Type = AccessType.Api, IsGranted = false, Reason = DenialReason.Blocked });
        return Results.BadRequest(new { error = "Пользователь не найден или заблокирован" });
    }

    if (!accessService.CanAccess(targetUser, DateTime.UtcNow))
    {
        await eventRepo.AddAsync(new AccessEvent { UserId = targetUserId, DeviceId = req.DeviceId, Type = AccessType.Api, IsGranted = false, Reason = DenialReason.OutOfHours });
        return Results.BadRequest(new { error = "Вне рабочего времени" });
    }

    try
    {
        var token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var client = httpClientFactory.CreateClient("Actuator");
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        var response = await client.PostAsJsonAsync("/api/open", new { UserId = targetUserId, DeviceId = req.DeviceId });

        if (!response.IsSuccessStatusCode) return Results.Problem("Ошибка при открытии двери в Actuator");

        await eventRepo.AddAsync(new AccessEvent { UserId = targetUserId, DeviceId = req.DeviceId, Type = AccessType.Api, IsGranted = true, Reason = DenialReason.None, Description = "Удаленное открытие" });
        return Results.Ok(new { status = "opened" });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Ошибка связи: {ex.Message}");
    }
}).WithTags("Access");

/// <summary>
/// Создать новую дверь.
/// </summary>
app.MapPost("/api/devices/create", async (Device device, HttpContext context, IDeviceRepository repo, IUserRepository userRepo) =>
{
    var currentUserId = (Guid)context.Items["UserId"]!;
    var currentUser = await userRepo.GetByIdAsync(currentUserId);
    if (currentUser == null || !RolePermissions.HasPermission(currentUser.Role, Permission.ManageSystem)) return Results.Forbid();

    // Генерируем новый ID на сервере, чтобы избежать конфликта UNIQUE
    device.Id = Guid.NewGuid();

    await repo.AddAsync(device);
    return Results.Ok(new { status = "created", id = device.Id });
}).WithTags("Devices");

/// <summary>
/// Создать пользователя. 
/// </summary>
app.MapPost("/api/users", async (User user, HttpContext context, IUserRepository repo, IUserRepository userRepo) =>
{
    var currentUserId = (Guid)context.Items["UserId"]!;
    var currentUser = await userRepo.GetByIdAsync(currentUserId);
    if (currentUser == null || !RolePermissions.HasPermission(currentUser.Role, Permission.ManageUsers)) return Results.Forbid();

    await repo.AddAsync(user);
    return Results.Ok(new { status = "created", id = user.Id });
}).WithTags("Users");

/// <summary>
/// Получить список пользователей.
/// </summary>
app.MapGet("/api/users", async (HttpContext context, IUserRepository userRepo) =>
{
    var currentUserId = (Guid)context.Items["UserId"]!;
    var currentUser = await userRepo.GetByIdAsync(currentUserId);

    if (currentUser == null || !RolePermissions.HasPermission(currentUser.Role, Permission.ManageUsers))
        return Results.Forbid();

    var users = await userRepo.GetAllAsync();
    return Results.Ok(users);
}).WithTags("Users");

app.Run();

public partial class Program;