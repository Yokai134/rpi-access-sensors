using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Sensors.Core.Enums;

namespace Sensors.Core.Settings;

/// <summary>
/// Настройки правил доступа и идентификаторы устройств.
/// </summary>
public class AccessSettings
{
    /// <summary>
    /// Идентификатор основной двери (MainDoor).
    /// В реальной системе здесь был бы список всех дверей.
    /// </summary>
    public Guid MainDoorId { get; set; } = Guid.Parse("11111111-1111-1111-1111-111111111111");

    /// <summary>
    /// Словарь с расписанием доступа для каждой роли (в часах).
    /// </summary>
    public Dictionary<Role, (int StartHour, int EndHour)> RoleSchedules { get; set; } = new()
    {
        { Role.Student, (8, 17) }, // Студенты: с 8 до 17
        { Role.Teacher, (8, 20) }, // Преподаватели: с 8 до 20
        { Role.Admin, (0, 24) },   // Админы: круглосуточно
        { Role.Blocked, (0, 0) }   // Заблокированные: никогда
    };
}