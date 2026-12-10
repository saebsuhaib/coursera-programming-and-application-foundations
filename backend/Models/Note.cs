namespace backend.Models;

// Defines the structure of a note
public class Note
{
    // Unique ID for each note
    public int Id { get; set; }
    // Title of the note
    public string Title { get; set; } = "";
    // Contents of the note
    public string Content { get; set; } = "";
}