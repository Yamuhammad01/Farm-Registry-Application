using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FarmRegistryApp.Shared.Model;

public class Farm : BaseEntity
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [StringLength(250)]
    public required string Name { get; set; }
    public string? Description { get; set; }
    [Precision(18, 4)]
    public decimal? Hecter { get; set; }
    [StringLength(250)]
    public string Items { get; set; }
    [StringLength(50)]
    public string? State { get; set; }
    [StringLength(50)]
    public string? Lga { get; set; }
    [StringLength(50)]
    public string? Ward { get; set; }
    public string? Address { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string FarmerId { get; set; }

    public Farmer Farmer { get; set; }
}
