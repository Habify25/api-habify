using Microsoft.EntityFrameworkCore;
using Habify.Api.Data;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Repositories.Implementations;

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

// CORS (useful for bonus frontend later)
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowAll", policy =>
//         policy.AllowAnyOrigin()
//               .AllowAnyMethod()
//               .AllowAnyHeader());
// });

//Repositories
builder.Services.AddScoped<IHabitRepository, HabitRepository>();
builder.Services.AddScoped<ICheckinRepository, CheckinRepository>();
builder.Services.AddScoped<IGroupRepository, GroupRepository>();

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Auth comes later (JWT), but keep this here
app.UseAuthorization();

app.MapControllers();

// Simple health endpoint, useful for testing if the API is running
// app.MapGet("/health", () => Results.Ok("Habify API is running"));

app.Run();