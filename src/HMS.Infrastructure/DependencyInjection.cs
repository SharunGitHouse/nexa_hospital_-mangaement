using System.Text;
using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Infrastructure.Persistence;
using HMS.Infrastructure.Security;
using HMS.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace HMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT settings are missing.");

        services.AddDbContext<HospitalDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<HospitalDbContext>());
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IInpatientService, InpatientService>();
        services.AddScoped<IBillingService, BillingService>();
        services.AddScoped<IPharmacyService, PharmacyService>();
        services.AddScoped<IDashboardService, DashboardService>();

        services.AddScoped<IGenericCrudService<Patient, PatientDto, CreatePatientDto, UpdatePatientDto>, GenericCrudService<Patient, PatientDto, CreatePatientDto, UpdatePatientDto>>();
        services.AddScoped<IGenericCrudService<Doctor, DoctorDto, CreateDoctorDto, UpdateDoctorDto>, GenericCrudService<Doctor, DoctorDto, CreateDoctorDto, UpdateDoctorDto>>();
        services.AddScoped<IGenericCrudService<DoctorAvailability, DoctorAvailabilityDto, CreateDoctorAvailabilityDto, UpdateDoctorAvailabilityDto>, GenericCrudService<DoctorAvailability, DoctorAvailabilityDto, CreateDoctorAvailabilityDto, UpdateDoctorAvailabilityDto>>();
        services.AddScoped<IGenericCrudService<OpdVisit, OpdVisitDto, CreateOpdVisitDto, UpdateOpdVisitDto>, GenericCrudService<OpdVisit, OpdVisitDto, CreateOpdVisitDto, UpdateOpdVisitDto>>();
        services.AddScoped<IGenericCrudService<Room, RoomDto, CreateRoomDto, UpdateRoomDto>, GenericCrudService<Room, RoomDto, CreateRoomDto, UpdateRoomDto>>();
        services.AddScoped<IGenericCrudService<Bed, BedDto, CreateBedDto, UpdateBedDto>, GenericCrudService<Bed, BedDto, CreateBedDto, UpdateBedDto>>();
        services.AddScoped<IGenericCrudService<LabTest, LabTestDto, CreateLabTestDto, UpdateLabTestDto>, GenericCrudService<LabTest, LabTestDto, CreateLabTestDto, UpdateLabTestDto>>();
        services.AddScoped<IGenericCrudService<LabTestBooking, LabTestBookingDto, CreateLabTestBookingDto, UpdateLabTestBookingDto>, GenericCrudService<LabTestBooking, LabTestBookingDto, CreateLabTestBookingDto, UpdateLabTestBookingDto>>();
        services.AddScoped<IGenericCrudService<LabReport, LabReportDto, CreateLabReportDto, UpdateLabReportDto>, GenericCrudService<LabReport, LabReportDto, CreateLabReportDto, UpdateLabReportDto>>();
        services.AddScoped<IGenericCrudService<Prescription, PrescriptionDto, CreatePrescriptionDto, UpdatePrescriptionDto>, GenericCrudService<Prescription, PrescriptionDto, CreatePrescriptionDto, UpdatePrescriptionDto>>();
        services.AddScoped<IGenericCrudService<PrescriptionItem, PrescriptionItemDto, CreatePrescriptionItemDto, UpdatePrescriptionItemDto>, GenericCrudService<PrescriptionItem, PrescriptionItemDto, CreatePrescriptionItemDto, UpdatePrescriptionItemDto>>();
        services.AddScoped<IGenericCrudService<BillItem, BillItemDto, CreateBillItemDto, UpdateBillItemDto>, GenericCrudService<BillItem, BillItemDto, CreateBillItemDto, UpdateBillItemDto>>();
        services.AddScoped<IGenericCrudService<Staff, StaffDto, CreateStaffDto, UpdateStaffDto>, GenericCrudService<Staff, StaffDto, CreateStaffDto, UpdateStaffDto>>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                    ClockSkew = TimeSpan.FromMinutes(2)
                };
            });

        services.AddAuthorization();
        return services;
    }
}
