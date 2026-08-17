using EducationCenter.Domain.Common;

namespace EducationCenter.Domain.Entities;

public class Course : BaseEntity
{
    public Guid CenterId { get; set; }
    public LearningCenter Center { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal DefaultMonthlyFee { get; set; }
    public int DurationMonths { get; set; }
    public bool IsArchived { get; set; }

    // Website CMS
    public string? PublicDescriptionJson { get; set; }
    public string? WebsiteDurationJson { get; set; }
    public string? WebsiteScheduleJson { get; set; }
    public bool ShowOnWebsite { get; set; }
    public int WebsiteDisplayOrder { get; set; }

    public ICollection<Group> Groups { get; set; } = [];
    public ICollection<CourseEnrollment> Enrollments { get; set; } = [];
}
