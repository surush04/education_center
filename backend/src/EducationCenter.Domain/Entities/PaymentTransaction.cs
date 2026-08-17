using EducationCenter.Domain.Common;
using EducationCenter.Domain.Enums;

namespace EducationCenter.Domain.Entities;

public class PaymentTransaction : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public Guid CourseEnrollmentId { get; set; }
    public CourseEnrollment CourseEnrollment { get; set; } = null!;
    public Guid PaymentPeriodId { get; set; }
    public PaymentPeriod PaymentPeriod { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? Note { get; set; }
    public string CreatedBy { get; set; } = "system";
}
