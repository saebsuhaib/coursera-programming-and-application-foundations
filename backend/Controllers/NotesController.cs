using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using backend.Data;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/notes")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    // Retrieve the logged-in user's ID
    private int GetUserId()
    {
        return int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    // Retrieve only the user's own notes
    [HttpGet]
    public IActionResult GetNotes()
    {
        int userId = GetUserId();

        var notes = _context.Notes
            .Where(n => n.UserId == userId)
            .ToList();

        return Ok(notes);
    }

    // Create a note belonging to the logged-in user
    [HttpPost]
    public IActionResult CreateNote(NoteRequest request)
    {
        var note = new Note
        {
            Title = request.Title,
            Content = request.Content,
            UserId = GetUserId()
        };

        _context.Notes.Add(note);
        _context.SaveChanges();

        return Ok(note);
    }

    // Update only a note owned by the logged-in user
    [HttpPut("{id}")]
    public IActionResult UpdateNote(int id, NoteRequest request)
    {
        int userId = GetUserId();

        var note = _context.Notes.FirstOrDefault(
            n => n.Id == id && n.UserId == userId
        );

        if (note == null)
        {
            return NotFound();
        }

        note.Title = request.Title;
        note.Content = request.Content;

        _context.SaveChanges();

        return Ok(note);
    }

    // Delete only a note owned by the logged-in user
    [HttpDelete("{id}")]
    public IActionResult DeleteNote(int id)
    {
        int userId = GetUserId();

        var note = _context.Notes.FirstOrDefault(
            n => n.Id == id && n.UserId == userId
        );

        if (note == null)
        {
            return NotFound();
        }

        _context.Notes.Remove(note);
        _context.SaveChanges();

        return NoContent();
    }
}

// Information submitted when creating or editing a note
public class NoteRequest
{
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
}