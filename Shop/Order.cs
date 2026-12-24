using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Precision(18, 2)]
    public decimal Total { get; set; }

    [MaxLength(20)]
    public string? Status { get; set; }

    [MaxLength(20)]
    public string? LegacyCode { get; set; }

    [MaxLength(3)]
    public string? Currency { get; set; }
}
