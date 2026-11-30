using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class Customer
{
    [Column("id")]
    public int Id { get; set; }

    [MaxLength(150), Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255), Column("address")]
    public string? Address { get; set; }

    [MaxLength(20), Column("postal_code")]
    public string? PostalCode { get; set; }

    [MaxLength(100), Column("city")]
    public string? City { get; set; }

    [MaxLength(150), Column("email")]
    public string? Email { get; set; }

    [MaxLength(30), Column("phone")]
    public string? Phone { get; set; }

    [MaxLength(50), Column("payment_method")]
    public string? PaymentMethod { get; set; }

    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    public ICollection<CreditAssessment> CreditAssessments { get; set; } = new List<CreditAssessment>();
}