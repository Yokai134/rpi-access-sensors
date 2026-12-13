using Sensors.Core.Enums;
using Sensors.Core.Models;
using System.Collections.Generic;
using System.Linq;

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
        { Role.Student, new List<Permission> { Permission.ViewLogs, Permission.OpenDoor } },
        { Role.Teacher, new List<Permission> { Permission.ViewLogs, Permission.OpenDoor, Permission.ManageUsers } },
        { Role.Admin, new List<Permission> { Permission.ViewLogs, Permission.OpenDoor, Permission.ManageUsers, Permission.ManageSystem } },
        { Role.Blocked, new List<Permission>() }
    };

    /// <summary>
    /// Проверяет наличие базового права у роли.
    /// </summary>
    /// <param name="role">Роль пользователя.</param>
    /// <param name="permission">Проверяемое право.</param>
    /// <returns>True, если право есть, иначе False.</returns>
    public static bool HasPermission(Role role, Permission permission)
    {
        return Map.TryGetValue(role, out var permissions) && permissions.Contains(permission);
    }

    /// <summary>
    /// Проверяет доступность конкретного устройства для роли.
    /// </summary>
    /// <param name="role">Роль пользователя.</param>
    /// <param name="device">Объект устройства.</param>
    /// <returns>True, если доступ к устройству разрешен.</returns>
    /// <remarks>
    /// Логика фильтрации:
    /// - Admin видит все двери.
    /// - Student не видит двери типа 1 (Серверная) и типа 2 (Админская).
    /// - Teacher не видит двери типа 2 (Админская).
    /// </remarks>
    public static bool CanAccessDevice(Role role, Device device)
    {
        if (role == Role.Admin) return true;
        if (role == Role.Blocked) return false;
        if (role == Role.Student && (device.Type == 1 || device.Type == 2)) return false;
        if (role == Role.Teacher && device.Type == 2) return false;
        return true;
    }
}