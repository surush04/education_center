using EducationCenter.Domain.Enums;

namespace EducationCenter.Application.DTOs.Auth;

public record LoginRequestDto(string Username, string Password);

public record LoginResponseDto(
    string AccessToken,
    DateTime ExpiresAt,
    UserRole Role,
    string Username,
    string DisplayName,
    Guid? TeacherId,
    Guid? CenterId,
    string? CenterName,
    bool CanManagePayments,
    IReadOnlyList<string> Permissions);

public record UserProfileDto(
    Guid Id,
    string Username,
    UserRole Role,
    string DisplayName,
    Guid? TeacherId,
    Guid? CenterId,
    string? CenterName,
    bool CanManagePayments,
    IReadOnlyList<string> Permissions);
