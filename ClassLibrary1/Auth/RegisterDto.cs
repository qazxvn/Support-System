using System.ComponentModel.DataAnnotations;

namespace ClassLibrary1.Auth;

public record RegisterDto
{
    [Required]
    [EmailAddress]
    public string Email { get; init; }
    
    [Required]
    [DataType(DataType.Password)]
    [MinLength(8)]
    public string Password { get; init; }
    
    [Required]
    public string UserName { get; init; }
    
    [Required]
    public string Role { get; init; }
};