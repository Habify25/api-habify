using System.Text;
using Habify.Api.Auth;
using Habify.Api.Data;
using Habify.Api.Repositories.Implementations;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services;
using Habify.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// PostgreSQL DbContext
builder.Services.AddDbContext<HabifyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Identity (User + Roles)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<HabifyDbContext>()
    .AddDefaultTokenProviders();

// needed for reading JWT user
builder.Services.AddHttpContextAccessor();

// User Context Service
builder.Services.AddScoped<UserContextService>();

// ===============================
// JWT Auth (IMPORTANT FIX HERE)
// ===============================
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"]!;
var jwtIssuer = jwtSection["Issuer"]!;
var jwtAudience = jwtSection["Audience"]!;

builder.Services.AddAuthentication(options =>
{
    // ✅ Force JWT bearer as the default scheme (fixes 401 with Identity cookies)
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),

        ClockSkew = TimeSpan.FromSeconds(30)
    };

    // ✅ helps you see WHY it fails (check WWW-Authenticate header)
    options.IncludeErrorDetails = true;
});

builder.Services.AddAuthorization();

// ===============================
// Dependency Injection
// ===============================

// Repositories
builder.Services.AddScoped<IHabitRepository, HabitRepository>();
builder.Services.AddScoped<ICheckinRepository, CheckinRepository>();
builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IUserGroupRepository, UserGroupRepository>();

// Services
builder.Services.AddScoped<IHabitService, HabitService>();
builder.Services.AddScoped<ICheckinService, CheckinService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IUserGroupService, UserGroupService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IUserStatsService, UserStatsService>();

// Auth
builder.Services.AddScoped<IAuthService, AuthService>();

// (Optional) If you use TokenService separately somewhere, register it too:
// builder.Services.AddScoped<ITokenService, TokenService>();

var app = builder.Build();

// Seed roles on startup
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await RoleSeeder.SeedRolesAsync(roleManager);
}

// Static uploads folder
var uploadsPath = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "uploads");
Directory.CreateDirectory(uploadsPath);

// Middleware
app.UseStaticFiles();

// ✅ Order matters: Authentication BEFORE Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
