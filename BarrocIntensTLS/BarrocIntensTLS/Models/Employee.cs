using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarrocIntensTLS.Models;

public class Employee
{
    [Column("id")]
    public int Id { get; set; }

    [Column("department_id")]
    public int DepartmentId { get; set; }

    [MaxLength(150), Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150), Column("email")]
    public string? Email { get; set; }

    [MaxLength(255), Column("password_hash")]
    public string? PasswordHash { get; set; }

    [MaxLength(100), Column("role")]
    public string? Role { get; set; }

    [Column("is_active")]
    public bool? IsActive { get; set; }

    public Department Department { get; set; } = null!;

    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
    public ICollection<MaintenanceAppointment> MaintenanceAppointments { get; set; } = new List<MaintenanceAppointment>();
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
    public ICollection<CreditAssessment> CreditAssessments { get; set; } = new List<CreditAssessment>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<PurchaseRequest> PurchaseRequests { get; set; } = new List<PurchaseRequest>();
    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}