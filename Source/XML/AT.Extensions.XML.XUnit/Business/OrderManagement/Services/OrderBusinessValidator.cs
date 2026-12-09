namespace AT.Extensions.XML.XUnit.Business.OrderManagement.Services;

public sealed class OrderBusinessValidator
{
    public OrderValidationResult Validate(XDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var errors = new List<string>();

        if (!document.ValidateWellFormed())
        {
            errors.Add("The XML document is not well-formed.");
            return new OrderValidationResult(false, errors);
        }

        if (!document.ValidateRootName("Order"))
        {
            errors.Add("The document root must be Order.");
            return new OrderValidationResult(false, errors);
        }

        var root = document.Root!;
        var orderId = root.GetAttributeValue("orderId");
        if (!root.ValidateAttributeExists("orderId") || string.IsNullOrWhiteSpace(orderId))
            errors.Add("A non-empty orderId attribute is required.");

        if (string.IsNullOrWhiteSpace(document.GetElementValue("FullName")))
            errors.Add("Customer full name is required.");

        if (string.IsNullOrWhiteSpace(document.GetElementValue("Email")))
            errors.Add("Customer email is required.");

        var items = XmlCollectionQueries.GetElementsByName(document, "Item").ToList();
        if (items.Count == 0)
            errors.Add("An order must contain at least one item.");

        foreach (var item in items)
        {
            var sku = item.GetAttributeValue("sku") ?? "(missing SKU)";
            var quantity = item.ParseAttributeInt("quantity");
            if (quantity is null or <= 0)
                errors.Add($"Quantity must be greater than zero for SKU {sku}.");

            var priceText = item.GetAttributeValue("unitPrice");
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var unitPrice) || unitPrice <= 0m)
                errors.Add($"Unit price must be greater than zero for SKU {sku}.");

            if (string.IsNullOrWhiteSpace(item.GetElementValue("ProductName")))
                errors.Add($"Product name is required for SKU {sku}.");
        }

        var duplicateSkus = items
            .Select(item => item.GetAttributeValue("sku"))
            .Where(sku => !string.IsNullOrWhiteSpace(sku))
            .GroupBy(sku => sku!, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);

        errors.AddRange(duplicateSkus.Select(sku => $"SKU {sku} appears more than once in the order."));

        return new OrderValidationResult(errors.Count == 0, errors);
    }
}