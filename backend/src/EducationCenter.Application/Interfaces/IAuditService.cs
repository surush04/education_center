namespace EducationCenter.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(string entityName, Guid entityId, string action, string? oldValues, string? newValues, string changedBy, CancellationToken cancellationToken = default);
}
