using System.ComponentModel.DataAnnotations;

namespace Bakery.Api.Contracts;

public record CreateOrderRequest(
    [Range(1, int.MaxValue)] int CustomerId,
    DateOnly PickupDate,
    TimeOnly PickupTime,
    [Required, MinLength(1)] List<CreateOrderLineRequest> Lines
);