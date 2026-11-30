using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class CreditAssessment
{
    [Column("id")]
    public int Id { get; set; }

    [Column("customer_id")]
    public int CustomerId { get; set; }

    [Column("employee_id")]
    public int? EmployeeId { get; set; }

    [MaxLength(50), Column("result")]
    public string? Result { get; set; }

    [Column("notes", TypeName = "text")]
    public string? Notes { get; set; }

    [Column("assessed_at")]
    public DateTime? AssessedAt { get; set; }

    public Customer Customer { get; set; } = null!;
    public Employee? Employee { get; set; }
}