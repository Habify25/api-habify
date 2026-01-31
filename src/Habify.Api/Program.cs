using Microsoft.EntityFrameworkCore;
using Habify.Api.Data;
using Habify.Api.Auth;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Repositories.Implementations;
using Habify.Api.Services.Interfaces;
using Habify.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();


// PostgreSQL DbContext, and register the DbContext
builder.Services.AddDbContext<HabifyDbContext>(options =>
//telling it to use PostgreSQL and the connection string from appsettings.json
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Identity (User + Roles)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<HabifyDbContext>()
    .AddDefaultTokenProviders();

// CORS (useful for bonus frontend later), if we want to all api from frontend
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowAll", policy =>
//         policy.AllowAnyOrigin()
//               .AllowAnyMethod()
//               .AllowAnyHeader());
// });

// Dependency Injection
//Repositories
builder.Services.AddScoped<IHabitRepository, HabitRepository>();
builder.Services.AddScoped<ICheckinRepository, CheckinRepository>();
builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IUserGroupRepository, UserGroupRepository>();

// Services 
builder.Services.AddScoped<IHabitService, HabitService>();
builder.Services.AddScoped<ICheckinService, CheckinService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IUserGroupService, UserGroupService>(); //this will be needed later when we have auth 
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IUserStatsService, UserStatsService>();
// Auth Service
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// needed for reading JWT user
builder.Services.AddHttpContextAccessor();

// User Context Service
builder.Services.AddScoped<UserContextService>();

//what this does is to read the JWT settings from appsettings.json and configure the authentication middleware to use JWT Bearer tokens
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"]!;     //The ! means “I’m sure it exists” (if missing, you’ll get a runtime error)
var jwtIssuer = jwtSection["Issuer"]!;
var jwtAudience = jwtSection["Audience"]!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
    });

builder.Services.AddAuthorization();



var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await RoleSeeder.SeedRolesAsync(roleManager);
}

// Middleware
// /ASP.NET Core uses wwwroot as the public static files folder. Anything inside it can be accessed via HTTP
var uploadsPath = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "uploads"); 
//combine to make wwwroot/uploads, ensuring it can be accessed from macos and windows, we never hardcode slashes
//Creates the folder if it doesn’t exist
Directory.CreateDirectory(uploadsPath);

//Removed swagger because the openApi made building errors --> couldn't fix
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

// Serve files from wwwroot (so /uploads/... is accessible)
//app.UseHttpsRedirection();
app.UseStaticFiles();

// Auth comes later (JWT), but keep this here
app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

// Simple health endpoint, useful for testing if the API is running, before we have more controllers
// app.MapGet("/health", () => Results.Ok("Habify API is running"));

app.Run();
