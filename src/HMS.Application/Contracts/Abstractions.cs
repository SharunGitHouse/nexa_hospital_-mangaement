using System.Linq.Expressions;
using HMS.Application.Common;
using HMS.Domain.Common;
using HMS.Domain.Entities;
using HMS.Domain.Enums;

namespace HMS.Application.Contracts;

public interface IUserContext
{
    string? UserId { get; }
    string? UserName { get; }
    string? Role { get; }
}

public interface ITokenService
{
    string CreateToken(AppUser user);
}

public interface IPasswordService
{
    string HashPassword(AppUser user, string password);
    bool VerifyPassword(AppUser user, string password);
}

public interface IGenericRepository<TEntity> where TEntity : AuditableEntity
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default);
    Task<PagedResult<TEntity>> GetPagedAsync(QueryParameters query, Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    void Update(TEntity entity);
    void Delete(TEntity entity);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IGenericCrudService<TEntity, TReadDto, TCreateDto, TUpdateDto>
    where TEntity : AuditableEntity
{
    Task<PagedResult<TReadDto>> GetPagedAsync(QueryParameters query, CancellationToken cancellationToken = default);
    Task<TReadDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TReadDto> CreateAsync(TCreateDto dto, CancellationToken cancellationToken = default);
    Task<TReadDto> UpdateAsync(Guid id, TUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<UserDto> RegisterUserAsync(RegisterUserDto request, CancellationToken cancellationToken = default);
}

public interface IAppointmentService : IGenericCrudService<Appointment, AppointmentDto, CreateAppointmentDto, UpdateAppointmentDto>
{
    Task<AppointmentDto> CancelAsync(Guid id, string reason, CancellationToken cancellationToken = default);
    Task<AppointmentDto> RescheduleAsync(Guid id, DateTimeOffset newAppointmentAt, CancellationToken cancellationToken = default);
}

public interface IInpatientService : IGenericCrudService<InpatientAdmission, InpatientAdmissionDto, CreateInpatientAdmissionDto, UpdateInpatientAdmissionDto>
{
    Task<InpatientAdmissionDto> DischargeAsync(Guid id, string dischargeSummary, CancellationToken cancellationToken = default);
}

public interface IBillingService : IGenericCrudService<Bill, BillDto, CreateBillDto, UpdateBillDto>
{
    Task<PaymentDto> AddPaymentAsync(Guid billId, CreatePaymentDto dto, CancellationToken cancellationToken = default);
}

public interface IPharmacyService : IGenericCrudService<Medicine, MedicineDto, CreateMedicineDto, UpdateMedicineDto>
{
    Task<MedicineIssueDto> IssueMedicineAsync(CreateMedicineIssueDto dto, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
