using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Abstractions;

/// <summary>
/// Интерфейс для управления транзакциями и репозиториями (Unit of Work).
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Репозиторий для работы с пользователями.</summary>
    IUserRepository Users { get; }

    /// <summary>Репозиторий для работы с событиями.</summary>
    IEventRepository Events { get; }

    /// <summary>
    /// Сохранить все изменения в базу данных.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Количество затронутых записей.</returns>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}