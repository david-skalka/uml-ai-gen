using System.ComponentModel.DataAnnotations;

namespace TodoAppApi.Models;

public class User
{
    public int Id { get; init; }

    [Required] public string Login { get; set; } = "";

    public string Password { get; set; } = "";

    public string Role { get; set; } = "User";
}