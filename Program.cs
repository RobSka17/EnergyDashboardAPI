using EnergyDashboardAPI.Factories;
using EnergyDashboardAPI.Models;

var AllowSpecificOrigins = "_allowSpecificOrigins";
var DashboardClientDevServerOrigin = "http://localhost:5173";
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
   options.AddPolicy(
    name: AllowSpecificOrigins,
    policy =>
    {
       policy.WithOrigins(
        DashboardClientDevServerOrigin
       );
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(AllowSpecificOrigins);
app.UseHttpsRedirection();

app.MapGet("/sectors", () =>
{
    Sector[] sectors = SectorFactory.GetSectors();
    SectorsResponse response = new (sectors);
    return Results.Ok(response);
});

app.MapGet("/sector", (string name) =>
{
    try
    {
        Sector sector = SectorFactory.GetSector(name);
        if(string.IsNullOrEmpty(sector.Name)) return Results.NotFound();
        return Results.Ok(sector);
    }
    catch
    {
        return Results.InternalServerError();
    }
});

app.Run();
