using EducationCenter.Domain.Common;

namespace EducationCenter.Domain.Entities;

public class Teacher : BaseEntity
{
    public Guid CenterId { get; set; }
    public LearningCenter Center { get; set; } = null!;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Subject { get; set; }
    public bool IsActive { get; set; } = true;

    // Website CMS
    public string? BioJson { get; set; }
    public string? ExperienceJson { get; set; }
    public string? PhotoUrl { get; set; }
    public bool ShowOnWebsite { get; set; }
    public int WebsiteDisplayOrder { get; set; }

    public ICollection<Group> Groups { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}".Trim();
}
