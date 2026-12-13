using Microsoft.Extensions.Logging;
using Sensors.Core.Abstractions;
using Sensors.Core.Enums;
using Sensors.Core.Models;
using Sensors.Core.Security;
using Sensors.Core.Services;
using Sensors.Core.Settings;

namespace Sensors.Infrastructure.Sensors;

/// <summary>
/// Эмулятор считывателя с полной проверкой бизнес-правил.
/// Реализует требование №6 (проверка правил прохода при физическом считывании).
/// </summary>
public class SimulatedSensor : ISensor
{
    private readonly ILogger<SimulatedSensor> _logger;
    private readonly AccessSettings _settings;
    private readonly IUserRepository _userRepository;
    private readonly AccessService _accessService;
    private readonly Random _random = new();

    /// <summary>
    /// Инициализирует эмулятор считывателя с внедрением сервиса проверки прав.
    /// </summary>
    public SimulatedSensor(ILogger<SimulatedSensor> logger, AccessSettings settings, IUserRepository userRepository, AccessService accessService)
    {
        _logger = logger;
        _settings = settings;
        _userRepository = userRepository;
        _accessService = accessService;
    }

    /// <summary>
    /// Считывает данные и проверяет бизнес-правила доступа (активность, расписание, права).
    /// </summary>
    /// <param name="type">Тип считывателя (Rfid, FaceId, Button).</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Объект события доступа с результатом проверки.</returns>
    public async Task<AccessEvent> ReadAsync(AccessType type, CancellationToken ct = default)
    {
        await Task.Delay(300, ct);
        var cardNumber = _random.Next(2) == 1 ? "12345" : "99999";
        var user = await _userRepository.GetByCardNumberAsync(cardNumber, ct);

        var accessEvent = new AccessEvent
        {
            UserId = user?.Id,
            DeviceId = _settings.MainDoorId,
            Type = type,
            IsGranted = false,
            Reason = DenialReason.UnknownError
        };

        if (user == null)
        {
            accessEvent.Reason = DenialReason.NoCard;
            accessEvent.Description = $"Неизвестная карта: {cardNumber}";
        }
        else
        {
            if (!_accessService.CanAccess(user, DateTime.UtcNow))
            {
                accessEvent.Reason = DenialReason.OutOfHours;
                accessEvent.Description = "Вне рабочего времени или пользователь заблокирован";
            }
            else if (!RolePermissions.HasPermission(user.Role, Permission.OpenDoor))
            {
                accessEvent.Reason = DenialReason.NoPermission;
                accessEvent.Description = $"Роль {user.Role} не имеет права OpenDoor";
            }
            else
            {
                accessEvent.IsGranted = true;
                accessEvent.Reason = DenialReason.None;
                accessEvent.Description = "Успешный проход";
            }
        }

        _logger.LogInformation("Событие: {IsGranted}. Карта: {CardNumber}. Причина: {Reason}", accessEvent.IsGranted, cardNumber, accessEvent.Reason);
        return accessEvent;
    }
}