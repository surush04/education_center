using EducationCenter.Domain.Common;

namespace EducationCenter.Domain.Entities;

public class Group : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public Guid TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public string ScheduleDays { get; set; } = string.Empty;
    public string StartTime { get; set; } = "09:00";
    public string? EndTime { get; set; }
    /// <summary>JSON: [{"day":"Mon","start":"09:00","end":"10:30"},...]</summary>
    public string? DaySchedules { get; set; }

    public ICollection<CourseEnrollment> Enrollments { get; set; } = [];
}
