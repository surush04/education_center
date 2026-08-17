using EducationCenter.Domain.Common;

namespace EducationCenter.Domain.Entities;

public class Student : BaseEntity
{
    public Guid CenterId { get; set; }
    public LearningCenter Center { get; set; } = null!;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CourseEnrollment> Enrollments { get; set; } = [];
    public ICollection<PaymentPeriod> PaymentPeriods { get; set; } = [];
    public ICollection<PaymentTransaction> PaymentTransactions { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}".Trim();
}
