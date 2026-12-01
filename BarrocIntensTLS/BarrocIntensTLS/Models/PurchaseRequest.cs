using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class PurchaseRequest
{
    [Column("id")]
    public int Id { get; set; }

    [Column("work_order_id")]
    public int? WorkOrderId { get; set; }

    [Column("requested_by")]
    public int RequestedBy { get; set; }

    [MaxLength(50), Column("status")]
    public string? Status { get; set; }

    [Column("request_date")]
    public DateTime? RequestDate { get; set; }

    public WorkOrder? WorkOrder { get; set; }
    public Employee RequestedByEmployee { get; set; } = null!;

    public ICollection<PurchaseRequestItem> PurchaseRequestItems { get; set; } = new List<PurchaseRequestItem>();
}