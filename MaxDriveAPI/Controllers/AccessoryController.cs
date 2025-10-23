using MaxDriveAPI.Data;
using MaxDriveAPI.Dtos;
using MaxDriveAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaxDriveAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccessoryController(ApplicationDbContext db) : ControllerBase
{
    // GET /api/Accessory?page=1&pageSize=10&search=usb
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AccessoryDto>>> GetAll(
        int page = 1, int pageSize = 10, string? search = null)
    {
        if (page <= 0 || pageSize <= 0) return BadRequest("page and pageSize must be > 0.");

        var query = db.Accessories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a => a.Name.Contains(search));

        var items = await query
            .OrderBy(a => a.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AccessoryDto(a.Id, a.Name, a.Description, a.Price, a.Stock))
            .ToListAsync();

        return Ok(items);
    }

    // GET /api/Accessory/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AccessoryDto>> Get(int id)
    {
        var a = await db.Accessories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return a is null
            ? NotFound()
            : Ok(new AccessoryDto(a.Id, a.Name, a.Description, a.Price, a.Stock));
    }

    // POST /api/Accessory
    [HttpPost]
    public async Task<ActionResult<AccessoryDto>> Create([FromBody] AccessoryCreateDto dto)
    {
        var a = new Accessory
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock
        };

        db.Accessories.Add(a);
        await db.SaveChangesAsync();

        var result = new AccessoryDto(a.Id, a.Name, a.Description, a.Price, a.Stock);
        return CreatedAtAction(nameof(Get), new { id = a.Id }, result);
    }

    // PUT /api/Accessory/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AccessoryUpdateDto dto)
    {
        var a = await db.Accessories.FindAsync(id);
        if (a is null) return NotFound();

        a.Name = dto.Name;
        a.Description = dto.Description;
        a.Price = dto.Price;
        a.Stock = dto.Stock;

        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/Accessory/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await db.Accessories.FindAsync(id);
        if (a is null) return NotFound();

        db.Accessories.Remove(a);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
 