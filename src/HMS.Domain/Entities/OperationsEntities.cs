using HMS.Domain.Common;
using HMS.Domain.Enums;

namespace HMS.Domain.Entities;

public sealed class Room : AuditableEntity
{
    public string RoomNumber { get; set; } = string.Empty;
    public RoomType Type { get; set; }
    public string Floor { get; set; } = string.Empty;
    public decimal DailyCharge { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Bed> Beds { get; set; } = new List<Bed>();
}

public sealed class Bed : AuditableEntity
{
    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public string BedNumber { get; set; } = string.Empty;
    public BedStatus Status { get; set; } = BedStatus.Available;
}

public sealed class Medicine : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string GenericName { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public DateOnly ExpiryDate { get; set; }
    public int QuantityInStock { get; set; }
    public int ReorderLevel { get; set; }
    public decimal UnitPrice { get; set; }
}

public sealed class MedicineIssue : AuditableEntity
{
    public Guid PrescriptionId { get; set; }
    public Prescription Prescription { get; set; } = null!;
    public Guid MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTimeOffset IssuedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class LabTest : AuditableEntity
{
    public string TestCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string SampleType { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public sealed class LabTestBooking : AuditableEntity
{
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public Guid DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
    public Guid LabTestId { get; set; }
    public LabTest LabTest { get; set; } = null!;
    public DateTimeOffset OrderedAt { get; set; } = DateTimeOffset.UtcNow;
    public LabReportStatus Status { get; set; } = LabReportStatus.Ordered;
    public LabReport? Report { get; set; }
}

public sealed class LabReport : AuditableEntity
{
    public Guid LabTestBookingId { get; set; }
    public LabTestBooking LabTestBooking { get; set; } = null!;
    public string ResultSummary { get; set; } = string.Empty;
    public string? ReportFileUrl { get; set; }
    public DateTimeOffset ReportedAt { get; set; } = DateTimeOffset.UtcNow;
    public Guid? ReportedByUserId { get; set; }
    public AppUser? ReportedByUser { get; set; }
}

public sealed class Bill : AuditableEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public BillStatus Status { get; set; } = BillStatus.Draft;
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public DateTimeOffset IssuedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<BillItem> Items { get; set; } = new List<BillItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public sealed class BillItem : AuditableEntity
{
    public Guid BillId { get; set; }
    public Bill Bill { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Total => Quantity * UnitPrice;
}

public sealed class Payment : AuditableEntity
{
    public Guid BillId { get; set; }
    public Bill Bill { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public DateTimeOffset PaidAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class Staff : AuditableEntity
{
    public Guid? UserId { get; set; }
    public AppUser? User { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public StaffShift Shift { get; set; } = StaffShift.Morning;
    public decimal Salary { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly JoiningDate { get; set; }
}
