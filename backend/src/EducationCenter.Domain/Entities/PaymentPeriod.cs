using EducationCenter.Domain.Common;
using EducationCenter.Domain.Enums;

namespace EducationCenter.Domain.Entities;

public class PaymentPeriod : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public Guid CourseEnrollmentId { get; set; }
    public CourseEnrollment CourseEnrollment { get; set; } = null!;
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal RequiredAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Unpaid;
    public DateTime DueDate { get; set; }
    public decimal OverpaidAmount { get; set; }

    public ICollection<PaymentTransaction> Transactions { get; set; } = [];
}
