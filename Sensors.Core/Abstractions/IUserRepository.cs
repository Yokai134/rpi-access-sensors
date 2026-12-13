using Sensors.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Abstractions;

/// <summary>
/// Интерфейс для работы с пользователями в базе данных.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Найти пользователя по номеру его карты.
    /// </summary>
    /// <param name="cardNumber">Номер карты.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Найденный пользователь или null.</returns>
    Task<User?> GetByCardNumberAsync(string cardNumber, CancellationToken ct = default);

    /// <summary>
    /// Найти пользователя по его уникальному идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Найденный пользователь или null.</returns>
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Добавить нового пользователя в базу данных.
    /// </summary>
    /// <param name="user">Объект пользователя.</param>
    /// <param name="ct">Токен отмены операции.</param>
    Task AddAsync(User user, CancellationToken ct = default);

    /// <summary>
    /// Получить список всех пользователей (для админки).
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default);
}