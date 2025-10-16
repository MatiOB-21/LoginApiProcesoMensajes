using FluentAssertions;
using ICCorp.Login.BuildingBlocks.Results;
using Xunit;

namespace ICCorp.Login.UnitTests.BuildingBlocks;

public class ResultTests
{
    [Fact]
    public void Success_ShouldReturnSuccessfulResult()
    {
        // Act
        var result = Result.Success();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeEmpty();
    }

    [Fact]
    public void Failure_ShouldReturnFailedResult()
    {
        // Arrange
        var errorMessage = "Operation failed";

        // Act
        var result = Result.Failure(errorMessage);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(errorMessage);
    }

    [Fact]
    public void SuccessGeneric_ShouldReturnSuccessfulResultWithValue()
    {
        // Arrange
        var value = 42;

        // Act
        var result = Result.Success(value);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeEmpty();
        result.Value.Should().Be(value);
    }

    [Fact]
    public void FailureGeneric_ShouldReturnFailedResultWithoutValue()
    {
        // Arrange
        var errorMessage = "Operation failed";

        // Act
        var result = Result.Failure<int>(errorMessage);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(errorMessage);
        result.Value.Should().Be(default(int));
    }

    [Fact]
    public void SuccessGeneric_WithStringValue_ShouldReturnSuccessfulResult()
    {
        // Arrange
        var value = "test value";

        // Act
        var result = Result.Success(value);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(value);
    }

    [Fact]
    public void FailureGeneric_WithReferenceType_ShouldReturnFailedResult()
    {
        // Arrange
        var errorMessage = "Not found";

        // Act
        var result = Result.Failure<string>(errorMessage);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(errorMessage);
        result.Value.Should().BeNull();
    }
}





