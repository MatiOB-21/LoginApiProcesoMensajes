using FluentAssertions;
using ICCorp.Login.Domain.Entities;
using ICCorp.Login.Domain.Exceptions;
using Xunit;

namespace ICCorp.Login.UnitTests.Domain;

public class RegistroLoginTests
{
    [Fact]
    public void Create_WithValidData_ShouldReturnRegistroLogin()
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "APP001";
        var exito = true;
        var glosa = "Login successful";
        var ip = "192.168.1.1";
        var fecha = DateTime.UtcNow;

        // Act
        var registro = RegistroLogin.Create(email, idAplicacion, exito, glosa, ip, fecha);

        // Assert
        registro.Should().NotBeNull();
        registro.Email.Should().Be(email);
        registro.IdAplicacion.Should().Be(idAplicacion);
        registro.Exito.Should().Be(exito);
        registro.Glosa.Should().Be(glosa);
        registro.Ip.Should().Be(ip);
        registro.Fecha.Should().Be(fecha);
        registro.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithEmptyEmail_ShouldThrowDomainValidationException()
    {
        // Arrange
        var email = "";
        var idAplicacion = "APP001";
        var fecha = DateTime.UtcNow;

        // Act
        var act = () => RegistroLogin.Create(email, idAplicacion, true, "test", "192.168.1.1", fecha);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*Email is required*");
    }

    [Fact]
    public void Create_WithInvalidEmail_ShouldThrowDomainValidationException()
    {
        // Arrange
        var email = "invalid-email";
        var idAplicacion = "APP001";
        var fecha = DateTime.UtcNow;

        // Act
        var act = () => RegistroLogin.Create(email, idAplicacion, true, "test", "192.168.1.1", fecha);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*Email format is invalid*");
    }

    [Fact]
    public void Create_WithEmptyIdAplicacion_ShouldThrowDomainValidationException()
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "";
        var fecha = DateTime.UtcNow;

        // Act
        var act = () => RegistroLogin.Create(email, idAplicacion, true, "test", "192.168.1.1", fecha);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*Application ID is required*");
    }

    [Fact]
    public void Create_WithEmptyIp_ShouldThrowDomainValidationException()
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "APP001";
        var ip = "";
        var fecha = DateTime.UtcNow;

        // Act
        var act = () => RegistroLogin.Create(email, idAplicacion, true, "test", ip, fecha);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*IP address is required*");
    }

    [Fact]
    public void Create_WithFutureDate_ShouldThrowDomainValidationException()
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "APP001";
        var fecha = DateTime.UtcNow.AddHours(1);

        // Act
        var act = () => RegistroLogin.Create(email, idAplicacion, true, "test", "192.168.1.1", fecha);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*Date is invalid or in the future*");
    }

    [Fact]
    public void Create_WithWhitespaceData_ShouldTrimValues()
    {
        // Arrange
        var email = "  test@example.com  ";
        var idAplicacion = "  APP001  ";
        var glosa = "  Test message  ";
        var ip = "  192.168.1.1  ";
        var fecha = DateTime.UtcNow;

        // Act
        var registro = RegistroLogin.Create(email, idAplicacion, true, glosa, ip, fecha);

        // Assert
        registro.Email.Should().Be("test@example.com");
        registro.IdAplicacion.Should().Be("APP001");
        registro.Glosa.Should().Be("Test message");
        registro.Ip.Should().Be("192.168.1.1");
    }

    [Fact]
    public void Create_WithNullEmail_ShouldThrowDomainValidationException()
    {
        // Arrange
        string? email = null;
        var idAplicacion = "APP001";
        var fecha = DateTime.UtcNow;

        // Act
        var act = () => RegistroLogin.Create(email!, idAplicacion, true, "test", "192.168.1.1", fecha);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*Email is required*");
    }

    [Fact]
    public void Create_WithNullIdAplicacion_ShouldThrowDomainValidationException()
    {
        // Arrange
        var email = "test@example.com";
        string? idAplicacion = null;
        var fecha = DateTime.UtcNow;

        // Act
        var act = () => RegistroLogin.Create(email, idAplicacion!, true, "test", "192.168.1.1", fecha);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*Application ID is required*");
    }

    [Fact]
    public void Create_WithNullIp_ShouldThrowDomainValidationException()
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "APP001";
        string? ip = null;
        var fecha = DateTime.UtcNow;

        // Act
        var act = () => RegistroLogin.Create(email, idAplicacion, true, "test", ip!, fecha);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*IP address is required*");
    }

    [Fact]
    public void Create_WithNullGlosa_ShouldCreateWithEmptyGlosa()
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "APP001";
        string? glosa = null;
        var fecha = DateTime.UtcNow;

        // Act
        var registro = RegistroLogin.Create(email, idAplicacion, true, glosa!, "192.168.1.1", fecha);

        // Assert
        registro.Glosa.Should().BeEmpty();
    }

    [Fact]
    public void Create_WithDefaultDate_ShouldThrowDomainValidationException()
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "APP001";
        var fecha = default(DateTime);

        // Act
        var act = () => RegistroLogin.Create(email, idAplicacion, true, "test", "192.168.1.1", fecha);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*Date is invalid or in the future*");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Create_WithBothExitoValues_ShouldCreateSuccessfully(bool exito)
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "APP001";
        var fecha = DateTime.UtcNow;

        // Act
        var registro = RegistroLogin.Create(email, idAplicacion, exito, "test", "192.168.1.1", fecha);

        // Assert
        registro.Exito.Should().Be(exito);
    }

    [Fact]
    public void Create_WithEmptyGlosa_ShouldCreateSuccessfully()
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "APP001";
        var glosa = string.Empty;
        var fecha = DateTime.UtcNow;

        // Act
        var registro = RegistroLogin.Create(email, idAplicacion, true, glosa, "192.168.1.1", fecha);

        // Assert
        registro.Glosa.Should().BeEmpty();
    }

    [Fact]
    public void Create_WithPastDate_ShouldCreateSuccessfully()
    {
        // Arrange
        var email = "test@example.com";
        var idAplicacion = "APP001";
        var fecha = DateTime.UtcNow.AddDays(-30);

        // Act
        var registro = RegistroLogin.Create(email, idAplicacion, true, "test", "192.168.1.1", fecha);

        // Assert
        registro.Fecha.Should().Be(fecha);
    }
}

