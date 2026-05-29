using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Specifications;
using Ambev.DeveloperEvaluation.Unit.Domain.Specifications.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Specifications;

public class ActiveSaleSpecificationTests
{
    [Theory]
    [InlineData(SaleStatus.Active, true)]
    [InlineData(SaleStatus.Cancelled, false)]
    public void IsSatisfiedBy_ShouldValidateSaleIsNotCancelled(SaleStatus status, bool expectedResult)
    {
        // Arrange
        var sale = SaleSpecificationTestData.GenerateSale(status);
        var specification = new ActiveSaleSpecification();

        // Act
        var result = specification.IsSatisfiedBy(sale);

        // Assert
        result.Should().Be(expectedResult);
    }
}
