using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;
using Sensors.Core.Abstractions;
using Sensors.Core.Enums;
using Sensors.Core.Models;
using Sensors.Core.Settings;

namespace Sensors.Infrastructure.Sensors;

/// <summary>
/// Эмулятор считывателя. Делает вид, что читает карту, и ищет юзера в базе.
/// </summary>
public class SimulatedSensor : ISensor
{
    private readonly ILogger<SimulatedSensor> _logger;
    private readonly AccessSettings _settings;
    private readonly IUserRepository _userRepository;
    private readonly Random _random = new();

    public SimulatedSensor(ILogger<SimulatedSensor> logger, AccessSettings settings, IUserRepository userRepository)
    {
        _logger = logger;
        _settings = settings;
        _userRepository = userRepository;
    }

    public async Task<AccessEvent> ReadAsync(AccessType type, CancellationToken ct = default)
    {
        await Task.Delay(300, ct);

        // Имитируем, что считалась карта "12345" (или "99999" - несуществующая)
        var cardNumber = _random.Next(2) == 1 ? "12345" : "99999";

        // Ищем юзера в базе по номеру карты
        var user = await _userRepository.GetByCardNumberAsync(cardNumber, ct);

        var accessEvent = new AccessEvent
        {
            UserId = user?.Id, // Если нашли - реальный ID, если нет - null
            DeviceId = _settings.MainDoorId,
            Type = type,
            IsGranted = user != null, // Пропускаем только если нашли в базе
            Reason = user != null ? DenialReason.None : DenialReason.NoCard,
            Description = user != null ? "Успешный проход" : $"Неизвестная карта: {cardNumber}"
        };

        _logger.LogInformation("Событие: {IsGranted}. Карта: {CardNumber}", accessEvent.IsGranted, cardNumber);
        return accessEvent;
    }
}