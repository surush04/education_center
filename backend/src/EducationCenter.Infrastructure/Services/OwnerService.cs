using EducationCenter.Application.DTOs.Centers;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Services;

public class OwnerService(ApplicationDbContext db, ICurrentUserService currentUser) : IOwnerService
{
    public async Task<IReadOnlyList<LearningCenterDto>> GetCentersAsync(CancellationToken cancellationToken = default)
    {
        EnsureOwner();
        var centers = await db.LearningCenters.OrderBy(c => c.Name).ToListAsync(cancellationToken);
        var result = new List<LearningCenterDto>();
        foreach (var c in centers)
            result.Add(await MapCenterAsync(c, cancellationToken));
        return result;
    }

    public async Task<LearningCenterDto> CreateCenterAsync(CreateLearningCenterDto dto, CancellationToken cancellationToken = default)
    {
        EnsureOwner();
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("Center name is required.");

        var center = new LearningCenter
        {
            Name = dto.Name.Trim(),
            Address = dto.Address?.Trim(),
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            IsActive = true
        };
        db.LearningCenters.Add(center);
        await db.SaveChangesAsync(cancellationToken);
        return await MapCenterAsync(center, cancellationToken);
    }

    public async Task<CenterAdminDto> CreateCenterAdminAsync(Guid centerId, CreateCenterAdminDto dto, CancellationToken cancellationToken = default)
    {
        EnsureOwner();
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            throw new InvalidOperationException("Username and password are required.");

        var center = await db.LearningCenters.FirstOrDefaultAsync(c => c.Id == centerId, cancellationToken)
            ?? throw new InvalidOperationException("Center not found.");

        var username = dto.Username.Trim().ToLowerInvariant();
        var exists = await db.UserAccounts.AnyAsync(
            u => u.CenterId == centerId && u.Username == username, cancellationToken);
        if (exists)
            throw new InvalidOperationException("Username already exists in this center.");

        var admin = new UserAccount
        {
            Username = username,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            Role = UserRole.CenterAdmin,
            CenterId = center.Id,
            IsActive = true,
            CanManagePayments = true
        };
        db.UserAccounts.Add(admin);
        await db.SaveChangesAsync(cancellationToken);
        return new CenterAdminDto(admin.Id, admin.Username, admin.IsActive, admin.CreatedAt);
    }

    public async Task<CenterAdminDto> UpdateCenterAdminCredentialsAsync(
        Guid centerId, Guid adminId, UpdateCenterAdminCredentialsDto dto, CancellationToken cancellationToken = default)
    {
        EnsureOwner();
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            throw new InvalidOperationException("Username and password are required.");

        var admin = await db.UserAccounts.FirstOrDefaultAsync(
            u => u.Id == adminId && u.CenterId == centerId && u.Role == UserRole.CenterAdmin, cancellationToken)
            ?? throw new InvalidOperationException("Admin not found.");

        var username = dto.Username.Trim().ToLowerInvariant();
        var exists = await db.UserAccounts.AnyAsync(
            u => u.CenterId == centerId && u.Username == username && u.Id != adminId, cancellationToken);
        if (exists)
            throw new InvalidOperationException("Username already exists in this center.");

        admin.Username = username;
        admin.PasswordHash = PasswordHasher.Hash(dto.Password);
        admin.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return new CenterAdminDto(admin.Id, admin.Username, admin.IsActive, admin.CreatedAt);
    }

    public async Task<IReadOnlyList<CenterAdminDto>> GetCenterAdminsAsync(Guid centerId, CancellationToken cancellationToken = default)
    {
        EnsureOwner();
        var exists = await db.LearningCenters.AnyAsync(c => c.Id == centerId, cancellationToken);
        if (!exists) throw new InvalidOperationException("Center not found.");

        return await db.UserAccounts
            .Where(u => u.CenterId == centerId && u.Role == UserRole.CenterAdmin)
            .OrderBy(u => u.Username)
            .Select(u => new CenterAdminDto(u.Id, u.Username, u.IsActive, u.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    private void EnsureOwner()
    {
        if (currentUser.Role != UserRole.Owner)
            throw new UnauthorizedAccessException("Owner access required.");
    }

    private async Task<LearningCenterDto> MapCenterAsync(LearningCenter c, CancellationToken cancellationToken)
    {
        var teacherCount = await db.Teachers.CountAsync(t => t.CenterId == c.Id, cancellationToken);
        var courseCount = await db.Courses.CountAsync(x => x.CenterId == c.Id, cancellationToken);
        var studentCount = await db.Students.CountAsync(s => s.CenterId == c.Id, cancellationToken);
        var adminCount = await db.UserAccounts.CountAsync(
            u => u.CenterId == c.Id && u.Role == UserRole.CenterAdmin, cancellationToken);
        return new LearningCenterDto(
            c.Id, c.Name, c.Address, c.Phone, c.Email, c.IsActive,
            teacherCount, courseCount, studentCount, adminCount);
    }
}
