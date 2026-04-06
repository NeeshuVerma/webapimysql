using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 👇 IMPORTANT (controllers enable karo)
builder.Services.AddControllers();

var app = builder.Build();

// 👇 IMPORTANT
app.MapControllers();

app.MapGet("/", () => "Hello World!");

app.Run();