using FarmRegistryApp.Shared.Model;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;

namespace FarmRegistryApp.API.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users");

        group.MapGet("/", async (AppDbContext db) =>
            await db.Users.ToListAsync());

        group.MapGet("/{id}", async (string id, AppDbContext db) =>
            await db.Users.FindAsync(id) is User user
                ? Results.Ok(user)
                : Results.NotFound());

        group.MapPost("/", async (User user, AppDbContext db) =>
        {
            user.Id = Guid.NewGuid().ToString();

            // Optional: Hash password here before storing
            // user.Password = HashPassword(user.Password);

            db.Users.Add(user);
            await db.SaveChangesAsync();
            return Results.Created($"/users/{user.Id}", user);
        });

        group.MapPut("/{id}", async (string id, User updated, AppDbContext db) =>
        {
            var user = await db.Users.FindAsync(id);
            if (user is null) return Results.NotFound();

            user.FirstName = updated.FirstName;
            user.LastName = updated.LastName;
            user.MiddleName = updated.MiddleName;
            user.BVN = updated.BVN;
            user.NIN = updated.NIN;
            user.Email = updated.Email;
            user.Password = updated.Password; // Consider hashing here too
            user.PhoneNumber = updated.PhoneNumber;
            user.Gender = updated.Gender;
            user.Religion = updated.Religion;
            user.Address = updated.Address;
            user.IpAddress = updated.IpAddress;
            user.Role = updated.Role;
            user.LastLogin = updated.LastLogin;
            user.UserImage = updated.UserImage;
            user.FingerPrint = updated.FingerPrint;
            user.FingerPrint1 = updated.FingerPrint1;

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id}", async (string id, AppDbContext db) =>
        {
            var user = await db.Users.FindAsync(id);
            if (user is null) return Results.NotFound();

            db.Users.Remove(user);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
