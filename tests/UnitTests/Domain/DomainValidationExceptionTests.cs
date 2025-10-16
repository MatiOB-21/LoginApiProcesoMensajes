using FluentAssertions;
using ICCorp.Login.Domain.Exceptions;
using Xunit;

namespace ICCorp.Login.UnitTests.Domain;

public class DomainValidationExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_ShouldCreateException()
    {
        // Arrange
        var message = "Validation error occurred";

        // Act
        var exception = new DomainValidationException(message);

        // Assert
        exception.Should().NotBeNull();
        exception.Message.Should().Be(message);
    }

    [Fact]
    public void Constructor_WithMessageAndInnerException_ShouldCreateException()
    {
        // Arrange
        var message = "Validation error occurred";
        var innerException = new InvalidOperationException("Inner error");

        // Act
        var exception = new DomainValidationException(message, innerException);

        // Assert
        exception.Should().NotBeNull();
        exception.Message.Should().Be(message);
        exception.InnerException.Should().Be(innerException);
    }

    [Fact]
    public void Exception_ShouldBeThrowable()
    {
        // Arrange
        var message = "Test validation error";

        // Act
        Action act = () => throw new DomainValidationException(message);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .WithMessage(message);
    }
}





