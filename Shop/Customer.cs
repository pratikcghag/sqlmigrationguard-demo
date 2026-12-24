using System.ComponentModel.DataAnnotations;

namespace Shop;

public class Customer
{
    public int Id { get; set; }

    [MaxLength(200)]
    public required string Name { get; set; }

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }
}
