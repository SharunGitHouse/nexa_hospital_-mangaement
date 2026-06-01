using HMS.Domain.Enums;

namespace HMS.Application.Contracts;


public sealed record PatientDto(Guid Id, string PatientNumber, string FirstName, string LastName, Gender Gender, DateOnly DateOfBirth, string PhoneNumber, string Email, string BloodGroup, string MedicalHistory, string EmergencyContactName, string EmergencyContactPhone, string InsuranceProvider, string InsurancePolicyNumber);
public sealed record CreatePatientDto(string FirstName, string LastName, Gender Gender, DateOnly DateOfBirth, string PhoneNumber, string Email, string Address, string BloodGroup, string Allergies, string MedicalHistory, string EmergencyContactName, string EmergencyContactPhone, string InsuranceProvider, string InsurancePolicyNumber);
public sealed record UpdatePatientDto(string FirstName, string LastName, Gender Gender, DateOnly DateOfBirth, string PhoneNumber, string Email, string Address, string BloodGroup, string Allergies, string MedicalHistory, string EmergencyContactName, string EmergencyContactPhone, string InsuranceProvider, string InsurancePolicyNumber);

public sealed record DoctorDto(Guid Id, Guid UserId, string EmployeeCode, string Specialization, string Department, string Qualification, decimal ConsultationFee, string PhoneNumber);
public sealed record CreateDoctorDto(Guid UserId, string EmployeeCode, string Specialization, string Department, string Qualification, decimal ConsultationFee, string PhoneNumber);
public sealed record UpdateDoctorDto(string EmployeeCode, string Specialization, string Department, string Qualification, decimal ConsultationFee, string PhoneNumber);

public sealed record DoctorAvailabilityDto(Guid Id, Guid DoctorId, DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime, int SlotDurationMinutes, bool IsAvailable);
public sealed record CreateDoctorAvailabilityDto(Guid DoctorId, DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime, int SlotDurationMinutes, bool IsAvailable);
public sealed record UpdateDoctorAvailabilityDto(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime, int SlotDurationMinutes, bool IsAvailable);

public sealed record AppointmentDto(Guid Id, Guid PatientId, Guid DoctorId, DateTimeOffset AppointmentAt, string Reason, AppointmentStatus Status, string? CancellationReason, string? Notes);
public sealed record CreateAppointmentDto(Guid PatientId, Guid DoctorId, DateTimeOffset AppointmentAt, string Reason, string? Notes);
public sealed record UpdateAppointmentDto(DateTimeOffset AppointmentAt, string Reason, AppointmentStatus Status, string? CancellationReason, string? Notes);
public sealed record CancelAppointmentDto(string Reason);
public sealed record RescheduleAppointmentDto(DateTimeOffset AppointmentAt);

public sealed record OpdVisitDto(Guid Id, Guid AppointmentId, string Symptoms, string Diagnosis, string ClinicalNotes, DateTimeOffset VisitAt);
public sealed record CreateOpdVisitDto(Guid AppointmentId, string Symptoms, string Diagnosis, string ClinicalNotes);
public sealed record UpdateOpdVisitDto(string Symptoms, string Diagnosis, string ClinicalNotes);

public sealed record InpatientAdmissionDto(Guid Id, Guid PatientId, Guid AdmittingDoctorId, Guid BedId, DateTimeOffset AdmittedAt, DateTimeOffset? DischargedAt, AdmissionStatus Status, string AdmissionReason, string? DischargeSummary);
public sealed record CreateInpatientAdmissionDto(Guid PatientId, Guid AdmittingDoctorId, Guid BedId, DateTimeOffset AdmittedAt, string AdmissionReason);
public sealed record UpdateInpatientAdmissionDto(Guid BedId, AdmissionStatus Status, string AdmissionReason, string? DischargeSummary);
public sealed record DischargePatientDto(string DischargeSummary);

public sealed record RoomDto(Guid Id, string RoomNumber, RoomType Type, string Floor, decimal DailyCharge, bool IsActive);
public sealed record CreateRoomDto(string RoomNumber, RoomType Type, string Floor, decimal DailyCharge, bool IsActive);
public sealed record UpdateRoomDto(string RoomNumber, RoomType Type, string Floor, decimal DailyCharge, bool IsActive);

public sealed record BedDto(Guid Id, Guid RoomId, string BedNumber, BedStatus Status);
public sealed record CreateBedDto(Guid RoomId, string BedNumber, BedStatus Status);
public sealed record UpdateBedDto(Guid RoomId, string BedNumber, BedStatus Status);

