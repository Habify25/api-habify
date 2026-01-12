namespace Habify.Api.Dtos.Auth;

public class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;   //this is the JWT token that will be used for authentication
    public DateTime ExpiresAtUtc { get; set; }          // this is the expiration time of the token in UTC, so how long the token is valid
}
