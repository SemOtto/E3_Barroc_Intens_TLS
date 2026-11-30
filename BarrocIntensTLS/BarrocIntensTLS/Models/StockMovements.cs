using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class StockMovement
{
    [Column("id")]
    public int Id { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("employee_id")]
    public int? EmployeeId { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    [MaxLength(50), Column("movement_type")]
    public string? MovementType { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    public Product Product { get; set; } = null!;
    public Employee? Employee { get; set; }
}