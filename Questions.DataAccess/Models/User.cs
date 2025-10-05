using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Questions.DataAccess.Models;

public class User: IdentityUser
{
    [Required] [MaxLength(50)]
    public string Name { get; set; } = null!;

    public bool IsLoggedIn { get; set; } = false;
}