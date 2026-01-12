using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Habify.Api.Auth;
using Habify.Api.Dtos.Auth;
using Habify.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Habify.Api.Services
{
    /// <summary>
    /// Handles all authentication logic:
    /// - User registration
    /// - User login
    /// - Password hashing (via Identity)
    /// - Role assignment
    /// - JWT token generation
    /// 
    /// Controllers stay thin and only call this service.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration config)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _config = config;
        }

        // ============================================================
        // REGISTER
        // ============================================================
        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            // Check if email is already used
            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                throw new Exception("Email already in use");

            // Create Identity user object
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };

            // Identity handles password hashing internally
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                // Collect Identity errors into a readable message
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new Exception($"Registration failed: {errors}");
            }

            // Ensure the default "User" role exists
            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole("User"));

            // Assign the default role to the new user
            await _userManager.AddToRoleAsync(user, "User");

            // Return a JWT token for immediate login
            return await GenerateJwtTokenAsync(user);
        }

        // ============================================================
        // LOGIN
        // ============================================================
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            // Find user by email
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new Exception("Invalid email or password");

            // Validate password using Identity's hashing system
            var validPassword = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!validPassword)
                throw new Exception("Invalid email or password");

            // Generate and return JWT token
            return await GenerateJwtTokenAsync(user);
        }

        // ============================================================
        // JWT GENERATION
        // ============================================================
        /// <summary>
        /// Creates a signed JWT token containing:
        /// - UserId (sub)
        /// - Email
        /// - Role claims
        /// - Expiration time
        /// </summary>
        private async Task<AuthResponseDto> GenerateJwtTokenAsync(ApplicationUser user)
        {
            // Read JWT settings from appsettings.json
            var jwtSection = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Load user roles (User, Admin, etc.)
            var roles = await _userManager.GetRolesAsync(user);

            // Standard JWT claims
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),          // Unique user ID
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),    // Email
                new Claim(ClaimTypes.NameIdentifier, user.Id)             // For HttpContext.User
            };

            // Add role claims (important for [Authorize(Roles="...")])
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            // Token expiration
            var expires = DateTime.UtcNow.AddMinutes(int.Parse(jwtSection["ExpiresMinutes"]!));

            // Build the JWT token
            var token = new JwtSecurityToken(
                issuer: jwtSection["Issuer"],
                audience: jwtSection["Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            // Return token + expiration
            return new AuthResponseDto
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAtUtc = expires
            };
        }
    }
}