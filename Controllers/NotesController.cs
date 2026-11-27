using CampusNotesHub.Api.Interfaces;
using CampusNotesHub.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusNotesHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly INoteRepository _repository;

    // Dependency Injection හරහා repository එක මෙතැනට ලැබෙනවා
    public NotesController(INoteRepository repository)
    {
        _repository = repository;
    }

    // GET: api/notes
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var notes = await _repository.GetAllAsync();
        return Ok(notes);
    }

    // GET: api/notes/search?subject=TICT1233
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string subject)
    {
        var results = await _repository.SearchBySubjectAsync(subject);
        return Ok(results);
    }

    // POST: api/notes
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LectureNote note)
    {
        await _repository.AddAsync(note);
        return CreatedAtAction(nameof(GetAll), new { id = note.Id }, note);
    }

    // DELETE: api/notes/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = "Note not found" });
        }
        return NoContent();
    }
}