public sealed record MedicineDto(Guid Id, string Name, string GenericName, string Manufacturer, string BatchNumber, DateOnly ExpiryDate, int QuantityInStock, int ReorderLevel, decimal UnitPrice);
public sealed record CreateMedicineDto(string Name, string GenericName, string Manufacturer, string BatchNumber, DateOnly ExpiryDate, int QuantityInStock, int ReorderLevel, decimal UnitPrice);
public sealed record UpdateMedicineDto(string Name, string GenericName, string Manufacturer, string BatchNumber, DateOnly ExpiryDate, int QuantityInStock, int ReorderLevel, decimal UnitPrice);

public sealed record MedicineIssueDto(Guid Id, Guid PrescriptionId, Guid MedicineId, int Quantity, decimal UnitPrice, DateTimeOffset IssuedAt);
public sealed record CreateMedicineIssueDto(Guid PrescriptionId, Guid MedicineId, int Quantity);

public sealed record LabTestDto(Guid Id, string TestCode, string Name, string Department, decimal Price, string SampleType, bool IsActive);
public sealed record CreateLabTestDto(string TestCode, string Name, string Department, decimal Price, string SampleType, bool IsActive);
public sealed record UpdateLabTestDto(string TestCode, string Name, string Department, decimal Price, string SampleType, bool IsActive);

public sealed record LabTestBookingDto(Guid Id, Guid PatientId, Guid DoctorId, Guid LabTestId, DateTimeOffset OrderedAt, LabReportStatus Status);
public sealed record CreateLabTestBookingDto(Guid PatientId, Guid DoctorId, Guid LabTestId);
public sealed record UpdateLabTestBookingDto(LabReportStatus Status);

public sealed record LabReportDto(Guid Id, Guid LabTestBookingId, string ResultSummary, string? ReportFileUrl, DateTimeOffset ReportedAt, Guid? ReportedByUserId);
public sealed record CreateLabReportDto(Guid LabTestBookingId, string ResultSummary, string? ReportFileUrl);
public sealed record UpdateLabReportDto(string ResultSummary, string? ReportFileUrl);

public sealed record PrescriptionDto(Guid Id, Guid PatientId, Guid DoctorId, Guid? AppointmentId, string Diagnosis, string Instructions, DateOnly? FollowUpDate);
public sealed record CreatePrescriptionDto(Guid PatientId, Guid DoctorId, Guid? AppointmentId, string Diagnosis, string Instructions, DateOnly? FollowUpDate);
public sealed record UpdatePrescriptionDto(string Diagnosis, string Instructions, DateOnly? FollowUpDate);

public sealed record PrescriptionItemDto(Guid Id, Guid PrescriptionId, Guid MedicineId, string Dosage, string Frequency, int DurationDays, string Instructions);
public sealed record CreatePrescriptionItemDto(Guid PrescriptionId, Guid MedicineId, string Dosage, string Frequency, int DurationDays, string Instructions);
public sealed record UpdatePrescriptionItemDto(Guid MedicineId, string Dosage, string Frequency, int DurationDays, string Instructions);

public sealed record BillDto(Guid Id, string InvoiceNumber, Guid PatientId, BillStatus Status, decimal SubTotal, decimal TaxAmount, decimal DiscountAmount, decimal GrandTotal, DateTimeOffset IssuedAt);
public sealed record CreateBillDto(Guid PatientId, IReadOnlyCollection<CreateBillItemDto> Items, decimal TaxAmount, decimal DiscountAmount);
public sealed record UpdateBillDto(BillStatus Status, decimal TaxAmount, decimal DiscountAmount);

public sealed record BillItemDto(Guid Id, Guid BillId, string Description, string Category, int Quantity, decimal UnitPrice, decimal Total);
public sealed record CreateBillItemDto(string Description, string Category, int Quantity, decimal UnitPrice);
public sealed record UpdateBillItemDto(string Description, string Category, int Quantity, decimal UnitPrice);

public sealed record PaymentDto(Guid Id, Guid BillId, decimal Amount, PaymentMethod Method, string ReferenceNumber, DateTimeOffset PaidAt);
public sealed record CreatePaymentDto(decimal Amount, PaymentMethod Method, string ReferenceNumber);

public sealed record StaffDto(Guid Id, Guid? UserId, string EmployeeCode, string FullName, string Department, string Designation, StaffShift Shift, decimal Salary, string PhoneNumber, DateOnly JoiningDate);
public sealed record CreateStaffDto(Guid? UserId, string EmployeeCode, string FullName, string Department, string Designation, StaffShift Shift, decimal Salary, string PhoneNumber, DateOnly JoiningDate);
public sealed record UpdateStaffDto(Guid? UserId, string EmployeeCode, string FullName, string Department, string Designation, StaffShift Shift, decimal Salary, string PhoneNumber, DateOnly JoiningDate);

public sealed record DashboardSummaryDto(int TotalPatients, int DailyAppointments, decimal RevenueToday, int OccupiedBeds, int AvailableBeds, IReadOnlyDictionary<string, int> DoctorWiseAppointments, IReadOnlyDictionary<string, int> DepartmentWisePatients);
