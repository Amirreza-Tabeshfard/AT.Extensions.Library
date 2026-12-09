namespace AT.Extensions.XML.XUnit.Business.OrderManagement.Services;

public sealed class OrderFulfillmentService
{
    public XDocument MarkAsShipped(XDocument order,
                                   string carrier,
                                   string trackingNumber,
                                   DateTimeOffset shippedAt)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentException.ThrowIfNullOrWhiteSpace(carrier);
        ArgumentException.ThrowIfNullOrWhiteSpace(trackingNumber);

        var root = order.Root
            ?? throw new InvalidDataException("The order document has no root element.");

        root.AppendAttribute("status", "Shipped");

        var fulfillment = root.Element("Fulfillment");
        if (fulfillment is null)
        {
            root.AppendElementWithText("Fulfillment", string.Empty);
            fulfillment = root.Element("Fulfillment")!;
        }

        fulfillment.AppendAttribute("carrier", carrier);
        fulfillment.Elements("TrackingNumber").Remove();
        fulfillment.Elements("ShippedAt").Remove();
        fulfillment.AppendElementWithText("TrackingNumber", trackingNumber);
        fulfillment.AppendElementWithText("ShippedAt", shippedAt.ToString("O", CultureInfo.InvariantCulture));

        return order;
    }
}