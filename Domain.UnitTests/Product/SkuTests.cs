using Domain.Entities.Product;

namespace Domain.UnitTests.Product;

public class SkuTests
{
    [Fact]
    public void Create_Should_ReturnNull_When_ValueIsNull()
    {
        // Arrange
        string? value = null;
        // Act
        var sku = Sku.Create(value!);
        // Assert
        Assert.Null(sku);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Create_Should_ReturnNull_When_ValueIsNullOrEmpty(string? value)
    {
        // Act
        var sku = Sku.Create(value!);
        // Assert
        Assert.Null(sku);
    }

}
