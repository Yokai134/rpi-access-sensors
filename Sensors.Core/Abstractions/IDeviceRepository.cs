using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Sensors.Core.Models;

namespace Sensors.Core.Abstractions;

/// <summary>
/// Интерфейс для работы с устройствами (дверями).
/// </summary>
public interface IDeviceRepository
{
    /// <summary>
    /// Получить список всех устройств.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Коллекция устройств.</returns>
    Task<IEnumerable<Device>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Добавить новое устройство.
    /// </summary>
    /// <param name="device">Объект устройства.</param>
    /// <param name="ct">Токен отмены.</param>
    Task AddAsync(Device device, CancellationToken ct = default);
}
