using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class MaintenanceAppointment
{
    [Column("id")]
    public int Id { get; set; }

    [Column("machine_id")]
    public int MachineId { get; set; }

    [Column("employee_id")]
    public int? EmployeeId { get; set; }

    [Column("scheduled_date")]
    public DateTime? ScheduledDate { get; set; }

    [MaxLength(50), Column("status")]
    public string? Status { get; set; }

    [Column("notes", TypeName = "text")]
    public string? Notes { get; set; }

    public Machine Machine { get; set; } = null!;
    public Employee? Employee { get; set; }

    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}