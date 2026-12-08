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
    /// Получить историю событий с фильтрацией и пагинацией.
    /// </summary>
    /// <param name="dateFrom">Фильтр по дате (начало периода).</param>
    /// <param name="granted">Фильтр по статусу (true - только пропущенные, false - только отказы, null - все).</param>
    /// <param name="page">Номер страницы (начиная с 1).</param>
    /// <param name="pageSize">Количество записей на странице.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция событий.</returns>
    Task<IEnumerable<AccessEvent>> GetAllAsync(DateTime? dateFrom = null, bool? granted = null, int page = 1, int pageSize = 20, CancellationToken ct = default);
}
