using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ZadanieController : ControllerBase {
    private readonly AppDbContext _context;
    public ZadanieController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Zadanie>>> GetZadania() => await _context.Zadania.ToListAsync();

    [HttpPost]
    public async Task<IActionResult> Create(Zadanie zadanie) {
        _context.Zadania.Add(zadanie);
        await _context.SaveChangesAsync();
        return Ok(zadanie);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) {
        var zadanie = await _context.Zadania.FindAsync(id);
        if (zadanie == null) return NotFound();
        _context.Zadania.Remove(zadanie);
        await _context.SaveChangesAsync();
        return Ok();
    }
}
