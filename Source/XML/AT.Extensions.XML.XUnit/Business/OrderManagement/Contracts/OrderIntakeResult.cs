namespace AT.Extensions.XML.XUnit.Business.OrderManagement.Contracts;

public sealed record OrderIntakeResult(string OrderId,
                                       string Status,
                                       string CustomerName,
                                       string CustomerEmail,
                                       DateTime? CreatedAt,
                                       IReadOnlyList<OrderLineSummary> Items)
{
    public int TotalQuantity => Items.Sum(item => item.Quantity);

    public decimal CalculatedTotal => Items.Sum(item => item.LineTotal);
}