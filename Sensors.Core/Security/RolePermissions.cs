using Sensors.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Security;

/// <summary>
/// Статический класс, управляющий матрицей прав доступа на основе ролей (RBAC).
/// </summary>
public static class RolePermissions
{
    /// <summary>
    /// Словарь, сопоставляющий роли и доступные им права.
    /// </summary>
    private static readonly Dictionary<Role, List<Permission>> Map = new()
    {
        // Студент: может зайти по карте и смотреть свои логи
        { Role.Student, new List<Permission> { Permission.ViewLogs, Permission.OpenDoor } },
        
        // Преподаватель: может управлять студентами (добавлять/блокировать)
        { Role.Teacher, new List<Permission> { Permission.ViewLogs, Permission.OpenDoor, Permission.ManageUsers } },
        
        // Админ: может всё, включая настройку системы
        { Role.Admin, new List<Permission> { Permission.ViewLogs, Permission.OpenDoor, Permission.ManageUsers, Permission.ManageSystem } },
        
        // Заблокированный: ничего не может
        { Role.Blocked, new List<Permission>() }
    };

    /// <summary>
    /// Проверяет, имеет ли указанная роль определенное право.
    /// </summary>
    /// <param name="role">Роль пользователя.</param>
    /// <param name="permission">Проверяемое право.</param>
    /// <returns>True, если право есть, иначе False.</returns>
    public static bool HasPermission(Role role, Permission permission)
    {
        return Map.TryGetValue(role, out var permissions) && permissions.Contains(permission);
    }
}