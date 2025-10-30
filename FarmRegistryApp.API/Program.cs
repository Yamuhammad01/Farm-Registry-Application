using FarmRegistryApp.API;
using FarmRegistryApp.API.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.MapGet("/", () => "Oops!, The queen is in another castle!");

app.MapUserEndpoints();
app.MapFarmerEndpoints();
app.MapFarmEndpoints();

app.Run();
