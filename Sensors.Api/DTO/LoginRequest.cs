namespace Sensors.Api.DTO;

/// <summary>
/// DTO-запрос на авторизацию пользователя в системе.
/// </summary>
public class LoginRequest
{
    /// <summary>Логин пользователя (в нашем случае — номер карты).</summary>
    public string Login { get; set; } = string.Empty;

    /// <summary>Пароль (для MVP можно использовать любой).</summary>
    public string Password { get; set; } = string.Empty;
}
