namespace AT.Extensions.XML.XUnit.Tests.OrderManagement;

public sealed class OrderIntakeWorkflowTests
{
    private readonly OrderIntakeService _sut = new();

    [Fact]
    public void ReadOrder_ValidOrderFile_MapsHeaderCustomerAndLineItems()
    {
        var filePath = SampleXmlFileProvider.GetPath("Orders", "valid-order.xml");

        var result = _sut.ReadOrder(filePath);

        Assert.Equal("ORD-2026-001", result.OrderId);
        Assert.Equal("Submitted", result.Status);
        Assert.Equal("Mina Farhadi", result.CustomerName);
        Assert.Equal("mina@example.com", result.CustomerEmail);
        Assert.Equal(new DateTime(2026, 12, 1, 10, 15, 0, DateTimeKind.Utc), result.CreatedAt);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal("XML-001", result.Items[0].Sku);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(19.95m, result.Items[0].UnitPrice);
        Assert.Equal(3, result.TotalQuantity);
        Assert.Equal(59.90m, result.CalculatedTotal);
    }

    [Fact]
    public void ReadOrder_NonOrderXml_RejectsDocumentBeforeMapping()
    {
        var filePath = SampleXmlFileProvider.GetPath("Catalog", "catalog-with-namespace.xml");

        var exception = Assert.Throws<InvalidDataException>(() => _sut.ReadOrder(filePath));

        Assert.Contains("root must be Order", exception.Message, StringComparison.OrdinalIgnoreCase);
    }
}