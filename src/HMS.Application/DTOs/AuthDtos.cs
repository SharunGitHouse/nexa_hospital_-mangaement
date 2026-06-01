using HMS.Domain.Enums;

namespace HMS.Application.Contracts;

public sealed record LoginRequestDto(string UserNameOrEmail, string Password);
public sealed record AuthResponseDto(string AccessToken, DateTimeOffset ExpiresAt, UserDto User);
public sealed record RegisterUserDto(string FullName, string Email, string UserName, string Password, UserRole Role);
public sealed record UserDto(Guid Id, string FullName, string Email, string UserName, UserRole Role, bool IsActive);
