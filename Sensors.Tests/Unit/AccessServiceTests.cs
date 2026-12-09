using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Sensors.Core.Enums;
using Sensors.Core.Models;
using Sensors.Core.Services;
using Sensors.Core.Settings;
using Xunit;

namespace Sensors.Tests.Unit;

/// <summary>
/// Юнит-тесты для сервиса проверки правил доступа (AccessService).
/// </summary>
public class AccessServiceTests
{
    private readonly AccessSettings _settings;
    private readonly AccessService _service;

    public AccessServiceTests()
    {
        // Настраиваем расписание для тестов
        _settings = new AccessSettings
        {
            RoleSchedules = new Dictionary<Role, (int StartHour, int EndHour)>
            {
                { Role.Student, (8, 17) },
                { Role.Admin, (0, 24) }
            }
        };
        _service = new AccessService(_settings);
    }

    /// <summary>
    /// Студент в 10:00 должен иметь доступ.
    /// </summary>
    [Fact]
    public void CanAccess_StudentAt10AM_ReturnsTrue()
    {
        // Arrange
        var user = new User { Role = Role.Student, IsActive = true };
        var time = new DateTime(2026, 12, 9, 10, 0, 0);

        // Act
        var result = _service.CanAccess(user, time);

        // Assert
        Assert.True(result);
    }

    /// <summary>
    /// Студент в 21:00 не должен иметь доступ.
    /// </summary>
    [Fact]
    public void CanAccess_StudentAt9PM_ReturnsFalse()
    {
        // Arrange
        var user = new User { Role = Role.Student, IsActive = true };
        var time = new DateTime(2026, 12, 9, 21, 0, 0);

        // Act
        var result = _service.CanAccess(user, time);

        // Assert
        Assert.False(result);
    }

    /// <summary>
    /// Заблокированный пользователь не должен иметь доступ.
    /// </summary>
    [Fact]
    public void CanAccess_BlockedUser_ReturnsFalse()
    {
        // Arrange
        var user = new User { Role = Role.Blocked, IsActive = false };
        var time = new DateTime(2026, 12, 9, 10, 0, 0);

        // Act
        var result = _service.CanAccess(user, time);

        // Assert
        Assert.False(result);
    }
}