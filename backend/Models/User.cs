using System.ComponentModel.DataAnnotations;

namespace backend.Models;

// Defines a registered user
public class User
{
    public int Id { get; set; }

    [MaxLength(254)]
    public string Email { get; set; } = "";

    public string PasswordHash { get; set; } = "";
}