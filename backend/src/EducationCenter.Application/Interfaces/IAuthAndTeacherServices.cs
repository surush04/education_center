using EducationCenter.Application.DTOs.Auth;
using EducationCenter.Application.DTOs.Courses;
using EducationCenter.Application.DTOs.Teachers;
using EducationCenter.Domain.Enums;

namespace EducationCenter.Application.Interfaces;

public interface ICurrentUserService
{
    string UserName { get; }
    UserRole? Role { get; }
    Guid? UserId { get; }
    Guid? TeacherId { get; }
    Guid? CenterId { get; }
    Guid? ActiveCenterId { get; }
    bool CanManagePayments { get; }
    bool IsAuthenticated { get; }
    IReadOnlyList<string> Permissions { get; }
    bool HasPermission(string permission);
}

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<UserProfileDto?> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);
}

public interface ITeacherService
{
    Task<IReadOnlyList<TeacherDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TeacherDto> CreateWithLoginAsync(CreateTeacherDto dto, CancellationToken cancellationToken = default);
    Task<TeacherDto> UpdateCredentialsAsync(Guid teacherId, UpdateTeacherCredentialsDto dto, CancellationToken cancellationToken = default);
    Task AssignGroupsAsync(Guid teacherId, AssignTeacherGroupsDto dto, CancellationToken cancellationToken = default);
    Task SetPaymentAccessAsync(Guid teacherId, SetTeacherPaymentAccessDto dto, CancellationToken cancellationToken = default);
    Task<TeacherDto> SetStatusAsync(Guid teacherId, SetTeacherStatusDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TeacherCabinetGroupDto>> GetMyGroupsAsync(CancellationToken cancellationToken = default);
}

public interface IAttendanceService
{
    Task<GroupAttendanceDto?> GetGroupAttendanceAsync(Guid groupId, DateTime date, CancellationToken cancellationToken = default);
    Task SaveGroupAttendanceAsync(SaveGroupAttendanceDto dto, CancellationToken cancellationToken = default);
}

public interface ICourseService
{
    Task<IReadOnlyList<CourseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CourseDto> CreateAsync(CreateCourseDto dto, CancellationToken cancellationToken = default);
    Task ArchiveAsync(Guid courseId, CancellationToken cancellationToken = default);
}

public interface IGroupStudentService
{
    Task<IReadOnlyList<GroupStudentDto>> GetGroupStudentsAsync(Guid groupId, CancellationToken cancellationToken = default);
    Task<GroupStudentDto> AddStudentToGroupAsync(Guid groupId, AddStudentToGroupDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudentEnrollmentPickDto>> SearchStudentsForEnrollmentAsync(string? search, Guid? groupId, CancellationToken cancellationToken = default);
    Task<GroupStudentDto> UpdateGroupStudentAsync(Guid enrollmentId, UpdateGroupStudentDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudentOverviewDto>> GetStudentsOverviewAsync(CancellationToken cancellationToken = default);
}

public interface IGroupJournalService
{
    Task<GroupJournalDto?> GetGroupJournalAsync(Guid groupId, CancellationToken cancellationToken = default);
    Task<GroupJournalDto?> SaveAttendanceCellAsync(Guid groupId, SaveJournalAttendanceCellDto dto, CancellationToken cancellationToken = default);
    Task UpdateEnrollmentJournalAsync(Guid enrollmentId, UpdateEnrollmentJournalDto dto, CancellationToken cancellationToken = default);
}

public interface IScheduleService
{
    Task<IReadOnlyList<ScheduleCalendarEntryDto>> GetCalendarAsync(CancellationToken cancellationToken = default);
}
