namespace Sensors.Api.DTO;

/// <summary>
/// DTO-запрос от сенсора на создание нового события.
/// </summary>
public class CreateAccessEventRequest
{
    /// <summary>ID пользователя (если карта известна).</summary>
    public Guid? UserId { get; set; }

    /// <summary>ID двери.</summary>
    public Guid DeviceId { get; set; }

    /// <summary>Тип доступа (Rfid, FaceId и т.д.).</summary>
    public int Type { get; set; }

    /// <summary>Флаг: пустили или нет.</summary>
    public bool IsGranted { get; set; }

    /// <summary>Причина отказа (если IsGranted = false).</summary>
    public int Reason { get; set; }

    /// <summary>Дополнительное текстовое описание.</summary>
    public string? Description { get; set; }
}