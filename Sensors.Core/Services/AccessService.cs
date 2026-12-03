using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Sensors.Core.Models;

namespace Sensors.Core.Services;

/// <summary>
/// Сервис проверки правил доступа (бизнес-логика).
/// </summary>
public class AccessService
{
    /// <summary>
    /// Проверяет, можно ли пустить пользователя в указанное время.
    /// </summary>
    /// <param name="user">Объект пользователя.</param>
    /// <param name="requestTime">Время запроса на проход.</param>
    /// <returns>True, если доступ разрешен.</returns>
    public bool CanAccess(User user, DateTime requestTime)
    {
        // Заглушка, логику (время + роли) напишем завтра
        return true;
    }
}