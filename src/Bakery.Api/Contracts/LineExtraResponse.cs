namespace Bakery.Api.Contracts;

public record LineExtraResponse(int ExtraTypeId, string ExtraTypeName, int Quantity, long UnitPricePence);