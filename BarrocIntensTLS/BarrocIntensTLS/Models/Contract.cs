using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class Contract
{
    [Column("id")]
    public int Id { get; set; }

    [Column("quote_id")]
    public int QuoteId { get; set; }

    [Column("customer_id")]
    public int CustomerId { get; set; }

    [Column("start_date", TypeName = "date")]
    public DateOnly? StartDate { get; set; }

    [Column("end_date", TypeName = "date")]
    public DateOnly? EndDate { get; set; }

    [Column("payment_period")]
    public int? PaymentPeriod { get; set; }

    [MaxLength(50), Column("status")]
    public string? Status { get; set; }

    [Column("signed_at")]
    public DateTime? SignedAt { get; set; }

    [Column("terminated_at")]
    public DateTime? TerminatedAt { get; set; }

    public Quote Quote { get; set; } = null!;
    public Customer Customer { get; set; } = null!;

    public ICollection<ContractItem> ContractItems { get; set; } = new List<ContractItem>();
    public ICollection<Machine> Machines { get; set; } = new List<Machine>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}