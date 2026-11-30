using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class Quote
{
    [Column("id")]
    public int Id { get; set; }

    [Column("customer_id")]
    public int CustomerId { get; set; }

    [Column("employee_id")]
    public int EmployeeId { get; set; }

    [Column("quote_date", TypeName = "date")]
    public DateOnly? QuoteDate { get; set; }

    [MaxLength(50), Column("status")]
    public string? Status { get; set; }

    [Column("payment_period")]
    public int? PaymentPeriod { get; set; }

    [Column("notes", TypeName = "text")]
    public string? Notes { get; set; }

    [Column("total_amount", TypeName = "decimal(10,2)")]
    public decimal? TotalAmount { get; set; }

    public Customer Customer { get; set; } = null!;
    public Employee Employee { get; set; } = null!;

    public ICollection<QuoteItem> QuoteItems { get; set; } = new List<QuoteItem>();
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}