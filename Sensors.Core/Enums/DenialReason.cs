using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Enums;

/// <summary>
/// Причина отказа в доступе.
/// </summary>
public enum DenialReason
{
    /// <summary>Отказа нет, доступ разрешен.</summary>
    None,

    /// <summary>Карта не найдена в базе данных.</summary>
    NoCard,

    /// <summary>Попытка прохода вне рабочего времени.</summary>
    OutOfHours,

    /// <summary>Пользователь заблокирован.</summary>
    Blocked,

    /// <summary>У роли пользователя нет необходимых прав.</summary>
    NoPermission,

    /// <summary>Системная ошибка (например, сбой оборудования).</summary>
    UnknownError
}