using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class Machine
{
    [Column("id")]
    public int Id { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("contract_id")]
    public int? ContractId { get; set; }

    [MaxLength(100), Column("serial_number")]
    public string? SerialNumber { get; set; }

    [MaxLength(50), Column("status")]
    public string? Status { get; set; }

    public Product Product { get; set; } = null!;
    public Contract? Contract { get; set; }

    public ICollection<MaintenanceAppointment> MaintenanceAppointments { get; set; } = new List<MaintenanceAppointment>();
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}