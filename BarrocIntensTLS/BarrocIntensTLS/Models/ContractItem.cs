using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class ContractItem
{
    [Column("id")]
    public int Id { get; set; }

    [Column("contract_id")]
    public int ContractId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    [Column("unit_price", TypeName = "decimal(10,2)")]
    public decimal? UnitPrice { get; set; }

    public Contract Contract { get; set; } = null!;
    public Product Product { get; set; } = null!;
}