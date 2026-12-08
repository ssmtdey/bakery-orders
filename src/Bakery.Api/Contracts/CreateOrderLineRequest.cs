using System.ComponentModel.DataAnnotations;
using Bakery.Api.Models;

namespace Bakery.Api.Contracts;

public record CreateOrderLineRequest(
    [Range(1, int.MaxValue)] int SizeOptionId,
    [Range(1, 100)] int Quantity,
    [Required] Flavour? Flavour,
    [Required, MinLength(1)] List<int> FillingIds,
    [Required] Occasion? Occasion,
    [MaxLength(100)] string? OccasionDetail,
    [MaxLength(60)] string? Inscription,
    [MaxLength(100)] string? ColourTheme,
    [MaxLength(1000)] string? DesignNotes,
    [MaxLength(500)] string? InspoLink,
    List<CreateLineExtraRequest>? Extras
);