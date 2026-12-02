using Sensors.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Models;

/// <summary>
/// Событие попытки доступа (лог прохода).
/// </summary>
public class AccessEvent
{
    /// <summary>Уникальный идентификатор события.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Дата и время попытки доступа.</summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>Идентификатор пользователя. Может быть null, если карта неизвестна.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Идентификатор устройства (двери), где произошло событие.</summary>
    public Guid? DeviceId { get; set; }

    /// <summary>Тип доступа (карта, лицо, кнопка, API).</summary>
    public AccessType Type { get; set; }

    /// <summary>Флаг успешности прохода (true — пустили).</summary>
    public bool IsGranted { get; set; }

    /// <summary>Причина отказа (если IsGranted = false).</summary>
    public DenialReason Reason { get; set; }

    /// <summary>Дополнительное описание (например, "Неизвестная карта 999").</summary>
    public string? Description { get; set; }

    /// <summary>Навигационное свойство для получения данных пользователя.</summary>
    public User? User { get; set; }
}
