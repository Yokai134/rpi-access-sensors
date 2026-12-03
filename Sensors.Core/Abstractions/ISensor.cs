using Sensors.Core.Enums;
using Sensors.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Abstractions;

/// <summary>
/// Универсальный интерфейс для устройств считывания (карты, лица, кнопки).
/// </summary>
public interface ISensor
{
    /// <summary>
    /// Асинхронно считывает данные и возвращает событие доступа.
    /// </summary>
    /// <param name="type">Тип считывателя (Rfid, FaceId, Button).</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Объект события доступа.</returns>
    Task<AccessEvent> ReadAsync(AccessType type, CancellationToken ct = default);
}