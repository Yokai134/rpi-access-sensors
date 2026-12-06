using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using Microsoft.Data.Sqlite;
using Sensors.Core.Abstractions;
using Sensors.Core.Models;

namespace Sensors.Infrastructure.Persistence;

/// <summary>
/// Реализация репозитория пользователей для SQLite.
/// </summary>
public class SqliteUserRepository : IUserRepository
{
    private readonly string _connectionString;

    public SqliteUserRepository(string connectionString) => _connectionString = connectionString;

    /// <summary>
    /// Ищет пользователя по номеру карты.
    /// </summary>
    /// <param name="cardNumber">Номер карты.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Пользователь или null.</returns>
    public async Task<User?> GetByCardNumberAsync(string cardNumber, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        return await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE CardNumber = @CardNumber LIMIT 1", new { CardNumber = cardNumber });
    }

    /// <summary>
    /// Ищет пользователя по ID.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Пользователь или null.</returns>
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        return await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Id = @Id LIMIT 1", new { Id = id.ToString() });
    }

    /// <summary>
    /// Добавляет пользователя в базу.
    /// </summary>
    /// <param name="user">Объект пользователя.</param>
    /// <param name="ct">Токен отмены.</param>
    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.ExecuteAsync(
            "INSERT INTO Users (Id, FullName, CardNumber, Role, IsActive) VALUES (@Id, @FullName, @CardNumber, @Role, @IsActive)", user);
    }
}
