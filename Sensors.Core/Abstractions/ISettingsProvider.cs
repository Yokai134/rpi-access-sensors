using Sensors.Core.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Abstractions;

/// <summary>
/// Интерфейс для получения настроек системы.
/// </summary>
public interface ISettingsProvider
{
    /// <summary>
    /// Получить текущие настройки доступа.
    /// </summary>
    /// <returns>Объект с настройками.</returns>
    AccessSettings GetSettings();
}
