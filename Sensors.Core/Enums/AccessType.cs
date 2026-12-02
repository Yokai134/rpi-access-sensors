using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensors.Core.Enums;

/// <summary>
/// Способ, которым была инициирована попытка доступа.
/// </summary>
public enum AccessType
{
    /// <summary>Проход по RFID-карте.</summary>
    Rfid,

    /// <summary>Проход по распознаванию лица.</summary>
    FaceId,

    /// <summary>Открытие физической кнопкой изнутри.</summary>
    Button,

    /// <summary>Удаленное открытие через веб-интерфейс (API).</summary>
    Api
}