using System.ComponentModel.DataAnnotations;

namespace FarmRegistryApp.Shared.Model;

public class User : BaseEntity
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [StringLength(100)]
    public required string FirstName { get; set; }
    [StringLength(100)]

    public required string LastName { get; set; }
    [StringLength(100)]
    public string? MiddleName { get; set; }
    [StringLength(10)]
    public required string BVN { get; set; }
    [StringLength(20)]
    public required string NIN { get; set; }
    [StringLength(100)]
    public required string Email { get; set; }
    [StringLength(100)]
    public required string Password { get; set; }
    [StringLength(25)]
    public required string PhoneNumber { get; set; }
    [StringLength(10)]
    public required string Gender { get; set; }
    [StringLength(15)]
    public required string Religion { get; set; }
    public string? Address { get; set; }
    [StringLength(50)]
    public string? IpAddress { get; set; }
    [StringLength(50)]
    public string? Role { get; set; }
    public DateTimeOffset? LastLogin { get; set; }
    public string? UserImage { get; set; }
    public string? FingerPrint { get; set; }
    public string? FingerPrint1 { get; set; }

}
