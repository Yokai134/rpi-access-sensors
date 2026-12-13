using System;
using System.Threading;
using System.Threading.Tasks;

namespace Sensors.Core.Abstractions;

/// <summary>
/// Интерфейс для работы с сессиями пользователей.
/// </summary>
public interface ISessionRepository
{
    /// <summary>
    /// Создать новую сессию с токеном.
    /// </summary>
    /// <param name="token">Токен доступа.</param>
    /// <param name="userId">ID пользователя.</param>
    /// <param name="expiresAt">Время истечения сессии.</param>
    /// <param name="ct">Токен отмены.</param>
    Task CreateAsync(string token, Guid userId, DateTime expiresAt, CancellationToken ct = default);

    /// <summary>
    /// Получить ID пользователя по токену.
    /// </summary>
    /// <param name="token">Токен доступа.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>ID пользователя или null, если токен невалиден.</returns>
    Task<Guid?> GetUserIdByTokenAsync(string token, CancellationToken ct = default);

    /// <summary>
    /// Удалить сессию (logout).
    /// </summary>
    /// <param name="token">Токен для удаления.</param>
    /// <param name="ct">Токен отмены.</param>
    Task DeleteAsync(string token, CancellationToken ct = default);
}