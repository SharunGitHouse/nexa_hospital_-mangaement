using AutoMapper;
using HMS.Application.Contracts;
using HMS.Domain.Entities;

namespace HMS.Application.Mappings;

public sealed class HospitalMappingProfile : Profile
{
    public HospitalMappingProfile()
    {
        CreateMap<AppUser, UserDto>();
        CreateMap<RegisterUserDto, AppUser>();

        CreateMap<Patient, PatientDto>();
        CreateMap<CreatePatientDto, Patient>();
        CreateMap<UpdatePatientDto, Patient>();

        CreateMap<Doctor, DoctorDto>();
        CreateMap<CreateDoctorDto, Doctor>();
        CreateMap<UpdateDoctorDto, Doctor>();

        CreateMap<DoctorAvailability, DoctorAvailabilityDto>();
        CreateMap<CreateDoctorAvailabilityDto, DoctorAvailability>();
        CreateMap<UpdateDoctorAvailabilityDto, DoctorAvailability>();

        CreateMap<Appointment, AppointmentDto>();
        CreateMap<CreateAppointmentDto, Appointment>();
        CreateMap<UpdateAppointmentDto, Appointment>();

        CreateMap<OpdVisit, OpdVisitDto>();
        CreateMap<CreateOpdVisitDto, OpdVisit>();
        CreateMap<UpdateOpdVisitDto, OpdVisit>();

        CreateMap<InpatientAdmission, InpatientAdmissionDto>();
        CreateMap<CreateInpatientAdmissionDto, InpatientAdmission>();
        CreateMap<UpdateInpatientAdmissionDto, InpatientAdmission>();

        CreateMap<Room, RoomDto>();
        CreateMap<CreateRoomDto, Room>();
        CreateMap<UpdateRoomDto, Room>();

        CreateMap<Bed, BedDto>();
        CreateMap<CreateBedDto, Bed>();
        CreateMap<UpdateBedDto, Bed>();

        CreateMap<Medicine, MedicineDto>();
        CreateMap<CreateMedicineDto, Medicine>();
        CreateMap<UpdateMedicineDto, Medicine>();

        CreateMap<MedicineIssue, MedicineIssueDto>();

        CreateMap<LabTest, LabTestDto>();
        CreateMap<CreateLabTestDto, LabTest>();
        CreateMap<UpdateLabTestDto, LabTest>();

        CreateMap<LabTestBooking, LabTestBookingDto>();
        CreateMap<CreateLabTestBookingDto, LabTestBooking>();
        CreateMap<UpdateLabTestBookingDto, LabTestBooking>();

        CreateMap<LabReport, LabReportDto>();
        CreateMap<CreateLabReportDto, LabReport>();
        CreateMap<UpdateLabReportDto, LabReport>();

        CreateMap<Prescription, PrescriptionDto>();
        CreateMap<CreatePrescriptionDto, Prescription>();
        CreateMap<UpdatePrescriptionDto, Prescription>();

        CreateMap<PrescriptionItem, PrescriptionItemDto>();
        CreateMap<CreatePrescriptionItemDto, PrescriptionItem>();
        CreateMap<UpdatePrescriptionItemDto, PrescriptionItem>();

        CreateMap<Bill, BillDto>();
        CreateMap<BillItem, BillItemDto>();
        CreateMap<CreateBillItemDto, BillItem>();
        CreateMap<UpdateBillItemDto, BillItem>();
        CreateMap<Payment, PaymentDto>();

        CreateMap<Staff, StaffDto>();
        CreateMap<CreateStaffDto, Staff>();
        CreateMap<UpdateStaffDto, Staff>();
    }
}
