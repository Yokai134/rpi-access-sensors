using System;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;
using Sensors.Core.Abstractions;

namespace Sensors.Infrastructure.Persistence;

/// <summary>
/// Репозиторий для работы с сессиями в SQLite.
/// </summary>
public class SqliteSessionRepository : ISessionRepository
{
    private readonly string _connectionString;

    public SqliteSessionRepository(string connectionString) => _connectionString = connectionString;

    /// <summary>
    /// Создать новую сессию.
    /// </summary>
    public async Task CreateAsync(string token, Guid userId, DateTime expiresAt, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.ExecuteAsync(
            "INSERT INTO Sessions (Token, UserId, CreatedAt, ExpiresAt) VALUES (@Token, @UserId, @CreatedAt, @ExpiresAt)",
            new
            {
                Token = token,
                UserId = userId.ToString(), // Сохраняем как строку
                CreatedAt = DateTime.UtcNow.ToString("O"),
                ExpiresAt = expiresAt.ToString("O")
            });
    }

    /// <summary>
    /// Получить ID пользователя по токену (если токен валиден и не истёк).
    /// </summary>
    public async Task<Guid?> GetUserIdByTokenAsync(string token, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        var rawSession = await connection.QueryFirstOrDefaultAsync(
            "SELECT UserId FROM Sessions WHERE Token = @Token AND ExpiresAt > @Now LIMIT 1",
            new { Token = token, Now = DateTime.UtcNow.ToString("O") });

        if (rawSession == null || rawSession.UserId == null)
            return null;

        return Guid.Parse((string)rawSession.UserId);
    }

    /// <summary>
    /// Удалить сессию (logout).
    /// </summary>
    public async Task DeleteAsync(string token, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.ExecuteAsync("DELETE FROM Sessions WHERE Token = @Token", new { Token = token });
    }
}