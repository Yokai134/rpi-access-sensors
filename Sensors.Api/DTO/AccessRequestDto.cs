namespace Sensors.Api.DTO;

/// <summary>
/// DTO-запрос на открытие двери.
/// </summary>
public class AccessRequestDto
{
    /// <summary>ID пользователя.</summary>
    public Guid UserId { get; set; }
}