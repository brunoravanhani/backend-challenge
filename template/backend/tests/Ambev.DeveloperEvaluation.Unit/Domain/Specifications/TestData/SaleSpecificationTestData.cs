using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Specifications.TestData;

/// <summary>
/// Provides methods for generating test data for Sale specification tests.
/// </summary>
public static class SaleSpecificationTestData
{
    /// <summary>
    /// Generates a Sale with the specified status.
    /// </summary>
    public static Sale GenerateSale(SaleStatus status)
    {
        var sale = new Sale("000001", Guid.NewGuid(), "Test Branch");
        sale.Id = Guid.NewGuid();
        sale.AddItem(new SaleItem(Guid.NewGuid(), 1, 10m));

        if (status == SaleStatus.Cancelled)
            sale.Cancel();

        return sale;
    }
}
