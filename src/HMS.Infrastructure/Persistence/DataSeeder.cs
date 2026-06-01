using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HMS.Infrastructure.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(HospitalDbContext dbContext, IPasswordService passwordService, CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var admin = new AppUser
        {
            FullName = "Hospital Administrator",
            Email = "admin@nexahospital.local",
            UserName = "admin",
            Role = UserRole.Admin,
            IsActive = true
        };
        admin.PasswordHash = passwordService.HashPassword(admin, "Admin@12345");

        var doctorUser = new AppUser
        {
            FullName = "Dr. Ananya Rao",
            Email = "doctor@nexahospital.local",
            UserName = "doctor",
            Role = UserRole.Doctor,
            IsActive = true
        };
        doctorUser.PasswordHash = passwordService.HashPassword(doctorUser, "Doctor@12345");

        var receptionist = new AppUser
        {
            FullName = "Reception Desk",
            Email = "reception@nexahospital.local",
            UserName = "reception",
            Role = UserRole.Receptionist,
            IsActive = true
        };
        receptionist.PasswordHash = passwordService.HashPassword(receptionist, "Reception@12345");

        var patientUser = new AppUser
        {
            FullName = "Rahul Sharma",
            Email = "patient@nexahospital.local",
            UserName = "patient",
            Role = UserRole.Patient,
            IsActive = true
        };
        patientUser.PasswordHash = passwordService.HashPassword(patientUser, "Patient@12345");

        await dbContext.Users.AddRangeAsync(new[] { admin, doctorUser, receptionist, patientUser }, cancellationToken);

        var doctor = new Doctor
        {
            User = doctorUser,
            EmployeeCode = "DOC-1001",
            Specialization = "Cardiology",
            Department = "Cardiology",
            Qualification = "MBBS, MD",
            ConsultationFee = 750,
            PhoneNumber = "9000000001"
        };

        var patient = new Patient
        {
            User = patientUser,
            PatientNumber = "PAT-1001",
            FirstName = "Rahul",
            LastName = "Sharma",
            Gender = Gender.Male,
            DateOfBirth = new DateOnly(1992, 4, 12),
            PhoneNumber = "9000000002",
            Email = "patient@nexahospital.local",
            Address = "Bengaluru, India",
            BloodGroup = "O+",
            Allergies = "None",
            MedicalHistory = "No chronic history reported.",
            EmergencyContactName = "Priya Sharma",
            EmergencyContactPhone = "9000000003",
            InsuranceProvider = "Sample Health Insurance",
            InsurancePolicyNumber = "INS-2026-001"
        };

        var room = new Room
        {
            RoomNumber = "A-101",
            Type = RoomType.Private,
            Floor = "1",
            DailyCharge = 3500,
            IsActive = true,
            Beds = new List<Bed>
            {
                new() { BedNumber = "A-101-B1", Status = BedStatus.Available }
            }
        };

        var medicines = new[]
        {
            new Medicine { Name = "Paracetamol 500mg", GenericName = "Paracetamol", Manufacturer = "Nexa Pharma", BatchNumber = "PCM-001", ExpiryDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(2)), QuantityInStock = 500, ReorderLevel = 50, UnitPrice = 2.50m },
            new Medicine { Name = "Amoxicillin 250mg", GenericName = "Amoxicillin", Manufacturer = "Nexa Pharma", BatchNumber = "AMX-001", ExpiryDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)), QuantityInStock = 300, ReorderLevel = 40, UnitPrice = 8.00m }
        };

        var labTest = new LabTest
        {
            TestCode = "CBC",
            Name = "Complete Blood Count",
            Department = "Hematology",
            Price = 450,
            SampleType = "Blood",
            IsActive = true
        };

        doctor.Availability.Add(new DoctorAvailability
        {
            DayOfWeek = DateTimeOffset.UtcNow.DayOfWeek,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(18, 0),
            SlotDurationMinutes = 30,
            IsAvailable = true
        });

        await dbContext.Doctors.AddAsync(doctor, cancellationToken);
        await dbContext.Patients.AddAsync(patient, cancellationToken);
        await dbContext.Rooms.AddAsync(room, cancellationToken);
        await dbContext.Medicines.AddRangeAsync(medicines, cancellationToken);
        await dbContext.LabTests.AddAsync(labTest, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
