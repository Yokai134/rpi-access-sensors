namespace Sensors.Api.DTO;

/// <summary>
/// DTO-ответ при успешной авторизации.
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// Guid пользователя
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>Уникальный токен доступа (Guid).</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>ФИО пользователя.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Роль пользователя (0 - Student, 1 - Teacher, 2 - Admin, 3 - Blocked).
    /// </summary>
    public int Role { get; set; }
}