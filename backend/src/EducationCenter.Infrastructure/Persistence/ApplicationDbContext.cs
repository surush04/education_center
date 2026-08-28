using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<CourseEnrollment> CourseEnrollments => Set<CourseEnrollment>();
    public DbSet<PaymentPeriod> PaymentPeriods => Set<PaymentPeriod>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<CustomerLead> CustomerLeads => Set<CustomerLead>();
    public DbSet<LearningCenter> LearningCenters => Set<LearningCenter>();
    public DbSet<WebsiteSettings> WebsiteSettings => Set<WebsiteSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LearningCenter>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.Address).HasMaxLength(500);
            e.Property(x => x.Phone).HasMaxLength(50);
            e.Property(x => x.Email).HasMaxLength(200);
            e.Property(x => x.DescriptionJson).HasMaxLength(4000);
            e.Property(x => x.WorkingHours).HasMaxLength(200);
            e.Property(x => x.MapUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<UserAccount>(e =>
        {
            e.Property(x => x.Username).HasMaxLength(100);
            e.Property(x => x.PermissionsJson).HasMaxLength(8000);
            e.HasIndex(x => new { x.CenterId, x.Username }).IsUnique();
            e.HasOne(x => x.Teacher).WithMany().HasForeignKey(x => x.TeacherId);
            e.HasOne(x => x.Center).WithMany(x => x.Users).HasForeignKey(x => x.CenterId);
        });
        modelBuilder.Entity<Student>(e =>
        {
            e.Property(x => x.FirstName).HasMaxLength(100);
            e.Property(x => x.LastName).HasMaxLength(100);
            e.HasOne(x => x.Center).WithMany(x => x.Students).HasForeignKey(x => x.CenterId);
        });

        modelBuilder.Entity<Teacher>(e =>
        {
            e.Property(x => x.FirstName).HasMaxLength(100);
            e.Property(x => x.LastName).HasMaxLength(100);
            e.Property(x => x.Subject).HasMaxLength(200);
            e.Property(x => x.BioJson).HasMaxLength(4000);
            e.Property(x => x.ExperienceJson).HasMaxLength(4000);
            e.Property(x => x.PhotoUrl).HasMaxLength(500);
            e.HasOne(x => x.Center).WithMany(x => x.Teachers).HasForeignKey(x => x.CenterId);
        });

        modelBuilder.Entity<Course>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.DefaultMonthlyFee).HasPrecision(18, 2);
            e.Property(x => x.PublicDescriptionJson).HasMaxLength(4000);
            e.Property(x => x.WebsiteDurationJson).HasMaxLength(500);
            e.Property(x => x.WebsiteScheduleJson).HasMaxLength(500);
            e.HasOne(x => x.Center).WithMany(x => x.Courses).HasForeignKey(x => x.CenterId);
        });

        modelBuilder.Entity<Group>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.ScheduleDays).HasMaxLength(100);
            e.Property(x => x.StartTime).HasMaxLength(10);
            e.Property(x => x.EndTime).HasMaxLength(10);
            e.Property(x => x.DaySchedules).HasMaxLength(2000);
        });

        modelBuilder.Entity<CourseEnrollment>(e =>
        {
            e.Property(x => x.CustomMonthlyFee).HasPrecision(18, 2);
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.HasOne(x => x.Student).WithMany(x => x.Enrollments).HasForeignKey(x => x.StudentId);
            e.HasOne(x => x.Course).WithMany(x => x.Enrollments).HasForeignKey(x => x.CourseId);
            e.HasOne(x => x.Group).WithMany(x => x.Enrollments).HasForeignKey(x => x.GroupId);
        });

        modelBuilder.Entity<PaymentPeriod>(e =>
        {
            e.Property(x => x.RequiredAmount).HasPrecision(18, 2);
            e.Property(x => x.PaidAmount).HasPrecision(18, 2);
            e.Property(x => x.RemainingAmount).HasPrecision(18, 2);
            e.Property(x => x.OverpaidAmount).HasPrecision(18, 2);
            e.HasIndex(x => new { x.CourseEnrollmentId, x.Year, x.Month }).IsUnique();
        });

        modelBuilder.Entity<PaymentTransaction>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.CreatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.Property(x => x.EntityName).HasMaxLength(100);
            e.Property(x => x.Action).HasMaxLength(50);
            e.Property(x => x.ChangedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<AttendanceRecord>(e =>
        {
            e.HasIndex(x => new { x.CourseEnrollmentId, x.Date }).IsUnique();
            e.HasOne(x => x.CourseEnrollment).WithMany().HasForeignKey(x => x.CourseEnrollmentId);
            e.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId);
            e.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId);
        });

        modelBuilder.Entity<CustomerLead>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(200);
            e.Property(x => x.Phone).HasMaxLength(50);
            e.Property(x => x.Email).HasMaxLength(200);
            e.Property(x => x.Message).HasMaxLength(2000);
            e.Property(x => x.AdminMessage).HasMaxLength(2000);
            e.HasOne(x => x.Center).WithMany(x => x.Leads).HasForeignKey(x => x.CenterId);
        });

        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(entity => entity.GetForeignKeys())
                     .Where(fk => fk.DeleteBehavior == DeleteBehavior.Cascade))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
