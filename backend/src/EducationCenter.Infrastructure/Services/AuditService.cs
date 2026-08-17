using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using EducationCenter.Infrastructure.Persistence;

namespace EducationCenter.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _db;

    public AuditService(ApplicationDbContext db) => _db = db;

    public async Task LogAsync(string entityName, Guid entityId, string action, string? oldValues, string? newValues, string changedBy, CancellationToken cancellationToken = default)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            OldValues = oldValues,
            NewValues = newValues,
            ChangedBy = changedBy
        });
        await _db.SaveChangesAsync(cancellationToken);
    }
}
