using EducationCenter.Domain.Common;
using EducationCenter.Domain.Enums;

namespace EducationCenter.Domain.Entities;

public class AttendanceRecord : BaseEntity
{
    public Guid CourseEnrollmentId { get; set; }
    public CourseEnrollment CourseEnrollment { get; set; } = null!;
    public Guid GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public DateTime Date { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Absent;
    public string MarkedBy { get; set; } = string.Empty;
    public string? Note { get; set; }
}
