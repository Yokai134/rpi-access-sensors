using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using Microsoft.Data.Sqlite;
using Sensors.Core.Abstractions;
using Sensors.Core.Enums;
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
        // Получаем сырые данные, чтобы избежать ошибки Dapper с Guid
        var rawUser = await connection.QueryFirstOrDefaultAsync(
            "SELECT * FROM Users WHERE CardNumber = @CardNumber LIMIT 1", new { CardNumber = cardNumber });

        if (rawUser == null) return null;

        return MapToUser(rawUser);
    }

    /// <summary>
    /// Ищет пользователя по ID.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Пользователь или null.</returns>
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        var rawUser = await connection.QueryFirstOrDefaultAsync(
            "SELECT * FROM Users WHERE Id = @Id COLLATE NOCASE LIMIT 1", new { Id = id.ToString() });

        if (rawUser == null) return null;

        return MapToUser(rawUser);
    }

    /// <summary>
    /// Получить всех пользователей.
    /// </summary>
    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        var rawUsers = await connection.QueryAsync("SELECT * FROM Users");

        var users = new List<User>();
        foreach (var raw in rawUsers)
        {
            users.Add(MapToUser(raw));
        }
        return users;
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
            "INSERT INTO Users (Id, FullName, CardNumber, Role, IsActive) VALUES (@Id, @FullName, @CardNumber, @Role, @IsActive)",
            new
            {
                Id = user.Id.ToString(),
                user.FullName,
                user.CardNumber,
                Role = (int)user.Role,
                IsActive = user.IsActive ? 1 : 0
            });
    }

    /// <summary>
    /// Преобразует сырые данные из SQLite в объект User (ручная конвертация).
    /// </summary>
    private User MapToUser(dynamic raw)
    {
        return new User
        {
            Id = Guid.Parse((string)raw.Id),
            FullName = (string)raw.FullName,
            CardNumber = (string)raw.CardNumber,
            Role = (Role)Convert.ToInt32(raw.Role),
            IsActive = Convert.ToInt32(raw.IsActive) == 1
        };
    }
}