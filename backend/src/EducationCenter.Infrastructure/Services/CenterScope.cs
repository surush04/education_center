using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Services;

public static class CenterScope
{
    public static Guid? GetFilterCenterId(ICurrentUserService user)
    {
        if (user.Role == UserRole.Owner)
            return user.ActiveCenterId;

        if (!user.CenterId.HasValue)
            throw new UnauthorizedAccessException("Center not assigned.");

        return user.CenterId.Value;
    }

    public static Guid RequireScopedCenterId(ICurrentUserService user)
    {
        var centerId = GetFilterCenterId(user);
        if (!centerId.HasValue)
            throw new InvalidOperationException("Select a learning center first.");
        return centerId.Value;
    }

    public static Guid RequireCenterId(ICurrentUserService user)
    {
        if (!user.CenterId.HasValue)
            throw new UnauthorizedAccessException("Center not assigned.");
        return user.CenterId.Value;
    }

    public static Guid ResolveWriteCenterId(ICurrentUserService user, Guid? requestedCenterId)
    {
        if (user.Role == UserRole.Owner)
        {
            if (user.ActiveCenterId.HasValue)
                return user.ActiveCenterId.Value;
            if (requestedCenterId.HasValue && requestedCenterId.Value != Guid.Empty)
                return requestedCenterId.Value;
            throw new InvalidOperationException("Center must be selected.");
        }

        return RequireCenterId(user);
    }

    public static void EnsureSameCenter(Guid entityCenterId, Guid targetCenterId)
    {
        if (entityCenterId != targetCenterId)
            throw new InvalidOperationException("Cross-center operation is not allowed.");
    }

    public static IQueryable<T> ApplyCenterFilter<T>(
        IQueryable<T> query,
        ICurrentUserService user,
        Func<IQueryable<T>, Guid, IQueryable<T>> filterByCenter)
    {
        var centerId = user.Role == UserRole.Owner ? user.ActiveCenterId : GetFilterCenterId(user);
        return centerId.HasValue ? filterByCenter(query, centerId.Value) : query;
    }

    public static IQueryable<T> ApplyRequiredCenterFilter<T>(
        IQueryable<T> query,
        ICurrentUserService user,
        Func<IQueryable<T>, Guid, IQueryable<T>> filterByCenter)
    {
        var centerId = user.Role == UserRole.Owner ? user.ActiveCenterId : GetFilterCenterId(user);
        return centerId.HasValue ? filterByCenter(query, centerId.Value) : query;
    }

    public static async Task EnsureGroupAccessAsync(
        ApplicationDbContext db,
        ICurrentUserService user,
        Guid groupId,
        CancellationToken cancellationToken = default)
    {
        if (user.Role == UserRole.Owner)
        {
            if (user.ActiveCenterId.HasValue)
            {
                var inCenter = await db.Groups.AnyAsync(
                    g => g.Id == groupId && g.Course.CenterId == user.ActiveCenterId.Value,
                    cancellationToken);
                if (!inCenter)
                    throw new UnauthorizedAccessException("You do not have access to this group.");
            }
            return;
        }

        if (user.Role == UserRole.CenterAdmin)
        {
            if (user.CenterId.HasValue)
            {
                var inCenter = await db.Groups.AnyAsync(
                    g => g.Id == groupId && g.Course.CenterId == user.CenterId.Value,
                    cancellationToken);
                if (!inCenter)
                    throw new UnauthorizedAccessException("You do not have access to this group.");
            }
            return;
        }

        if (user.Role == UserRole.Teacher)
        {
            var teacherId = user.TeacherId
                ?? throw new UnauthorizedAccessException("Teacher account required.");

            var ownsGroup = await db.Groups.AnyAsync(
                g => g.Id == groupId && g.TeacherId == teacherId,
                cancellationToken);
            if (!ownsGroup)
                throw new UnauthorizedAccessException("You do not have access to this group.");
            return;
        }

        throw new UnauthorizedAccessException("Access denied.");
    }
}
