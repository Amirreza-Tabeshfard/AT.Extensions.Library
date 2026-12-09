namespace AT.Extensions.XML.XUnit.Business.OrderManagement.Services;

public sealed class OrderExportService
{
    public bool Save(XDocument order, string destinationPath)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationPath);

        return order.SaveElementsToFile(destinationPath);
    }
}