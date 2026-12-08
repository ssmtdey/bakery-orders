using Bakery.Api.Models;

namespace Bakery.Api.Contracts;

public record OrderLineResponse(int Id, int SizeOptionId, string SizeOptionName, int Quantity, Flavour Flavour, List<string> FillingNames, 
Occasion Occasion, string? OccasionDetail, string? Inscription, string ColourTheme, string DesignNotes, string InspoLink, long BasePricePence, 
int OvenUnits, List<LineExtraResponse> Extras, long TotalPence);