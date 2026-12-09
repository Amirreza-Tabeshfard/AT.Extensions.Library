namespace AT.Extensions.XML.XUnit.Business.OrderManagement.Contracts;

public sealed record OrderValidationResult(bool IsValid,
                                           IReadOnlyList<string> Errors);