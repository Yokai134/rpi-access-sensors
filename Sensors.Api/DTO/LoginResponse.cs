namespace Sensors.Api.DTO;

/// <summary>
/// DTO-ответ при успешной авторизации.
/// </summary>
public class LoginResponse
{
    /// <summary>Уникальный токен доступа (Guid).</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>ФИО пользователя.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Роль пользователя (Student, Teacher, Admin).</summary>
    public string Role { get; set; } = string.Empty;
}