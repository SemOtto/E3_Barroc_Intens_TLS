using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class QuoteItem
{
    [Column("id")]
    public int Id { get; set; }

    [Column("quote_id")]
    public int QuoteId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    [Column("unit_price", TypeName = "decimal(10,2)")]
    public decimal? UnitPrice { get; set; }

    public Quote Quote { get; set; } = null!;
    public Product Product { get; set; } = null!;
}