using Microsoft.AspNetCore.Mvc;
using backend.Data;
using backend.Models;

namespace backend.Controllers;

// Handles requests for notes
[ApiController]
[Route("api/notes")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;

    // Connect to the database context
    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    // Retrieve all saved notes
    [HttpGet]
    public List<Note> GetNotes()
    {
        return _context.Notes.ToList();
    }

    // Create and save a new note
    [HttpPost]
    public Note CreateNote(Note note)
    {
        _context.Notes.Add(note);
        _context.SaveChanges();

        return note;
    }

    // Update an existing note
    [HttpPut("{id}")]
    public IActionResult UpdateNote(int id, Note updatedNote)
    {
        // Find the note by its ID
        var note = _context.Notes.Find(id);

        // Check if the note exists
        if (note == null)
        {
            return NotFound();
        }

        // Update the note
        note.Title = updatedNote.Title;
        note.Content = updatedNote.Content;

        // Save changes to the database
        _context.SaveChanges();

        return Ok(note);
    }

    // Delete an existing note
    [HttpDelete("{id}")]
    public IActionResult DeleteNote(int id)
    {
        // Find the note by its ID
        var note = _context.Notes.Find(id);

        // Check if the note exists
        if (note == null)
        {
            return NotFound();
        }

        // Remove the note from the database
        _context.Notes.Remove(note);
        _context.SaveChanges();

        return NoContent();
    }
}