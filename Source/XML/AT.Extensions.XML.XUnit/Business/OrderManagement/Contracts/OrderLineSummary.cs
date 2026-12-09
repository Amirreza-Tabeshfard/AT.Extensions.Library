namespace AT.Extensions.XML.XUnit.Business.OrderManagement.Contracts;

public sealed record OrderLineSummary(string Sku,
                                      string ProductName,
                                      int Quantity,
                                      decimal UnitPrice)
{
    public decimal LineTotal => Quantity * UnitPrice;
}