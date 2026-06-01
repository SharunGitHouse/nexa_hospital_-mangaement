using HMS.Application.Contracts;
using HMS.Domain.Common;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HMS.Infrastructure.Persistence;

public sealed class HospitalDbContext : DbContext, IUnitOfWork
{
    private readonly IUserContext? _userContext;

    public HospitalDbContext(DbContextOptions<HospitalDbContext> options, IUserContext? userContext = null)
        : base(options)
    {
        _userContext = userContext;
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<DoctorAvailability> DoctorAvailabilities => Set<DoctorAvailability>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<OpdVisit> OpdVisits => Set<OpdVisit>();
    public DbSet<InpatientAdmission> InpatientAdmissions => Set<InpatientAdmission>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Bed> Beds => Set<Bed>();
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<MedicineIssue> MedicineIssues => Set<MedicineIssue>();
    public DbSet<LabTest> LabTests => Set<LabTest>();
    public DbSet<LabTestBooking> LabTestBookings => Set<LabTestBooking>();
    public DbSet<LabReport> LabReports => Set<LabReport>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<BillItem> BillItems => Set<BillItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Staff> Staff => Set<Staff>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigureAuditingFilters(modelBuilder);
        ConfigurePrecision(modelBuilder);
        ConfigureIndexes(modelBuilder);
        ConfigureRelationships(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditInfo()
    {
        var now = DateTimeOffset.UtcNow;
        var user = _userContext?.UserName ?? "system";

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedBy = user;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = user;
            }

            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = user;
            }
        }
    }

    private static void ConfigureAuditingFilters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Patient>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Doctor>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<DoctorAvailability>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Appointment>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<OpdVisit>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<InpatientAdmission>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Room>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Bed>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Medicine>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<MedicineIssue>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<LabTest>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<LabTestBooking>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<LabReport>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Prescription>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<PrescriptionItem>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Bill>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<BillItem>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Payment>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Staff>().HasQueryFilter(x => !x.IsDeleted);
    }

    private static void ConfigurePrecision(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>().Property(x => x.ConsultationFee).HasPrecision(18, 2);
        modelBuilder.Entity<Room>().Property(x => x.DailyCharge).HasPrecision(18, 2);
        modelBuilder.Entity<Medicine>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<LabTest>().Property(x => x.Price).HasPrecision(18, 2);
        modelBuilder.Entity<MedicineIssue>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Bill>().Property(x => x.SubTotal).HasPrecision(18, 2);
        modelBuilder.Entity<Bill>().Property(x => x.TaxAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Bill>().Property(x => x.DiscountAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Bill>().Property(x => x.GrandTotal).HasPrecision(18, 2);
        modelBuilder.Entity<BillItem>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Payment>().Property(x => x.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Staff>().Property(x => x.Salary).HasPrecision(18, 2);
    }

    private static void ConfigureIndexes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<AppUser>().HasIndex(x => x.UserName).IsUnique();
        modelBuilder.Entity<Patient>().HasIndex(x => x.PatientNumber).IsUnique();
        modelBuilder.Entity<Doctor>().HasIndex(x => x.EmployeeCode).IsUnique();
        modelBuilder.Entity<DoctorAvailability>().HasIndex(x => new { x.DoctorId, x.DayOfWeek });
        modelBuilder.Entity<Appointment>().HasIndex(x => new { x.DoctorId, x.AppointmentAt });
        modelBuilder.Entity<Appointment>().HasIndex(x => new { x.PatientId, x.AppointmentAt });
        modelBuilder.Entity<Room>().HasIndex(x => x.RoomNumber).IsUnique();
        modelBuilder.Entity<Bed>().HasIndex(x => new { x.RoomId, x.BedNumber }).IsUnique();
        modelBuilder.Entity<Medicine>().HasIndex(x => new { x.Name, x.BatchNumber });
        modelBuilder.Entity<LabTest>().HasIndex(x => x.TestCode).IsUnique();
        modelBuilder.Entity<Bill>().HasIndex(x => x.InvoiceNumber).IsUnique();
        modelBuilder.Entity<Staff>().HasIndex(x => x.EmployeeCode).IsUnique();
    }

    private static void ConfigureRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Doctor>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InpatientAdmission>()
            .HasOne(x => x.AdmittingDoctor)
            .WithMany()
            .HasForeignKey(x => x.AdmittingDoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LabReport>()
            .HasOne(x => x.LabTestBooking)
            .WithOne(x => x.Report)
            .HasForeignKey<LabReport>(x => x.LabTestBookingId);

        modelBuilder.Entity<AppUser>()
            .Property(x => x.Role)
            .HasConversion<string>()
            .HasMaxLength(40);

        modelBuilder.Entity<Appointment>().Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
        modelBuilder.Entity<InpatientAdmission>().Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
        modelBuilder.Entity<Room>().Property(x => x.Type).HasConversion<string>().HasMaxLength(40);
        modelBuilder.Entity<Bed>().Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
        modelBuilder.Entity<LabTestBooking>().Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
        modelBuilder.Entity<Bill>().Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
        modelBuilder.Entity<Payment>().Property(x => x.Method).HasConversion<string>().HasMaxLength(40);
        modelBuilder.Entity<Staff>().Property(x => x.Shift).HasConversion<string>().HasMaxLength(40);
    }
}
