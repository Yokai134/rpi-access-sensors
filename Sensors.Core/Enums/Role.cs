using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Enums;

/// <summary>
/// Роли пользователей в системе контроля доступа.
/// </summary>
public enum Role
{
    /// <summary>Студент. Может проходить через турникет и смотреть свои логи.</summary>
    Student,

    /// <summary>Преподаватель. Может проходить, смотреть логи и управлять доступом студентов.</summary>
    Teacher,

    /// <summary>Администратор. Имеет полный доступ к системе и оборудованию.</summary>
    Admin,

    /// <summary>Заблокированный пользователь. Доступ запрещен.</summary>
    Blocked
}
