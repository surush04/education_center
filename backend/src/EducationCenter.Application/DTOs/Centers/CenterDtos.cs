namespace EducationCenter.Application.DTOs.Centers;

public record LearningCenterDto(
    Guid Id,
    string Name,
    string? Address,
    string? Phone,
    string? Email,
    bool IsActive,
    int TeacherCount,
    int CourseCount,
    int StudentCount,
    int AdminCount);

public record CreateLearningCenterDto(
    string Name,
    string? Address,
    string? Phone,
    string? Email);

public record CreateCenterAdminDto(
    string Username,
    string Password,
    string? DisplayName);

public record UpdateCenterAdminCredentialsDto(string Username, string Password);

public record CenterAdminDto(
    Guid Id,
    string Username,
    bool IsActive,
    DateTime CreatedAt);
