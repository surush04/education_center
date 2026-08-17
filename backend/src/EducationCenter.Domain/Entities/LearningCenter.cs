using EducationCenter.Domain.Common;

namespace EducationCenter.Domain.Entities;

public class LearningCenter : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;

    // Website CMS
    public string? DescriptionJson { get; set; }
    public string? WorkingHours { get; set; }
    public string? MapUrl { get; set; }
    public bool ShowOnWebsite { get; set; } = true;
    public int WebsiteDisplayOrder { get; set; }

    public ICollection<UserAccount> Users { get; set; } = [];
    public ICollection<Teacher> Teachers { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Course> Courses { get; set; } = [];
    public ICollection<CustomerLead> Leads { get; set; } = [];
}
