namespace AT.Extensions.XML.XUnit.Tests.OrderManagement;

public sealed class OrderBusinessValidationWorkflowTests
{
    private readonly OrderBusinessValidator _sut = new();

    [Fact]
    public void Validate_ValidOrder_ReturnsNoBusinessErrors()
    {
        var document = new FileInfo(SampleXmlFileProvider.GetPath("Orders", "valid-order.xml")).LoadFromFile();

        var result = _sut.Validate(document);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_InvalidCustomerAndLineValues_ReturnsActionableErrors()
    {
        var document = new FileInfo(SampleXmlFileProvider.GetPath("Orders", "invalid-business-order.xml")).LoadFromFile();

        var result = _sut.Validate(document);

        Assert.False(result.IsValid);
        Assert.Contains("Customer email is required.", result.Errors);
        Assert.Contains("Quantity must be greater than zero for SKU INVALID-001.", result.Errors);
        Assert.Contains("Unit price must be greater than zero for SKU INVALID-001.", result.Errors);
    }

    [Fact]
    public void Validate_DuplicateProductSku_ReportsDuplicateSku()
    {
        var document = new FileInfo(SampleXmlFileProvider.GetPath("Orders", "duplicate-sku-order.xml")).LoadFromFile();

        var result = _sut.Validate(document);

        Assert.False(result.IsValid);
        Assert.Contains("SKU DUP-001 appears more than once in the order.", result.Errors);
    }
}