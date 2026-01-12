using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.Auth;

public class RegisterRequestDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    //this means that the password is empty by default, but it must be provided by the user and must be at least 6 characters long
    public string Password { get; set; } = string.Empty; 
}
