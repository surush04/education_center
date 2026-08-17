using EducationCenter.Domain.Common;
using EducationCenter.Domain.Enums;

namespace EducationCenter.Domain.Entities;

public class CustomerLead : BaseEntity
{
    public Guid CenterId { get; set; }
    public LearningCenter Center { get; set; } = null!;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Message { get; set; }
    public LeadStatus Status { get; set; } = LeadStatus.New;
    public string? AdminMessage { get; set; }
    public DateTime? ContactedAt { get; set; }
}
