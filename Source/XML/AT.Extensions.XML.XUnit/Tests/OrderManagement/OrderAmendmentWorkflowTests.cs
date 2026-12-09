namespace AT.Extensions.XML.XUnit.Tests.OrderManagement;

public sealed class OrderAmendmentWorkflowTests
{
    private readonly OrderAmendmentService _sut = new();

    [Fact]
    public void RemoveLineItemBySku_CancelledLine_RemovesOnlyMatchingItem()
    {
        var document = new FileInfo(
            SampleXmlFileProvider.GetPath("Orders", "valid-order.xml")).LoadFromFile();

        var result = _sut.RemoveLineItemBySku(document, "XML-001");

        var remainingItems = XmlCollectionQueries.GetElementsByName(result, "Item").ToList();
        var remainingItem = Assert.Single(remainingItems);
        Assert.Equal("CSHARP-002", remainingItem.GetAttributeValue("sku"));
    }

    [Fact]
    public void AddCustomerNote_ValidNote_AppendsTextToOrder()
    {
        var document = new FileInfo(SampleXmlFileProvider.GetPath("Orders", "valid-order.xml")).LoadFromFile();

        var result = _sut.AddCustomerNote(document, "Customer confirmed the delivery window.");

        Assert.Equal("Customer confirmed the delivery window.", result.GetElementValue("CustomerNote"));
    }

    [Fact]
    public void ReplaceLeafText_PaymentStatusChange_ReplacesMatchingLeafValue()
    {
        var document = new FileInfo(SampleXmlFileProvider.GetPath("Orders", "valid-order.xml")).LoadFromFile();

        var result = _sut.ReplaceLeafText(document, "Pending", "Paid");

        Assert.Equal("Paid", result.GetElementValue("PaymentStatus"));
    }
}