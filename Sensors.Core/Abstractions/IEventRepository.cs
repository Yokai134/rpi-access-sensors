using Sensors.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Abstractions;

/// <summary>
/// Интерфейс для работы с логами событий в базе данных.
/// </summary>
public interface IEventRepository
{
    /// <summary>
    /// Сохранить событие прохода в базу данных.
    /// </summary>
    /// <param name="accessEvent">Объект события.</param>
    /// <param name="ct">Токен отмены операции.</param>
    Task AddAsync(AccessEvent accessEvent, CancellationToken ct = default);

    /// <summary>
    /// Получить всю историю событий.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция событий.</returns>
    Task<IEnumerable<AccessEvent>> GetAllAsync(CancellationToken ct = default);
}