using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class WorkOrder
{
    [Column("id")]
    public int Id { get; set; }

    [Column("appointment_id")]
    public int? AppointmentId { get; set; }

    [Column("machine_id")]
    public int MachineId { get; set; }

    [Column("employee_id")]
    public int EmployeeId { get; set; }

    [Column("description", TypeName = "text")]
    public string? Description { get; set; }

    [MaxLength(50), Column("status")]
    public string? Status { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    public MaintenanceAppointment? Appointment { get; set; }
    public Machine Machine { get; set; } = null!;
    public Employee Employee { get; set; } = null!;

    public ICollection<PurchaseRequest> PurchaseRequests { get; set; } = new List<PurchaseRequest>();
}