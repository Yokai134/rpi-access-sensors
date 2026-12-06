namespace Sensors.Api.DTO;

/// <summary>
/// DTO для отдачи лога на дашборд (содержит ФИО вместо ID).
/// </summary>
public class AccessEventLogDto
{
    /// <summary>Уникальный идентификатор события.</summary>
    public Guid Id { get; set; }

    /// <summary>Дата и время события.</summary>
    public DateTime Timestamp { get; set; }

    /// <summary>ФИО пользователя.</summary>
    public string UserFullName { get; set; } = "Неизвестный";

    /// <summary>Идентификатор двери.</summary>
    public Guid DeviceId { get; set; }

    /// <summary>Успешность прохода.</summary>
    public bool IsGranted { get; set; }

    /// <summary>Причина отказа в виде строки.</summary>
    public string Reason { get; set; } = string.Empty;
}