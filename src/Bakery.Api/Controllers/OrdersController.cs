using Bakery.Api.Contracts;
using Bakery.Api.Data;
using Bakery.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Api.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly BakeryDbContext _db;

    public OrdersController(BakeryDbContext db) => _db = db;

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request)
    {
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == request.CustomerId);
        if (!customerExists)
        {
            return BadRequest("Customer does not exist.");
        }

        var sizeIds = request.Lines.Select(l => l.SizeOptionId).Distinct().ToList();
        var sizeOptions = await _db.SizeOptions.Where(s => sizeIds.Contains(s.Id)).ToListAsync();
        if (sizeOptions.Count != sizeIds.Count)
        {
            return BadRequest("Size option does not exist.");
        }

        var fillingIds = request.Lines.SelectMany(l => l.FillingIds).Distinct().ToList();
        var fillings = await _db.Fillings.Where(f => fillingIds.Contains(f.Id)).ToListAsync();
        if (fillings.Count != fillingIds.Count)
        {
            return BadRequest("Filling does not exist.");
        }

        var extraTypeIds = request.Lines
            .SelectMany(l => l.Extras ?? [])
            .Select(e => e.ExtraTypeId)
            .Distinct()
            .ToList();

        var extraTypes = await _db.ExtraTypes.Where(e => extraTypeIds.Contains(e.Id)).ToListAsync();
        if (extraTypes.Count != extraTypeIds.Count)
        {
            return BadRequest("Extra type does not exist.");
        }

        var now = DateTimeOffset.UtcNow;

        var order = new Order
        {
            CustomerId = request.CustomerId,
            PickupDate = request.PickupDate,
            PickupTime = request.PickupTime,
            Status = OrderStatus.AwaitingDetails,
            CreatedAt = now,
            UpdatedAt = now,
            Lines = request.Lines.Select(l =>
            {
                var size = sizeOptions.First(s => s.Id == l.SizeOptionId);
                return new OrderLine
                {
                    SizeOptionId = size.Id,
                    Quantity = l.Quantity,
                    Flavour = l.Flavour!.Value,
                    Occasion = l.Occasion!.Value,
                    OccasionDetail = l.OccasionDetail,
                    Inscription = l.Inscription,
                    ColourTheme = l.ColourTheme ?? "",
                    DesignNotes = l.DesignNotes ?? "",
                    InspoLink = l.InspoLink ?? "",
                    BasePricePence = size.BasePricePence,
                    OvenUnits = size.OvenUnits,
                    Fillings = fillings.Where(f => l.FillingIds.Contains(f.Id)).ToList(),
                    Extras = (l.Extras ?? []).Select(e => new LineExtra
                    {
                        ExtraTypeId = e.ExtraTypeId,
                        Quantity = e.Quantity,
                        UnitPricePence = extraTypes.First(t => t.Id == e.ExtraTypeId).DefaultPricePence ?? 0
                    }).ToList()
                };
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        var saved = await LoadOrderAsync(order.Id);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, ToResponse(saved!));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> GetById(int id)
    {
        var order = await LoadOrderAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        return ToResponse(order);
    }

    private static OrderResponse ToResponse(Order o) => new(
        Id: o.Id,
        CustomerId: o.CustomerId,
        CustomerName: o.Customer.Name,
        CustomerHandle: o.Customer.Handle,
        Status: o.Status,
        PickupDate: o.PickupDate,
        PickupTime: o.PickupTime,
        DeclineReason: o.DeclineReason,
        DeclineNote: o.DeclineNote,
        QuotedTotalPence: o.QuotedTotalPence,
        QuotedAt: o.QuotedAt,
        PaymentMethod: o.PaymentMethod,
        PaidAt: o.PaidAt,
        CancellationFeePence: o.CancellationFeePence,
        BookedBakeDate: o.BookedBakeDate,
        BookedOvenUnits: o.BookedOvenUnits,
        CreatedAt: o.CreatedAt,
        UpdatedAt: o.UpdatedAt,
        Lines: o.Lines.Select(l => new OrderLineResponse(
            Id: l.Id,
            SizeOptionId: l.SizeOptionId,
            SizeOptionName: l.SizeOption.Name,
            Quantity: l.Quantity,
            Flavour: l.Flavour,
            FillingNames: l.Fillings.Select(f => f.Name).ToList(),
            Occasion: l.Occasion,
            OccasionDetail: l.OccasionDetail,
            Inscription: l.Inscription,
            ColourTheme: l.ColourTheme,
            DesignNotes: l.DesignNotes,
            InspoLink: l.InspoLink,
            BasePricePence: l.BasePricePence,
            OvenUnits: l.OvenUnits,
            Extras: l.Extras.Select(e => new LineExtraResponse(
                ExtraTypeId: e.ExtraTypeId,
                ExtraTypeName: e.ExtraType.Name,
                Quantity: e.Quantity,
                UnitPricePence: e.UnitPricePence)).ToList(),
            TotalPence: l.TotalPence)).ToList(),
        TotalPence: o.TotalPence);

    private Task<Order?> LoadOrderAsync(int id) => _db.Orders
        .Include(o => o.Customer)
        .Include(o => o.Lines).ThenInclude(l => l.SizeOption)
        .Include(o => o.Lines).ThenInclude(l => l.Fillings)
        .Include(o => o.Lines).ThenInclude(l => l.Extras).ThenInclude(e => e.ExtraType)
        .FirstOrDefaultAsync(o => o.Id == id);

    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetAll([FromQuery] OrderStatus? status, [FromQuery] DateOnly? pickupFrom, [FromQuery] DateOnly? pickupTo)
    {
        IQueryable<Order> query = _db.Orders            
            .Include(o => o.Customer)
            .Include(o => o.Lines).ThenInclude(l => l.SizeOption)
            .Include(o => o.Lines).ThenInclude(l => l.Fillings)
            .Include(o => o.Lines).ThenInclude(l => l.Extras).ThenInclude(e => e.ExtraType);

        if (status is not null)
        {
            query = query.Where(o => o.Status == status);
        }

        if (pickupFrom is not null)
        {
            query = query.Where(o => o.PickupDate >= pickupFrom);
        }

        if (pickupTo is not null)
        {
            query = query.Where(o => o.PickupDate <= pickupTo);
        }

        var orders = await query
            .OrderBy(o => o.PickupDate).ThenBy(o => o.PickupTime)
            .ToListAsync();

        return orders.Select(ToResponse).ToList();
    }
}