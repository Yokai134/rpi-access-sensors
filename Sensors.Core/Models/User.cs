using Sensors.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Models;

/// <summary>
/// Представляет пользователя системы контроля доступа.
/// </summary>
public class User
{
    /// <summary>Уникальный идентификатор пользователя.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Полное имя пользователя (ФИО).</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Номер RFID-карты, привязанной к пользователю.</summary>
    public string CardNumber { get; set; } = string.Empty;

    /// <summary>Роль пользователя в системе.</summary>
    public Role Role { get; set; } = Role.Student;

    /// <summary>Флаг активности. Если false — доступ запрещен.</summary>
    public bool IsActive { get; set; } = true;
}
