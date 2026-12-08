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
/// Репозиторий для работы с логами событий в базе данных SQLite.
/// </summary>
public class SqliteEventRepository : IEventRepository
{
    private readonly string _connectionString;

    public SqliteEventRepository(string connectionString) => _connectionString = connectionString;

    /// <summary>
    /// Сохраняет событие прохода в базу данных.
    /// </summary>
    public async Task AddAsync(AccessEvent accessEvent, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"INSERT INTO AccessEvents (Id, Timestamp, UserId, DeviceId, Type, IsGranted, Reason, Description) 
                    VALUES (@Id, @Timestamp, @UserId, @DeviceId, @Type, @IsGranted, @Reason, @Description)";

        await connection.ExecuteAsync(sql, new
        {
            Id = accessEvent.Id.ToString(),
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
    /// Возвращает историю событий с учетом фильтров и пагинации.
    /// </summary>
    public async Task<IEnumerable<AccessEvent>> GetAllAsync(DateTime? dateFrom = null, bool? granted = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);

        // Базовый запрос
        var sql = "SELECT * FROM AccessEvents WHERE 1=1";

        // Добавляем фильтры
        if (dateFrom.HasValue)
            sql += " AND Timestamp >= @DateFrom";
        if (granted.HasValue)
            sql += " AND IsGranted = @Granted";

        // Сортировка и пагинация
        sql += " ORDER BY Timestamp DESC LIMIT @PageSize OFFSET @Offset";

        var offset = (page - 1) * pageSize;

        var rawEvents = await connection.QueryAsync(sql, new
        {
            DateFrom = dateFrom?.ToString("O"),
            Granted = granted.HasValue ? (granted.Value ? 1 : 0) : (int?)null,
            PageSize = pageSize,
            Offset = offset
        });

        var events = new List<AccessEvent>();
        foreach (var row in rawEvents)
        {
            events.Add(new AccessEvent
            {
                Id = Guid.Parse((string)row.Id),
                Timestamp = DateTime.Parse((string)row.Timestamp),
                UserId = string.IsNullOrEmpty((string)row.UserId) ? null : Guid.Parse((string)row.UserId),
                DeviceId = Guid.Parse((string)row.DeviceId),
                Type = (AccessType)Convert.ToInt32(row.Type),
                IsGranted = Convert.ToInt32(row.IsGranted) == 1,
                Reason = (DenialReason)Convert.ToInt32(row.Reason),
                Description = (string)row.Description
            });
        }

        return events;
    }
}