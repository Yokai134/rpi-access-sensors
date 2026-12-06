using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Sensors.Core.Abstractions;
using Sensors.Core.Models;

namespace Sensors.Core.Services;

/// <summary>
/// Валидатор бизнес-правил для событий доступа.
/// </summary>
public class EventValidator
{
    private readonly IUserRepository _userRepo;

    public EventValidator(IUserRepository userRepo) => _userRepo = userRepo;

    /// <summary>
    /// Проверяет, можно ли сохранить событие (например, не заблокирован ли пользователь).
    /// </summary>
    /// <param name="ev">Объект события.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Кортеж (успешно, текст ошибки).</returns>
    public async Task<(bool IsValid, string? Error)> ValidateAsync(AccessEvent ev, CancellationToken ct = default)
    {
        if (ev.UserId.HasValue)
        {
            var user = await _userRepo.GetByIdAsync(ev.UserId.Value, ct);
            if (user != null && !user.IsActive)
            {
                return (false, "Пользователь заблокирован");
            }
        }
        return (true, null);
    }
}