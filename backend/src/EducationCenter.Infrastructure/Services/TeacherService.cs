using EducationCenter.Application.DTOs.Teachers;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Services;

public class TeacherService : ITeacherService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public TeacherService(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<TeacherDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var teachers = await CenterScope.ApplyCenterFilter(
                _db.Teachers,
                _currentUser,
                (q, centerId) => q.Where(t => t.CenterId == centerId))
            .Include(t => t.Groups).ThenInclude(g => g.Course)
            .OrderBy(t => t.LastName).ThenBy(t => t.FirstName)
            .ToListAsync(cancellationToken);

        var accounts = await _db.UserAccounts
            .Where(u => u.TeacherId != null)
            .ToDictionaryAsync(u => u.TeacherId!.Value, cancellationToken);

        return teachers.Select(t =>
        {
            accounts.TryGetValue(t.Id, out var account);
            return MapTeacher(t, account);
        }).ToList();
    }

    public async Task<TeacherDto> CreateWithLoginAsync(CreateTeacherDto dto, CancellationToken cancellationToken = default)
    {
        var centerId = CenterScope.ResolveWriteCenterId(_currentUser, dto.CenterId);
        if (await _db.UserAccounts.AnyAsync(
            u => u.CenterId == centerId && u.Username == dto.Username, cancellationToken))
            throw new InvalidOperationException("Username already exists.");

        var teacher = new Teacher
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Phone = dto.Phone,
            Subject = dto.Subject?.Trim(),
            IsActive = true,
            CenterId = centerId
        };

        _db.Teachers.Add(teacher);
        await _db.SaveChangesAsync(cancellationToken);

        _db.UserAccounts.Add(new UserAccount
        {
            Username = dto.Username,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            Role = UserRole.Teacher,
            TeacherId = teacher.Id,
            CenterId = centerId,
            IsActive = true,
            CanManagePayments = false
        });

        if (dto.GroupIds?.Count > 0)
            await AssignGroupsInternalAsync(teacher.Id, centerId, dto.GroupIds, cancellationToken);
        else
            await _db.SaveChangesAsync(cancellationToken);

        return await GetTeacherDtoAsync(teacher.Id, cancellationToken)
            ?? throw new InvalidOperationException("Teacher not found after create.");
    }

    public async Task<TeacherDto> UpdateCredentialsAsync(Guid teacherId, UpdateTeacherCredentialsDto dto, CancellationToken cancellationToken = default)
    {
        var centerId = CenterScope.GetFilterCenterId(_currentUser);
        var accountQuery = _db.UserAccounts.Where(u => u.TeacherId == teacherId);
        if (centerId.HasValue)
            accountQuery = accountQuery.Where(u => u.CenterId == centerId.Value);

        var account = await accountQuery.FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("Teacher login not found.");

        var usernameCenterId = centerId ?? account.CenterId
            ?? throw new InvalidOperationException("Center not assigned.");

        if (await _db.UserAccounts.AnyAsync(
            u => u.CenterId == usernameCenterId && u.Username == dto.Username && u.Id != account.Id, cancellationToken))
            throw new InvalidOperationException("Username already exists.");

        account.Username = dto.Username;
        account.PasswordHash = PasswordHasher.Hash(dto.Password);
        account.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return await GetTeacherDtoAsync(teacherId, cancellationToken)
            ?? throw new InvalidOperationException("Teacher not found.");
    }

    public async Task AssignGroupsAsync(Guid teacherId, AssignTeacherGroupsDto dto, CancellationToken cancellationToken = default)
    {
        var teacher = await FindTeacherForWriteAsync(teacherId, cancellationToken);
        await AssignGroupsInternalAsync(teacherId, teacher.CenterId, dto.GroupIds, cancellationToken);
    }

    public async Task SetPaymentAccessAsync(Guid teacherId, SetTeacherPaymentAccessDto dto, CancellationToken cancellationToken = default)
    {
        await FindTeacherForWriteAsync(teacherId, cancellationToken);

        var account = await _db.UserAccounts.FirstOrDefaultAsync(u => u.TeacherId == teacherId, cancellationToken)
            ?? throw new InvalidOperationException("Teacher login not found.");

        account.CanManagePayments = dto.CanManagePayments;
        account.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<TeacherDto> SetStatusAsync(Guid teacherId, SetTeacherStatusDto dto, CancellationToken cancellationToken = default)
    {
        var teacher = await FindTeacherForWriteAsync(teacherId, cancellationToken);

        if (dto.IsActive.HasValue)
            teacher.IsActive = dto.IsActive.Value;
        if (dto.ShowOnWebsite.HasValue)
            teacher.ShowOnWebsite = dto.ShowOnWebsite.Value;

        teacher.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return await GetTeacherDtoAsync(teacherId, cancellationToken)
            ?? throw new InvalidOperationException("Teacher not found.");
    }

    public async Task<IReadOnlyList<TeacherCabinetGroupDto>> GetMyGroupsAsync(CancellationToken cancellationToken = default)
    {
        var teacherId = _currentUser.TeacherId
            ?? throw new UnauthorizedAccessException("Teacher account required.");

        var groups = await _db.Groups
            .Include(g => g.Course)
            .Include(g => g.Enrollments)
            .Where(g => g.TeacherId == teacherId && g.IsActive)
            .OrderBy(g => g.Name)
            .ToListAsync(cancellationToken);

        return groups.Select(g => new TeacherCabinetGroupDto(
            g.Id,
            g.Name,
            g.CourseId,
            g.Course.Name,
            g.Enrollments.Count(e => e.Status == EnrollmentStatus.Active),
            g.ScheduleDays,
            g.StartTime,
            g.EndTime,
            ScheduleHelper.FormatGroupLabel(g))).ToList();
    }

    private async Task<Teacher> FindTeacherForWriteAsync(Guid teacherId, CancellationToken cancellationToken)
    {
        var query = _db.Teachers.Where(t => t.Id == teacherId);
        if (_currentUser.Role != UserRole.Owner)
        {
            var centerId = CenterScope.RequireScopedCenterId(_currentUser);
            query = query.Where(t => t.CenterId == centerId);
        }
        else if (_currentUser.ActiveCenterId.HasValue)
        {
            query = query.Where(t => t.CenterId == _currentUser.ActiveCenterId.Value);
        }

        return await query.FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("Teacher not found.");
    }

    private async Task AssignGroupsInternalAsync(
        Guid teacherId, Guid centerId, IReadOnlyList<Guid> groupIds, CancellationToken cancellationToken)
    {
        var groups = await _db.Groups
            .Include(g => g.Course)
            .Where(g => groupIds.Contains(g.Id) && g.Course.CenterId == centerId)
            .ToListAsync(cancellationToken);
        if (groups.Count != groupIds.Count)
            throw new InvalidOperationException("One or more groups not found.");

        foreach (var group in groups)
        {
            group.TeacherId = teacherId;
            group.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<TeacherDto?> GetTeacherDtoAsync(Guid teacherId, CancellationToken cancellationToken)
    {
        var teacher = await _db.Teachers
            .Include(t => t.Groups).ThenInclude(g => g.Course)
            .FirstOrDefaultAsync(t => t.Id == teacherId, cancellationToken);
        if (teacher is null) return null;

        var account = await _db.UserAccounts.FirstOrDefaultAsync(u => u.TeacherId == teacherId, cancellationToken);
        return MapTeacher(teacher, account);
    }

    private static TeacherDto MapTeacher(Teacher teacher, UserAccount? account) => new(
        teacher.Id,
        account?.Id,
        teacher.FirstName,
        teacher.LastName,
        teacher.FullName,
        teacher.Phone,
        teacher.Subject,
        teacher.IsActive,
        teacher.ShowOnWebsite,
        account is not null,
        account?.Username,
        account?.CanManagePayments ?? false,
        teacher.Groups.Select(g => new TeacherGroupDto(g.Id, g.Name, g.CourseId, g.Course?.Name ?? string.Empty)).ToList());
}

public class AttendanceService : IAttendanceService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public AttendanceService(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<GroupAttendanceDto?> GetGroupAttendanceAsync(Guid groupId, DateTime date, CancellationToken cancellationToken = default)
    {
        await CenterScope.EnsureGroupAccessAsync(_db, _currentUser, groupId, cancellationToken);

        var group = await _db.Groups.Include(g => g.Course)
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken);
        if (group is null) return null;

        var day = date.Date;
        var enrollments = await _db.CourseEnrollments
            .Include(e => e.Student)
            .Where(e => e.GroupId == groupId && e.Status == EnrollmentStatus.Active)
            .OrderBy(e => e.Student.LastName).ThenBy(e => e.Student.FirstName)
            .ToListAsync(cancellationToken);

        var records = await _db.AttendanceRecords
            .Where(a => a.GroupId == groupId && a.Date == day)
            .ToDictionaryAsync(a => a.CourseEnrollmentId, cancellationToken);

        var rows = enrollments.Select(e =>
        {
            records.TryGetValue(e.Id, out var record);
            return new AttendanceStudentRowDto(
                e.Id,
                e.StudentId,
                e.Student.FullName,
                record?.Status,
                record?.Id);
        }).ToList();

        return new GroupAttendanceDto(group.Id, group.Name, group.Course.Name, day, rows);
    }

    public async Task SaveGroupAttendanceAsync(SaveGroupAttendanceDto dto, CancellationToken cancellationToken = default)
    {
        await CenterScope.EnsureGroupAccessAsync(_db, _currentUser, dto.GroupId, cancellationToken);

        var day = dto.Date.Date;
        var enrollmentIds = dto.Items.Select(i => i.EnrollmentId).ToList();
        var validEnrollments = await _db.CourseEnrollments
            .Where(e => e.GroupId == dto.GroupId && enrollmentIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id, cancellationToken);

        if (validEnrollments.Count != enrollmentIds.Count)
            throw new InvalidOperationException("Invalid enrollment for this group.");

        var existing = await _db.AttendanceRecords
            .Where(a => a.GroupId == dto.GroupId && a.Date == day)
            .ToDictionaryAsync(a => a.CourseEnrollmentId, cancellationToken);

        foreach (var item in dto.Items)
        {
            var enrollment = validEnrollments[item.EnrollmentId];
            if (existing.TryGetValue(item.EnrollmentId, out var record))
            {
                record.Status = item.Status;
                record.Note = item.Note;
                record.MarkedBy = _currentUser.UserName;
                record.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                _db.AttendanceRecords.Add(new AttendanceRecord
                {
                    CourseEnrollmentId = enrollment.Id,
                    GroupId = dto.GroupId,
                    StudentId = enrollment.StudentId,
                    Date = day,
                    Status = item.Status,
                    Note = item.Note,
                    MarkedBy = _currentUser.UserName
                });
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
