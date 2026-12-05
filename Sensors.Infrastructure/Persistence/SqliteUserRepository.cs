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
/// Репозиторий для работы с пользователями в базе данных.
/// </summary>
public class SqliteUserRepository : IUserRepository
{
    private readonly string _connectionString;
    public SqliteUserRepository(string connectionString) => _connectionString = connectionString;

    /// <summary>
    /// Ищет пользователя по номеру его карты (для проверки доступа).
    /// </summary>
    public async Task<User?> GetByCardNumberAsync(string cardNumber, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        // Dapper автоматически маппит колонки из БД в свойства класса User
        var sql = "SELECT * FROM Users WHERE CardNumber = @CardNumber LIMIT 1";
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { CardNumber = cardNumber });
    }

    /// <summary>
    /// Добавляет нового пользователя в базу (например, при зачислении).
    /// </summary>
    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "INSERT INTO Users (Id, FullName, CardNumber, Role, IsActive) VALUES (@Id, @FullName, @CardNumber, @Role, @IsActive)";
        await connection.ExecuteAsync(sql, user);
    }
}
