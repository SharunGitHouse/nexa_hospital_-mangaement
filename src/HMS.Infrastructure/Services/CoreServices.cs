using AutoMapper;
using HMS.Application.Common;
using HMS.Application.Contracts;
using HMS.Domain.Common;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using HMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using HMS.Infrastructure.Security;

namespace HMS.Infrastructure.Services;

public class GenericCrudService<TEntity, TReadDto, TCreateDto, TUpdateDto> : IGenericCrudService<TEntity, TReadDto, TCreateDto, TUpdateDto>
    where TEntity : AuditableEntity
{
    protected readonly IGenericRepository<TEntity> Repository;
    protected readonly IUnitOfWork UnitOfWork;
    protected readonly IMapper Mapper;

    public GenericCrudService(IGenericRepository<TEntity> repository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        Repository = repository;
        UnitOfWork = unitOfWork;
        Mapper = mapper;
    }

    public virtual async Task<PagedResult<TReadDto>> GetPagedAsync(QueryParameters query, CancellationToken cancellationToken = default)
    {
        var result = await Repository.GetPagedAsync(query, cancellationToken: cancellationToken);
        var items = Mapper.Map<IReadOnlyCollection<TReadDto>>(result.Items);
        return new PagedResult<TReadDto>(items, result.PageNumber, result.PageSize, result.TotalCount);
    }

    public virtual async Task<TReadDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(typeof(TEntity).Name, id);
        return Mapper.Map<TReadDto>(entity);
    }

    public virtual async Task<TReadDto> CreateAsync(TCreateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = Mapper.Map<TEntity>(dto);
        await Repository.AddAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);
        return Mapper.Map<TReadDto>(entity);
    }

    public virtual async Task<TReadDto> UpdateAsync(Guid id, TUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(typeof(TEntity).Name, id);

        Mapper.Map(dto, entity);
        Repository.Update(entity);
        await UnitOfWork.SaveChangesAsync(cancellationToken);
        return Mapper.Map<TReadDto>(entity);
    }

    public virtual async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(typeof(TEntity).Name, id);

        Repository.Delete(entity);
        await UnitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public sealed class AuthService : IAuthService
{
    private readonly HospitalDbContext _dbContext;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;
    private readonly IMapper _mapper;
    private readonly JwtOptions _jwtOptions;

    public AuthService(HospitalDbContext dbContext, IPasswordService passwordService, ITokenService tokenService, IMapper mapper, IOptions<JwtOptions> jwtOptions)
    {
        _dbContext = dbContext;
        _passwordService = passwordService;
        _tokenService = tokenService;
        _mapper = mapper;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var normalized = request.UserNameOrEmail.Trim().ToUpperInvariant();
        var user = await _dbContext.Users.FirstOrDefaultAsync(
            x => x.UserName.ToUpper() == normalized || x.Email.ToUpper() == normalized,
            cancellationToken);

        if (user is null || !user.IsActive || !_passwordService.VerifyPassword(user, request.Password))
        {
            throw new UnauthorizedAccessAppException("Invalid user name, email, or password.");
        }

        user.LastLoginAt = DateTimeOffset.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto(
            _tokenService.CreateToken(user),
            DateTimeOffset.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes),
            _mapper.Map<UserDto>(user));
    }

    public async Task<UserDto> RegisterUserAsync(RegisterUserDto request, CancellationToken cancellationToken = default)
    {
        var userExists = await _dbContext.Users.AnyAsync(
            x => x.Email == request.Email || x.UserName == request.UserName,
            cancellationToken);

        if (userExists)
        {
            throw new ConflictException("A user with the same email or username already exists.");
        }

        var user = _mapper.Map<AppUser>(request);
        user.PasswordHash = _passwordService.HashPassword(user, request.Password);
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return _mapper.Map<UserDto>(user);
    }
}

public sealed class AppointmentService : GenericCrudService<Appointment, AppointmentDto, CreateAppointmentDto, UpdateAppointmentDto>, IAppointmentService
{
    private readonly HospitalDbContext _dbContext;

    public AppointmentService(IGenericRepository<Appointment> repository, IUnitOfWork unitOfWork, IMapper mapper, HospitalDbContext dbContext)
        : base(repository, unitOfWork, mapper)
    {
        _dbContext = dbContext;
    }

