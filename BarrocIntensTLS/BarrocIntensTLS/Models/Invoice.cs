using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class Invoice
{
    [Column("id")]
    public int Id { get; set; }

    [Column("contract_id")]
    public int ContractId { get; set; }

    [MaxLength(50), Column("invoice_number")]
    public string? InvoiceNumber { get; set; }

    [Column("invoice_date", TypeName = "date")]
    public DateOnly? InvoiceDate { get; set; }

    [Column("due_date", TypeName = "date")]
    public DateOnly? DueDate { get; set; }

    [Column("total_amount", TypeName = "decimal(10,2)")]
    public decimal? TotalAmount { get; set; }

    [MaxLength(50), Column("payment_status")]
    public string? PaymentStatus { get; set; }

    [Column("paid_at")]
    public DateTime? PaidAt { get; set; }

    public Contract Contract { get; set; } = null!;
}