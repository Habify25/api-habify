using Microsoft.EntityFrameworkCore;
using Habify.Api.Data;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Repositories.Implementations;
using Habify.Api.Services.Interfaces;
using Habify.Api.Services;


var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// PostgreSQL DbContext, and register the DbContext
builder.Services.AddDbContext<HabifyDbContext>(options =>
//telling it to use PostgreSQL and the connection string from appsettings.json
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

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


var app = builder.Build();

// Middleware
// /ASP.NET Core uses wwwroot as the public static files folder. Anything inside it can be accessed via HTTP
var uploadsPath = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "uploads"); 
//combine to make wwwroot/uploads, ensuring it can be accessed from macos and windows, we never hardcode slashes
//Creates the folder if it doesn’t exist
Directory.CreateDirectory(uploadsPath);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve files from wwwroot (so /uploads/... is accessible)
app.UseHttpsRedirection();
app.UseStaticFiles();

// Auth comes later (JWT), but keep this here
app.UseAuthorization();

app.MapControllers();

// Simple health endpoint, useful for testing if the API is running
// app.MapGet("/health", () => Results.Ok("Habify API is running"));

app.Run();