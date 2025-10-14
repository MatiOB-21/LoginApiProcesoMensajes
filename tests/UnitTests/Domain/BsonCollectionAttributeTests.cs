using FluentAssertions;
using ICCorp.Login.Domain.Entities;
using Xunit;

namespace ICCorp.Login.UnitTests.Domain;

public class BsonCollectionAttributeTests
{
    [Fact]
    public void Constructor_ShouldSetCollectionName()
    {
        // Arrange
        var collectionName = "TestCollection";

        // Act
        var attribute = new BsonCollectionAttribute(collectionName);

        // Assert
        attribute.CollectionName.Should().Be(collectionName);
    }

    [Fact]
    public void Constructor_WithEmptyString_ShouldThrowArgumentException()
    {
        // Arrange
        var collectionName = "";

        // Act
        Action act = () => new BsonCollectionAttribute(collectionName);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("collectionName");
    }

    [Fact]
    public void Constructor_WithNullString_ShouldThrowArgumentException()
    {
        // Arrange
        string? collectionName = null;

        // Act
        Action act = () => new BsonCollectionAttribute(collectionName!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("collectionName");
    }

    [Fact]
    public void Constructor_WithWhitespaceString_ShouldThrowArgumentException()
    {
        // Arrange
        var collectionName = "   ";

        // Act
        Action act = () => new BsonCollectionAttribute(collectionName);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("collectionName");
    }

    [Fact]
    public void Attribute_ShouldBeApplicableToClasses()
    {
        // Arrange & Act
        var attributeType = typeof(BsonCollectionAttribute);

        // Assert
        var attributeUsage = (AttributeUsageAttribute?)Attribute.GetCustomAttribute(
            attributeType, 
            typeof(AttributeUsageAttribute));
        
        attributeUsage.Should().NotBeNull();
        attributeUsage!.ValidOn.Should().HaveFlag(AttributeTargets.Class);
    }
}

