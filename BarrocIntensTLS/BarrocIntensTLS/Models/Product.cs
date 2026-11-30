using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class Product
{
    [Column("id")]
    public int Id { get; set; }

    [MaxLength(150), Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50), Column("type")]
    public string Type { get; set; } = string.Empty;

    [Column("description", TypeName = "text")]
    public string? Description { get; set; }

    [Column("price", TypeName = "decimal(10,2)")]
    public decimal? Price { get; set; }

    [Column("stock_quantity")]
    public int? StockQuantity { get; set; }

    [Column("is_available")]
    public bool? IsAvailable { get; set; }

    public ICollection<QuoteItem> QuoteItems { get; set; } = new List<QuoteItem>();
    public ICollection<ContractItem> ContractItems { get; set; } = new List<ContractItem>();
    public ICollection<Machine> Machines { get; set; } = new List<Machine>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<PurchaseRequestItem> PurchaseRequestItems { get; set; } = new List<PurchaseRequestItem>();
}