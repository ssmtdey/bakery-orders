using Bakery.Api.Models;

namespace Bakery.Api.Contracts;

public record OrderResponse(int Id, int CustomerId, string CustomerName, string CustomerHandle, OrderStatus Status, DateOnly PickupDate, 
TimeOnly PickupTime, DeclineReason? DeclineReason, string? DeclineNote, long? QuotedTotalPence, DateTimeOffset? QuotedAt, 
PaymentMethod? PaymentMethod, DateTimeOffset? PaidAt, long CancellationFeePence, DateOnly? BookedBakeDate, int BookedOvenUnits, 
DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, List<OrderLineResponse> Lines, long TotalPence);