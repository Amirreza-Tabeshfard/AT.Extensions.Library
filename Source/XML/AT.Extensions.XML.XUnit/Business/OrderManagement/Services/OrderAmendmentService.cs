namespace AT.Extensions.XML.XUnit.Business.OrderManagement.Services;

public sealed class OrderAmendmentService
{
    public XDocument RemoveLineItemBySku(XDocument order, string sku)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);

        return order.RemoveElementByAttributeValue("sku", sku);
    }

    public XDocument AddCustomerNote(XDocument order, string note)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(note);

        var root = order.Root
            ?? throw new InvalidDataException("The order document has no root element.");

        root.AppendElementWithText("CustomerNote", note);
        return order;
    }

    public XDocument ReplaceLeafText(XDocument order, string oldValue, string newValue)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(oldValue);
        ArgumentNullException.ThrowIfNull(newValue);

        return order.ReplaceElementValue(oldValue, newValue);
    }
}