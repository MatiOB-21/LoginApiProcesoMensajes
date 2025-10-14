using FluentAssertions;
using ICCorp.Login.Application.Commands;
using Xunit;

namespace ICCorp.Login.UnitTests.Application;

public class GuardarRegistroLoginCommandValidatorTests
{
    private readonly GuardarRegistroLoginCommandValidator _validator;

    public GuardarRegistroLoginCommandValidatorTests()
    {
        _validator = new GuardarRegistroLoginCommandValidator();
    }

    [Fact]
    public async Task Validate_WithValidCommand_ShouldPass()
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "test@example.com",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "Login successful",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow.AddMinutes(-1));

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Validate_WithInvalidEmail_ShouldFail(string? email)
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: email!,
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "test",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Fact]
    public async Task Validate_WithInvalidEmailFormat_ShouldFail()
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "not-an-email",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "test",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email" && e.ErrorMessage.Contains("format"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Validate_WithInvalidIdAplicacion_ShouldFail(string? idAplicacion)
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "test@example.com",
            IdAplicacion: idAplicacion!,
            Exito: true,
            Glosa: "test",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "IdAplicacion");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Validate_WithInvalidIp_ShouldFail(string? ip)
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "test@example.com",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "test",
            Ip: ip!,
            Fecha: DateTime.UtcNow);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Ip");
    }

    [Fact]
    public async Task Validate_WithFutureDate_ShouldFail()
    {
        // Arrange
        var command = new GuardarRegistroLoginCommand(
            Email: "test@example.com",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "test",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow.AddHours(1));

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Fecha");
    }

    [Fact]
    public async Task Validate_WithTooLongEmail_ShouldFail()
    {
        // Arrange
        var longEmail = new string('a', 250) + "@example.com";
        var command = new GuardarRegistroLoginCommand(
            Email: longEmail,
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: "test",
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email" && e.ErrorMessage.Contains("255"));
    }

    [Fact]
    public async Task Validate_WithTooLongGlosa_ShouldFail()
    {
        // Arrange
        var longGlosa = new string('a', 501);
        var command = new GuardarRegistroLoginCommand(
            Email: "test@example.com",
            IdAplicacion: "APP001",
            Exito: true,
            Glosa: longGlosa,
            Ip: "192.168.1.1",
            Fecha: DateTime.UtcNow);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Glosa" && e.ErrorMessage.Contains("500"));
    }
}

