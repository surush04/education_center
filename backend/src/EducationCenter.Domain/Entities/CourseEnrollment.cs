using EducationCenter.Domain.Common;
using EducationCenter.Domain.Enums;

namespace EducationCenter.Domain.Entities;

public class CourseEnrollment : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public Guid GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal? CustomMonthlyFee { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
    public string? Notes { get; set; }
    public int? CompletionPercent { get; set; }
    /// <summary>True when this is the student's first enrollment at the center.</summary>
    public bool IsNewStudent { get; set; }

    public ICollection<PaymentPeriod> PaymentPeriods { get; set; } = [];
    public ICollection<PaymentTransaction> PaymentTransactions { get; set; } = [];

    public decimal MonthlyFee => CustomMonthlyFee ?? Course?.DefaultMonthlyFee ?? 0;
}