    public override async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateDoctorAvailabilityAsync(dto.DoctorId, dto.AppointmentAt, null, cancellationToken);
        return await base.CreateAsync(dto, cancellationToken);
    }

    public override async Task<AppointmentDto> UpdateAsync(Guid id, UpdateAppointmentDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateDoctorAvailabilityAsync(Guid.Empty, dto.AppointmentAt, id, cancellationToken);
        return await base.UpdateAsync(id, dto, cancellationToken);
    }

    public async Task<AppointmentDto> CancelAsync(Guid id, string reason, CancellationToken cancellationToken = default)
    {
        var appointment = await _dbContext.Appointments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException(nameof(Appointment), id);
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancellationReason = reason;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Mapper.Map<AppointmentDto>(appointment);
    }

    public async Task<AppointmentDto> RescheduleAsync(Guid id, DateTimeOffset newAppointmentAt, CancellationToken cancellationToken = default)
    {
        var appointment = await _dbContext.Appointments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException(nameof(Appointment), id);
        await ValidateDoctorAvailabilityAsync(appointment.DoctorId, newAppointmentAt, id, cancellationToken);
        appointment.AppointmentAt = newAppointmentAt;
        appointment.Status = AppointmentStatus.Booked;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Mapper.Map<AppointmentDto>(appointment);
    }

    private async Task ValidateDoctorAvailabilityAsync(Guid doctorId, DateTimeOffset appointmentAt, Guid? currentAppointmentId, CancellationToken cancellationToken)
    {
        if (doctorId == Guid.Empty && currentAppointmentId.HasValue)
        {
            doctorId = await _dbContext.Appointments
                .Where(x => x.Id == currentAppointmentId.Value)
                .Select(x => x.DoctorId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var time = TimeOnly.FromDateTime(appointmentAt.DateTime);
        var available = await _dbContext.DoctorAvailabilities.AnyAsync(x =>
            x.DoctorId == doctorId &&
            x.DayOfWeek == appointmentAt.DayOfWeek &&
            x.IsAvailable &&
            x.StartTime <= time &&
            x.EndTime > time,
            cancellationToken);

        if (!available)
        {
            throw new ConflictException("The doctor is not available for the selected slot.");
        }

        var overlapping = await _dbContext.Appointments.AnyAsync(x =>
            x.DoctorId == doctorId &&
            x.Id != currentAppointmentId &&
            x.AppointmentAt == appointmentAt &&
            x.Status != AppointmentStatus.Cancelled &&
            x.Status != AppointmentStatus.NoShow,
            cancellationToken);

        if (overlapping)
        {
            throw new ConflictException("The selected appointment slot is already booked.");
        }
    }
}

public sealed class InpatientService : GenericCrudService<InpatientAdmission, InpatientAdmissionDto, CreateInpatientAdmissionDto, UpdateInpatientAdmissionDto>, IInpatientService
{
    private readonly HospitalDbContext _dbContext;

    public InpatientService(IGenericRepository<InpatientAdmission> repository, IUnitOfWork unitOfWork, IMapper mapper, HospitalDbContext dbContext)
        : base(repository, unitOfWork, mapper)
    {
        _dbContext = dbContext;
    }

    public override async Task<InpatientAdmissionDto> CreateAsync(CreateInpatientAdmissionDto dto, CancellationToken cancellationToken = default)
    {
        var bed = await _dbContext.Beds.FirstOrDefaultAsync(x => x.Id == dto.BedId, cancellationToken)
            ?? throw new NotFoundException(nameof(Bed), dto.BedId);
        if (bed.Status != BedStatus.Available)
        {
            throw new ConflictException("Selected bed is not available.");
        }

        bed.Status = BedStatus.Occupied;
        var admission = Mapper.Map<InpatientAdmission>(dto);
        admission.Status = AdmissionStatus.Admitted;
        await _dbContext.InpatientAdmissions.AddAsync(admission, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Mapper.Map<InpatientAdmissionDto>(admission);
    }

    public async Task<InpatientAdmissionDto> DischargeAsync(Guid id, string dischargeSummary, CancellationToken cancellationToken = default)
    {
        var admission = await _dbContext.InpatientAdmissions.Include(x => x.Bed).FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException(nameof(InpatientAdmission), id);
        admission.Status = AdmissionStatus.Discharged;
        admission.DischargedAt = DateTimeOffset.UtcNow;
        admission.DischargeSummary = dischargeSummary;
        admission.Bed.Status = BedStatus.Available;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Mapper.Map<InpatientAdmissionDto>(admission);
    }
}

public sealed class BillingService : GenericCrudService<Bill, BillDto, CreateBillDto, UpdateBillDto>, IBillingService
{
    private readonly HospitalDbContext _dbContext;

    public BillingService(IGenericRepository<Bill> repository, IUnitOfWork unitOfWork, IMapper mapper, HospitalDbContext dbContext)
        : base(repository, unitOfWork, mapper)
    {
        _dbContext = dbContext;
    }

    public override async Task<BillDto> CreateAsync(CreateBillDto dto, CancellationToken cancellationToken = default)
    {
        var bill = new Bill
        {
            PatientId = dto.PatientId,
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            TaxAmount = dto.TaxAmount,
            DiscountAmount = dto.DiscountAmount,
            Status = BillStatus.Issued,
            Items = dto.Items.Select(Mapper.Map<BillItem>).ToList()
        };
        RecalculateBill(bill);
        await _dbContext.Bills.AddAsync(bill, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Mapper.Map<BillDto>(bill);
    }

    public override async Task<BillDto> UpdateAsync(Guid id, UpdateBillDto dto, CancellationToken cancellationToken = default)
    {
        var bill = await _dbContext.Bills.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException(nameof(Bill), id);
        bill.Status = dto.Status;
        bill.TaxAmount = dto.TaxAmount;
        bill.DiscountAmount = dto.DiscountAmount;
        RecalculateBill(bill);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Mapper.Map<BillDto>(bill);
    }

    public async Task<PaymentDto> AddPaymentAsync(Guid billId, CreatePaymentDto dto, CancellationToken cancellationToken = default)
    {
        var bill = await _dbContext.Bills.Include(x => x.Payments).FirstOrDefaultAsync(x => x.Id == billId, cancellationToken)
            ?? throw new NotFoundException(nameof(Bill), billId);
        var payment = new Payment
        {
            BillId = billId,
            Amount = dto.Amount,
            Method = dto.Method,
            ReferenceNumber = dto.ReferenceNumber
        };
        bill.Payments.Add(payment);
        var totalPaid = bill.Payments.Sum(x => x.Amount);
        bill.Status = totalPaid >= bill.GrandTotal ? BillStatus.Paid : BillStatus.PartiallyPaid;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Mapper.Map<PaymentDto>(payment);
    }

    private static void RecalculateBill(Bill bill)
    {
        bill.SubTotal = bill.Items.Sum(x => x.Quantity * x.UnitPrice);
        bill.GrandTotal = bill.SubTotal + bill.TaxAmount - bill.DiscountAmount;
    }
}

public sealed class PharmacyService : GenericCrudService<Medicine, MedicineDto, CreateMedicineDto, UpdateMedicineDto>, IPharmacyService
{
    private readonly HospitalDbContext _dbContext;

    public PharmacyService(IGenericRepository<Medicine> repository, IUnitOfWork unitOfWork, IMapper mapper, HospitalDbContext dbContext)
        : base(repository, unitOfWork, mapper)
    {
        _dbContext = dbContext;
    }

    public async Task<MedicineIssueDto> IssueMedicineAsync(CreateMedicineIssueDto dto, CancellationToken cancellationToken = default)
    {
        var medicine = await _dbContext.Medicines.FirstOrDefaultAsync(x => x.Id == dto.MedicineId, cancellationToken)
            ?? throw new NotFoundException(nameof(Medicine), dto.MedicineId);
        if (medicine.QuantityInStock < dto.Quantity)
        {
            throw new ConflictException("Insufficient medicine stock.");
        }

        medicine.QuantityInStock -= dto.Quantity;
        var issue = new MedicineIssue
        {
            MedicineId = dto.MedicineId,
            PrescriptionId = dto.PrescriptionId,
            Quantity = dto.Quantity,
            UnitPrice = medicine.UnitPrice
        };
        await _dbContext.MedicineIssues.AddAsync(issue, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Mapper.Map<MedicineIssueDto>(issue);
    }
}

public sealed class DashboardService : IDashboardService
{
    private readonly HospitalDbContext _dbContext;

    public DashboardService(HospitalDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTimeOffset.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        var doctorWise = await _dbContext.Appointments
            .Where(x => x.AppointmentAt >= today && x.AppointmentAt < tomorrow)
            .GroupBy(x => x.Doctor.EmployeeCode)
            .Select(x => new { Doctor = x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Doctor, x => x.Count, cancellationToken);

        var departmentWise = await _dbContext.Doctors
            .GroupBy(x => x.Department)
            .Select(x => new { Department = x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Department, x => x.Count, cancellationToken);

        var revenueToday = await _dbContext.Payments
            .Where(x => x.PaidAt >= today && x.PaidAt < tomorrow)
            .SumAsync(x => x.Amount, cancellationToken);

        return new DashboardSummaryDto(
            await _dbContext.Patients.CountAsync(cancellationToken),
            await _dbContext.Appointments.CountAsync(x => x.AppointmentAt >= today && x.AppointmentAt < tomorrow, cancellationToken),
            revenueToday,
            await _dbContext.Beds.CountAsync(x => x.Status == BedStatus.Occupied, cancellationToken),
            await _dbContext.Beds.CountAsync(x => x.Status == BedStatus.Available, cancellationToken),
            doctorWise,
            departmentWise);
    }
}
