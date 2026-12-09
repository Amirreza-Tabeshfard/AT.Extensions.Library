namespace AT.Extensions.XML.XUnit.Business.OrderManagement.Services;

public sealed class OrderIntakeService
{
    public OrderIntakeResult ReadOrder(string xmlFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(xmlFilePath);

        var document = new FileInfo(xmlFilePath).LoadFromFile();

        if (!document.ValidateWellFormed())
            throw new InvalidDataException("The order XML is not well-formed.");

        if (!document.ValidateRootName("Order"))
            throw new InvalidDataException("The XML document root must be Order.");

        var root = document.Root
            ?? throw new InvalidDataException("The order XML does not contain a root element.");

        if (!root.ValidateAttributeExists("orderId"))
            throw new InvalidDataException("The orderId attribute is required.");

        var orderId = root.GetAttributeValue("orderId");
        if (string.IsNullOrWhiteSpace(orderId))
            throw new InvalidDataException("The orderId attribute cannot be empty.");

        var items = XmlCollectionQueries.GetElementsByName(document, "Item")
            .Select(item =>
            {
                var unitPriceText = item.GetAttributeValue("unitPrice");
                var unitPrice = decimal.TryParse(
                    unitPriceText,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var parsedPrice)
                    ? parsedPrice
                    : 0m;

                return new OrderLineSummary(item.GetAttributeValue("sku") ?? string.Empty,
                                            item.GetElementValue("ProductName") ?? string.Empty,
                                            item.ParseAttributeInt("quantity") ?? 0,
                                            unitPrice);
            })
            .ToArray();

        return new OrderIntakeResult(orderId,
                                     root.GetAttributeValue("status") ?? "Unknown",
                                     document.GetElementValue("FullName") ?? string.Empty,
                                     document.GetElementValue("Email") ?? string.Empty,
                                     document.ParseElementDateTime("CreatedAt"),
                                     items);
    }
}