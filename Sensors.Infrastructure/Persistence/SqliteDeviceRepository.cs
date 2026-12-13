using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;
using Sensors.Core.Abstractions;
using Sensors.Core.Models;

namespace Sensors.Infrastructure.Persistence;

/// <summary>
/// Репозиторий для работы с устройствами в SQLite.
/// </summary>
public class SqliteDeviceRepository : IDeviceRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Инициализирует репозиторий устройств.
    /// </summary>
    /// <param name="connectionString">Строка подключения к SQLite.</param>
    public SqliteDeviceRepository(string connectionString) => _connectionString = connectionString;

    /// <summary>
    /// Получить список всех устройств.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Коллекция устройств.</returns>
    public async Task<IEnumerable<Device>> GetAllAsync(CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        // Ручной маппинг через dynamic: Dapper не конвертирует TEXT в Guid
        var rawDevices = await connection.QueryAsync("SELECT * FROM Devices");
        var devices = new List<Device>();
        foreach (var raw in rawDevices)
        {
            devices.Add(MapToDevice(raw));
        }
        return devices;
    }

    /// <summary>
    /// Добавить новое устройство.
    /// </summary>
    /// <param name="device">Объект устройства.</param>
    /// <param name="ct">Токен отмены.</param>
    public async Task AddAsync(Device device, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.ExecuteAsync(
            "INSERT INTO Devices (Id, Name, Type) VALUES (@Id, @Name, @Type)",
            new { Id = device.Id.ToString(), device.Name, device.Type });
    }

    /// <summary>
    /// Преобразует сырые данные из SQLite в объект Device (ручная конвертация Guid).
    /// </summary>
    /// <param name="raw">Строка из БД.</param>
    /// <returns>Объект устройства.</returns>
    private Device MapToDevice(dynamic raw)
    {
        return new Device
        {
            Id = Guid.Parse((string)raw.Id),
            Name = (string)raw.Name,
            Type = Convert.ToInt32(raw.Type)
        };
    }
}