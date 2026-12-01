using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class Order
{
    [Column("id")]
    public int Id { get; set; }

    [Column("contract_id")]
    public int ContractId { get; set; }

    [Column("order_date", TypeName = "date")]
    public DateOnly? OrderDate { get; set; }

    [MaxLength(50), Column("status")]
    public string? Status { get; set; }

    public Contract Contract { get; set; } = null!;

    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}