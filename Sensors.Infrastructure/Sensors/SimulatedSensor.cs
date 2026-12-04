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
/// Эмулятор считывателя карт. Генерирует случайные события прохода.
/// </summary>
public class SimulatedSensor : ISensor
{
    private readonly ILogger<SimulatedSensor> _logger;
    private readonly AccessSettings _settings;
    private readonly Random _random = new();

    /// <summary>
    /// Инициализирует эмулятор сенсора.
    /// </summary>
    /// <param name="logger">Логгер для вывода информации.</param>
    /// <param name="settings">Настройки с ID двери.</param>
    public SimulatedSensor(ILogger<SimulatedSensor> logger, AccessSettings settings)
    {
        _logger = logger;
        _settings = settings;
    }

    /// <summary>
    /// Асинхронно генерирует событие прохода.
    /// Пока базы данных нет, возвращает случайный результат (50/50).
    /// </summary>
    public async Task<AccessEvent> ReadAsync(AccessType type, CancellationToken ct = default)
    {
        // Имитация задержки чтения карты
        await Task.Delay(300, ct);

        // Случайное решение (пока без базы)
        var isGranted = _random.Next(2) == 1;

        var accessEvent = new AccessEvent
        {
            // Временно случайный ID. Позже будет ID из базы данных.
            UserId = Guid.NewGuid(),

            // ID двери берем из настроек
            DeviceId = _settings.MainDoorId,

            Type = type,
            IsGranted = isGranted,
            Reason = isGranted ? DenialReason.None : DenialReason.NoCard,
            Description = isGranted ? "Успешный проход" : "Карта не найдена"
        };

        _logger.LogInformation(
            "Событие прохода: {IsGranted}. Дверь: {DeviceId}",
            accessEvent.IsGranted,
            accessEvent.DeviceId);

        return accessEvent;
    }
}
