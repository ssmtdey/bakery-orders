using System.ComponentModel.DataAnnotations;

namespace Bakery.Api.Contracts;

public record CreateLineExtraRequest(
    [Range(1, int.MaxValue)] int ExtraTypeId,
    [Range(1, 20)] int Quantity
);