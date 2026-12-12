using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Models;

/// <summary>
/// Сущность "Устройство" (дверь, турникет, шлагбаум).
/// </summary>
public class Device
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Тип устройства (0 - Дверь, 1 - Турникет, 2 - Шлагбаум).
    /// </summary>
    public int Type { get; set; } = 0;
}
