using FluentAssertions;
using ICCorp.Login.Application.Interfaces;
using ICCorp.Login.Domain.Entities;
using ICCorp.Login.Infrastructure.Configuration;
using ICCorp.Login.Infrastructure.Persistence;
using ICCorp.Login.Infrastructure.Repositories;
using Microsoft.Extensions.Options;
using Testcontainers.MongoDb;
using Xunit;

namespace ICCorp.Login.IntegrationTests.Infrastructure;

public class MongoDbIntegrationTests : IAsyncLifetime
{
    private MongoDbContainer? _mongoContainer;
    private MongoDbContext? _context;
    private IRegistroLoginRepository? _repository;
    private bool _dockerAvailable = true;

    public MongoDbIntegrationTests()
    {
        try
        {
            _mongoContainer = new MongoDbBuilder()
                .WithImage("mongo:7.0")
                .WithPortBinding(27017, true)
                .Build();
        }
        catch (ArgumentException)
        {
            _dockerAvailable = false;
            _mongoContainer = null;
        }
    }

    public async Task InitializeAsync()
    {
        if (!_dockerAvailable || _mongoContainer == null)
        {
            return;
        }

        try
        {
            await _mongoContainer.StartAsync();

            var settings = Options.Create(new MongoDbSettings
            {
                ConnectionString = _mongoContainer.GetConnectionString(),
                DatabaseName = "TestDatabase",
                MaxConnectionPoolSize = 10,
                ConnectTimeoutSeconds = 10,
                ServerSelectionTimeoutSeconds = 10
            });

            _context = new MongoDbContext(settings);
            _repository = new RegistroLoginRepository(_context);
        }
        catch
        {
            _dockerAvailable = false;
        }
    }

    public async Task DisposeAsync()
    {
        if (_mongoContainer != null)
        {
            await _mongoContainer.DisposeAsync();
        }
    }

    [SkippableFact]
    public async Task AddAsync_ShouldPersistRegistroLogin()
    {
        Skip.If(!_dockerAvailable, "Docker is not available");

        // Arrange
        var registro = RegistroLogin.Create(
            "test@example.com",
            "APP001",
            true,
            "Login successful",
            "192.168.1.1",
            DateTime.UtcNow);

        // Act
        await _repository!.AddAsync(registro);

        // Assert
        var retrieved = await _repository.FindByIdAsync(registro.Id);
        retrieved.Should().NotBeNull();
        retrieved!.Email.Should().Be("test@example.com");
        retrieved.IdAplicacion.Should().Be("APP001");
    }

    [SkippableFact]
    public async Task FindByIdAsync_WithNonExistentId_ShouldReturnNull()
    {
        Skip.If(!_dockerAvailable, "Docker is not available");

        // Arrange
        var nonExistentId = "507f1f77bcf86cd799439011";

        // Act
        var result = await _repository!.FindByIdAsync(nonExistentId);

        // Assert
        result.Should().BeNull();
    }

    [SkippableFact]
    public async Task GetByEmailAsync_ShouldReturnMatchingRecords()
    {
        Skip.If(!_dockerAvailable, "Docker is not available");

        // Arrange
        var email = "user@example.com";
        var registro1 = RegistroLogin.Create(email, "APP001", true, "Success", "192.168.1.1", DateTime.UtcNow.AddMinutes(-10));
        var registro2 = RegistroLogin.Create(email, "APP002", false, "Failed", "192.168.1.2", DateTime.UtcNow.AddMinutes(-5));
        var registro3 = RegistroLogin.Create("other@example.com", "APP001", true, "Success", "192.168.1.3", DateTime.UtcNow);

        await _repository!.AddAsync(registro1);
        await _repository.AddAsync(registro2);
        await _repository.AddAsync(registro3);

        // Act
        var results = await _repository.GetByEmailAsync(email);
        var resultList = results.ToList();

        // Assert
        resultList.Should().HaveCount(2);
        resultList.Should().AllSatisfy(r => r.Email.Should().Be(email));
        resultList[0].Fecha.Should().BeAfter(resultList[1].Fecha); // Sorted by date descending
    }

    [SkippableFact]
    public async Task PingAsync_ShouldReturnTrue_WhenConnected()
    {
        Skip.If(!_dockerAvailable, "Docker is not available");

        // Act
        var result = await _context!.PingAsync();

        // Assert
        result.Should().BeTrue();
    }
}

