namespace Sensors.Api.DTO;

/// <summary>
/// DTO-запрос на открытие двери.
/// </summary>
public class AccessRequestDto
{
    /// <summary>ID пользователя, для которого открываем дверь (опционально).</summary>
    public Guid? UserId { get; set; }

    /// <summary>ID двери, которую нужно открыть.</summary>
    public Guid DeviceId { get; set; }
}