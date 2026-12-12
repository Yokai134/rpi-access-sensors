using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using Microsoft.Data.Sqlite;

namespace Sensors.Infrastructure.Persistence;

/// <summary>
/// Инициализатор базы данных. Создает таблицы при первом запуске.
/// </summary>
public class DatabaseInitializer
{
    private readonly string _connectionString;

    public DatabaseInitializer(string connectionString) => _connectionString = connectionString;

    /// <summary>
    /// Создает таблицы Users и AccessEvents, если их нет.
    /// </summary>
    public void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);

        // Таблица для хранения пользователей (ФИО, номер карты, роль)
        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Users (
                Id TEXT PRIMARY KEY,
                FullName TEXT NOT NULL,
                CardNumber TEXT NOT NULL,
                Role INTEGER NOT NULL,
                IsActive INTEGER NOT NULL
            );");

        // Таблица для хранения истории всех попыток прохода
        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS AccessEvents (
                Id TEXT PRIMARY KEY,
                Timestamp TEXT NOT NULL,
                UserId TEXT,
                DeviceId TEXT NOT NULL,
                Type INTEGER NOT NULL,
                IsGranted INTEGER NOT NULL,
                Reason INTEGER NOT NULL,
                Description TEXT
            );");

        // Таблица устройств (дверей)
        connection.Execute(@"
        CREATE TABLE IF NOT EXISTS Devices (
            Id TEXT PRIMARY KEY,
            Name TEXT NOT NULL,
            Type INTEGER NOT NULL
        );");

        // Добавляем дефолтную дверь, если её нет
        connection.Execute(@"
        INSERT OR IGNORE INTO Devices (Id, Name, Type) 
        VALUES ('11111111-1111-1111-1111-111111111111', 'Главный вход', 0);");
    }
}
