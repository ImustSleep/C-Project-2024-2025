using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesLite.Api.Data;
using NotesLite.Api.Models;

namespace NotesLite.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly NotesDbContext _db;
    public NotesController(NotesDbContext db) => _db = db;

    // GET: /api/notes?q=search
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetAll([FromQuery] string? q)
    {
        var query = _db.Notes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var qq = q.ToLower();
            query = query.Where(n =>
                (n.Title != null && n.Title.ToLower().Contains(qq)) ||
                (n.Content != null && n.Content.ToLower().Contains(qq)));
        }
        var list = await query
            .OrderByDescending(n => n.Id)
            .ToListAsync();
        return Ok(list);
    }

    // GET: /api/notes/2
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Note>> Get(int id)
    {
        var note = await _db.Notes.FindAsync(id);
        return note is null ? NotFound() : Ok(note);
    }

    // POST: /api/notes
    [HttpPost]
    public async Task<ActionResult<Note>> Create(Note note)
    {
        note.CreatedAt = DateTime.UtcNow;
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = note.Id }, note);
    }

    // PUT: /api/notes/2
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Note note)
    {
        var existing = await _db.Notes.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Title = note.Title;
        existing.Content = note.Content;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: /api/notes/2
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.Notes.FindAsync(id);
        if (existing is null) return NotFound();

        _db.Notes.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
