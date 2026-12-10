using Bakery.Api.Contracts;
using Bakery.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Api.Controllers;

[ApiController]
[Route("fillings")]
public class FillingsController : ControllerBase
{
    private readonly BakeryDbContext _db;

    public FillingsController(BakeryDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<FillingResponse>>> GetAll()
    {
        var query = _db.Fillings.AsQueryable();

        var fillings = await query
            .Select(f => new FillingResponse(f.Id, f.Name, f.IsActive))
            .ToListAsync();

        return Ok(fillings);
    }
}