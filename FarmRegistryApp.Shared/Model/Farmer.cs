using System.ComponentModel.DataAnnotations;

namespace FarmRegistryApp.Shared.Model;

public class Farmer : BaseEntity
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [StringLength(100)]
    public required string FirstName { get; set; }
    [StringLength(100)]
    public required string LastName { get; set; }
    [StringLength(10)]
    public required string BVN { get; set; }
    [StringLength(20)]
    public required string NIN { get; set; }
    [StringLength(100)]
    public string? MiddleName { get; set; }
    public required DateOnly DateOfBirth { get; set; }
    [StringLength(100)]
    public string? Email { get; set; }
    [StringLength(50)]
    public string? State { get; set; }
    [StringLength(50)]
    public string? Lga { get; set; }
    [StringLength(50)]
    public string? Ward { get; set; }
    [StringLength(11)]
    public required string PhoneNumber { get; set; }
    [StringLength(50)]
    public string? OtherPhoneNumber { get; set; }
    [StringLength(10)]
    public string? Gender { get; set; }
    [StringLength(15)]
    public string? Religion { get; set; }
    public string? Address { get; set; }
    public string? UserImage { get; set; }
    public string? FingerPrint { get; set; }
    public string? FingerPrint1 { get; set; }
    public string? IdCardImage { get; set; }
    public string? IdCardNumber { get; set; }
    [StringLength(250)]
    public string? NoKName { get; set; }
    [StringLength(25)]
    public string? NoKPhoneNumber { get; set; }
    public string? NoKAddress { get; set; }
    [StringLength(25)]
    public string? NoKRelationship { get; set; }


    public ICollection<Farm> Farms { get; set; }
}
