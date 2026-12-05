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
/// Репозиторий для работы с историей проходов в базе данных.
/// </summary>
public class SqliteEventRepository : IEventRepository
{
    private readonly string _connectionString;
    public SqliteEventRepository(string connectionString) => _connectionString = connectionString;

    /// <summary>
    /// Сохраняет факт прохода (успешный или нет) в базу данных.
    /// </summary>
    public async Task AddAsync(AccessEvent accessEvent, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"INSERT INTO AccessEvents (Id, Timestamp, UserId, DeviceId, Type, IsGranted, Reason, Description) 
                    VALUES (@Id, @Timestamp, @UserId, @DeviceId, @Type, @IsGranted, @Reason, @Description)";

        // SQLite не понимает некоторые типы C#, поэтому приводим их к строкам/числам
        await connection.ExecuteAsync(sql, new
        {
            accessEvent.Id,
            Timestamp = accessEvent.Timestamp.ToString("O"),
            UserId = accessEvent.UserId?.ToString(),
            DeviceId = accessEvent.DeviceId.ToString(),
            Type = (int)accessEvent.Type,
            IsGranted = accessEvent.IsGranted ? 1 : 0,
            Reason = (int)accessEvent.Reason,
            accessEvent.Description
        });
    }

    /// <summary>
    /// Возвращает всю историю проходов (для отображения на сайте).
    /// </summary>
    public async Task<IEnumerable<AccessEvent>> GetAllAsync(CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        return await connection.QueryAsync<AccessEvent>("SELECT * FROM AccessEvents ORDER BY Timestamp DESC");
    }
}