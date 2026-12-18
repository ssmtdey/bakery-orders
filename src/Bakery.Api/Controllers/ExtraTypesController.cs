using Bakery.Api.Contracts;
using Bakery.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Api.Controllers;

[ApiController]
[Route("extras")]
public class ExtraTypesController : ControllerBase
{
    private readonly BakeryDbContext _db;

    public ExtraTypesController(BakeryDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<ExtraTypeResponse>>> GetAll()
    {
        var extras = await _db.ExtraTypes
            .Select(e => new ExtraTypeResponse(e.Id, e.Name, e.DefaultPricePence))
            .ToListAsync();

        return Ok(extras);
    }
}