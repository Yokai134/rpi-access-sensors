using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Sensors.Api.DTO;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Sensors.Core.Abstractions;
using Sensors.Core.Enums;
using Sensors.Core.Models;

namespace Sensors.Tests.Integration;

/// <summary>
/// Интеграционные тесты для эндпоинтов авторизации Sensors.Api.
/// </summary>
public class AuthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AuthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    /// <summary>
    /// Проверяем, что логин с правильной картой возвращает токен и данные пользователя.
    /// </summary>
    [Fact]
    public async Task Login_WithValidCard_ReturnsOkAndToken()
    {
        // Arrange: создаем мок репозитория, который возвращает пользователя
        var mockUserRepo = new Mock<IUserRepository>();
        mockUserRepo.Setup(x => x.GetByCardNumberAsync("123456", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User
            {
                Id = Guid.NewGuid(),
                FullName = "Тестовый Админ",
                CardNumber = "123456",
                Role = Role.Admin,
                IsActive = true
            });

        // Подменяем сервис в DI
        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.AddSingleton(mockUserRepo.Object); 
            });
        }).CreateClient();

        var request = new Sensors.Api.DTO.LoginRequest { Login = "123456", Password = "123" };

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/login", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
    }


    /// <summary>
    /// Проверяем, что логин с неверной картой возвращает 401.
    /// </summary>
    [Fact]
    public async Task Login_WithInvalidCard_ReturnsUnauthorized()
    {
        // Arrange
        var request = new Sensors.Api.DTO.LoginRequest { Login = "999999", Password = "123" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}