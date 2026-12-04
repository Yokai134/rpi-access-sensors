using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Sensors.Core.Models;
using Sensors.Core.Enums;
using Sensors.Core.Settings;

namespace Sensors.Core.Services;

/// <summary>
/// Сервис проверки правил доступа (бизнес-логика).
/// </summary>
public class AccessService
{
    private readonly AccessSettings _settings;

    /// <summary>
    /// Инициализирует сервис проверки доступа.
    /// </summary>
    /// <param name="settings">Настройки с расписанием ролей.</param>
    public AccessService(AccessSettings settings)
    {
        _settings = settings;
    }

    /// <summary>
    /// Проверяет, можно ли пустить пользователя в указанное время.
    /// </summary>
    /// <param name="user">Объект пользователя.</param>
    /// <param name="requestTime">Время запроса.</param>
    /// <returns>True, если доступ разрешен.</returns>
    public bool CanAccess(User user, DateTime requestTime)
    {
        // 1. Проверка активности пользователя
        if (!user.IsActive || user.Role == Role.Blocked)
        {
            return false;
        }

        // 2. Получаем расписание для роли из настроек
        if (!_settings.RoleSchedules.TryGetValue(user.Role, out var schedule))
        {
            return false; // Нет расписания - нет доступа
        }

        // 3. Проверка рабочего времени
        var time = requestTime.Hour;
        return time >= schedule.StartHour && time < schedule.EndHour;
    }
}