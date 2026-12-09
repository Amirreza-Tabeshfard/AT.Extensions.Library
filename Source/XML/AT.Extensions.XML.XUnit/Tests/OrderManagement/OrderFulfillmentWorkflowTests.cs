namespace AT.Extensions.XML.XUnit.Tests.OrderManagement;

public sealed class OrderFulfillmentWorkflowTests
{
    private readonly OrderFulfillmentService _sut = new();

    [Fact]
    public void MarkAsShipped_AcceptedOrder_AddsShipmentDetailsAndUpdatesStatus()
    {
        var document = new FileInfo(SampleXmlFileProvider.GetPath("Orders", "valid-order.xml")).LoadFromFile();
        var shippedAt = new DateTimeOffset(2026, 12, 3, 11, 30, 0, TimeSpan.Zero);

        var result = _sut.MarkAsShipped(document, "AT Logistics", "TRACK-9001", shippedAt);

        Assert.Equal("Shipped", result.Root!.GetAttributeValue("status"));

        var fulfillment = Assert.Single(result.Root.Elements("Fulfillment"));
        Assert.Equal("AT Logistics", fulfillment.GetAttributeValue("carrier"));
        Assert.Equal("TRACK-9001", fulfillment.GetElementValue("TrackingNumber"));
        Assert.Equal(shippedAt.ToString("O"), fulfillment.GetElementValue("ShippedAt"));
    }
}