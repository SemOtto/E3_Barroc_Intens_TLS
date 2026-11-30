using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class Delivery
{
    [Column("id")]
    public int Id { get; set; }

    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("employee_id")]
    public int? EmployeeId { get; set; }

    [Column("delivery_date")]
    public DateTime? DeliveryDate { get; set; }

    [Column("installation_date")]
    public DateTime? InstallationDate { get; set; }

    [MaxLength(50), Column("status")]
    public string? Status { get; set; }

    [Column("customer_confirmed")]
    public bool? CustomerConfirmed { get; set; }

    public Order Order { get; set; } = null!;
    public Employee? Employee { get; set; }
}