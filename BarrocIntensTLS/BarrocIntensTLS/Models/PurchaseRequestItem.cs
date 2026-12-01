using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class PurchaseRequestItem
{
    [Column("id")]
    public int Id { get; set; }

    [Column("request_id")]
    public int RequestId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    public PurchaseRequest Request { get; set; } = null!;
    public Product Product { get; set; } = null!;
}