namespace backend.Models;

// Defines a saved note
public class Note
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";

    // Identifies the owner of the note
    public int UserId { get; set; }
}