using FarmRegistryApp.Shared.Model;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;

namespace FarmRegistryApp.API.Endpoints;

public static class FarmerEndpoints
{
    public static void MapFarmerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/farmers");

        group.MapGet("/", async (AppDbContext db) =>
            await db.Farmers.ToListAsync());

        group.MapGet("/{id}", async (string id, AppDbContext db) =>
            await db.Farmers.FindAsync(id) is Farmer farmer
                ? Results.Ok(farmer)
                : Results.NotFound());

        group.MapGet("/{id}/with-farms", async (string id, AppDbContext db) =>
            await db.Farmers.Include(f => f.Farms)
                .FirstOrDefaultAsync(f => f.Id == id) is Farmer farmer
                ? Results.Ok(farmer)
                : Results.NotFound());

        group.MapPost("/", async (Farmer farmer, AppDbContext db) =>
        {
            farmer.Id = Guid.NewGuid().ToString();
            db.Farmers.Add(farmer);
            await db.SaveChangesAsync();
            return Results.Created($"/farmers/{farmer.Id}", farmer);
        });

        group.MapPut("/{id}", async (string id, Farmer updated, AppDbContext db) =>
        {
            var farmer = await db.Farmers.FindAsync(id);
            if (farmer is null) return Results.NotFound();

            // Update fields
            farmer.FirstName = updated.FirstName;
            farmer.LastName = updated.LastName;
            farmer.BVN = updated.BVN;
            farmer.NIN = updated.NIN;
            farmer.MiddleName = updated.MiddleName;
            farmer.DateOfBirth = updated.DateOfBirth;
            farmer.Email = updated.Email;
            farmer.State = updated.State;
            farmer.Lga = updated.Lga;
            farmer.Ward = updated.Ward;
            farmer.PhoneNumber = updated.PhoneNumber;
            farmer.OtherPhoneNumber = updated.OtherPhoneNumber;
            farmer.Gender = updated.Gender;
            farmer.Religion = updated.Religion;
            farmer.Address = updated.Address;
            farmer.UserImage = updated.UserImage;
            farmer.FingerPrint = updated.FingerPrint;
            farmer.FingerPrint1 = updated.FingerPrint1;
            farmer.IdCardImage = updated.IdCardImage;
            farmer.IdCardNumber = updated.IdCardNumber;
            farmer.NoKName = updated.NoKName;
            farmer.NoKPhoneNumber = updated.NoKPhoneNumber;
            farmer.NoKAddress = updated.NoKAddress;
            farmer.NoKRelationship = updated.NoKRelationship;

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id}", async (string id, AppDbContext db) =>
        {
            var farmer = await db.Farmers.FindAsync(id);
            if (farmer is null) return Results.NotFound();

            db.Farmers.Remove(farmer);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}

