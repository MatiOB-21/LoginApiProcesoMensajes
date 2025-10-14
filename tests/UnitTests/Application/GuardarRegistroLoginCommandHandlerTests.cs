using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using ICCorp.Login.Application.Commands;
using ICCorp.Login.Application.Handlers;
using ICCorp.Login.Application.Interfaces;
using ICCorp.Login.BuildingBlocks.Abstractions;
using ICCorp.Login.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ICCorp.Login.UnitTests.Application;

public class GuardarRegistroLoginCommandHandlerTests
{
    private readonly Mock<IRegistroLoginRepository> _repositoryMock;
    private readonly Mock<IValidator<GuardarRegistroLoginCommand>> _validatorMock;
    private readonly Mock<ICorrelationContext> _correlationContextMock;
    private readonly Mock<ILogger<GuardarRegistroLoginCommandHandler>> _loggerMock;
    private readonly GuardarRegistroLoginCommandHandler _handler;

    public GuardarRegistroLoginCommandHandlerTests()
    {
        _repositoryMock = new Mock<IRegistroLoginRepository>();
        _validatorMock = new Mock<IValidator<GuardarRegistroLoginCommand>>();
        _correlationContextMock = new Mock<ICorrelationContext>();
        _loggerMock = new Mock<ILogger<GuardarRegistroLoginCommandHandler>>();

        _correlationContextMock.Setup(x => x.CorrelationId).Returns("test-correlation-id");

        _handler = new GuardarRegistroLoginCommandHandler(
            _repositoryMock.Object,
            _validatorMock.Object,
            _correlationContextMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldReturnSuccess()
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "test@example.com",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "Login successful",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        _validatorMock
            .Setup(x => x.ValidateAsync(It.IsAny<GuardarRegistroLoginCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<RegistroLogin>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<RegistroLogin>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidCommand_ShouldReturnFailure()
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "invalid-email",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "test",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        var validationErrors = new List<ValidationFailure>
        {
            new ValidationFailure("Email", "Email format is invalid")
        };

        _validatorMock
            .Setup(x => x.ValidateAsync(It.IsAny<GuardarRegistroLoginCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationErrors));

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Email format is invalid");
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<RegistroLogin>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenRepositoryThrowsException_ShouldReturnFailure()
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "test@example.com",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "test",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        _validatorMock
            .Setup(x => x.ValidateAsync(It.IsAny<GuardarRegistroLoginCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<RegistroLogin>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Database error");
    }

    [Fact]
    public async Task HandleAsync_ShouldCallValidatorWithCommand()
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "test@example.com",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "test",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        _validatorMock
            .Setup(x => x.ValidateAsync(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _validatorMock.Verify(x => x.ValidateAsync(command, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldLogSuccessfulSave()
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "test@example.com",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "test",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        _validatorMock
            .Setup(x => x.ValidateAsync(It.IsAny<GuardarRegistroLoginCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Login registration saved successfully")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}

