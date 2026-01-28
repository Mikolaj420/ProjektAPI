using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProjektController : ControllerBase {
    private readonly AppDbContext _context;
    public ProjektController(AppDbContext context) => _context = context;

    [HttpGet] // READ - Twoje i przypisane projekty
    public async Task<IActionResult> GetMyProjekty() {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var projekty = await _context.Projekty
            .Include(p => p.Zadania)
            .Where(p => p.UserId == userId || p.Zadania.Any(z => z.PrzypisanyUserId == userId))
            .ToListAsync();
        return Ok(projekty);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Projekt projekt) {
        projekt.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        _context.Projekty.Add(projekt);
        await _context.SaveChangesAsync();
        return Ok(projekt);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Projekt projekt) {
        if (id != projekt.Id) return BadRequest();
        _context.Entry(projekt).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) {
        var projekt = await _context.Projekty.FindAsync(id);
        if (projekt == null) return NotFound();
        _context.Projekty.Remove(projekt);
        await _context.SaveChangesAsync();
        return Ok();
    }
}
