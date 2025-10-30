using FarmRegistryApp.Shared.Model;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;

namespace FarmRegistryApp.API.Endpoints;

public static class FarmEndpoints
{
    public static void MapFarmEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/farms");

        group.MapGet("/", async (AppDbContext db) =>
            await db.Farms.ToListAsync());

        group.MapGet("/{id}", async (string id, AppDbContext db) =>
            await db.Farms.FindAsync(id) is Farm farm
                ? Results.Ok(farm)
                : Results.NotFound());

        group.MapPost("/", async (Farm farm, AppDbContext db) =>
        {
            farm.Id = Guid.NewGuid().ToString();
            db.Farms.Add(farm);
            await db.SaveChangesAsync();
            return Results.Created($"/farms/{farm.Id}", farm);
        });

        group.MapPut("/{id}", async (string id, Farm updated, AppDbContext db) =>
        {
            var farm = await db.Farms.FindAsync(id);
            if (farm is null) return Results.NotFound();

            // Update fields
            farm.Name = updated.Name;
            farm.Description = updated.Description;
            farm.Hecter = updated.Hecter;
            farm.Items = updated.Items;
            farm.State = updated.State;
            farm.Lga = updated.Lga;
            farm.Ward = updated.Ward;
            farm.Address = updated.Address;
            farm.StartDate = updated.StartDate;
            farm.EndDate = updated.EndDate;
            farm.FarmerId = updated.FarmerId;

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id}", async (string id, AppDbContext db) =>
        {
            var farm = await db.Farms.FindAsync(id);
            if (farm is null) return Results.NotFound();

            db.Farms.Remove(farm);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}

