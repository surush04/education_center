using EducationCenter.Domain.Enums;

namespace EducationCenter.Application.DTOs.Leads;

public record CreateLeadDto(string FullName, string Phone, string? Email, string? Message);

public record ReplyLeadDto(string Message);

public record CustomerLeadDto(
    Guid Id,
    string FullName,
    string Phone,
    string? Email,
    string? Message,
    LeadStatus Status,
    string? AdminMessage,
    DateTime CreatedAt,
    DateTime? ContactedAt);
