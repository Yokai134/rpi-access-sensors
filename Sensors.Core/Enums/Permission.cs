using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Enums;

/// <summary>
/// Права доступа к функциям системы.
/// </summary>
public enum Permission
{
    /// <summary>Просмотр логов проходов.</summary>
    ViewLogs,

    /// <summary>Удаленное открытие двери.</summary>
    OpenDoor,

    /// <summary>Управление пользователями (добавление, блокировка).</summary>
    ManageUsers,

    /// <summary>Управление настройками системы и оборудованием.</summary>
    ManageSystem
}
