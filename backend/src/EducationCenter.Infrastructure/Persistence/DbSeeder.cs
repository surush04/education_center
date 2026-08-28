using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Common;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Persistence;

public static class DbSeeder
{
    private const int CenterCount = 5;
    private const int TeachersPerCenter = 4;
    private const int CoursesPerTeacher = 3;
    private const int StudentsPerCourse = 8;

    private static readonly string[] CenterNames =
    [
        "British School Dushanbe",
        "British School Kulob",
        "British School Khujand",
        "British School Bokhtar",
        "British School Istaravshan"
    ];

    private static readonly string[] CenterAddresses =
    [
        "ш. Душанбе, хиёбони Рудакӣ 95",
        "ш. Кӯлоб, кӯчаи Ленин 12",
        "ш. Хуҷанд, хиёбони И. Сомонӣ 45",
        "ш. Бохтар, хиёбони А. Ҷомӣ 28",
        "ш. Истаравшан, хиёбони Бобоҷон Ғафуров 7"
    ];

    private static readonly string[] Subjects =
    [
        "General English", "Round-Up Elementary", "Round-Up Intermediate",
        "IELTS Preparation", "Speaking Club", "Kids English"
    ];

    private static readonly string[] CourseTemplates =
    [
        "Round-Up Elementary", "Round-Up Pre-Intermediate", "Round-Up Intermediate",
        "Round-Up Upper-Intermediate", "General English A1", "General English A2",
        "IELTS Foundation", "Speaking Intensive", "Kids English Starter"
    ];

    private static readonly string[] FirstNames =
    [
        "Ali", "Sara", "Dilshod", "Madina", "Rustam", "Nigora", "Farhod", "Zarina",
        "Jamshed", "Parvina", "Bekzod", "Gulru", "Shahlo", "Aziz", "Mavjuda", "Kamol"
    ];

    private static readonly string[] LastNames =
    [
        "Rahimov", "Karimova", "Saidov", "Nazarova", "Umarov", "Hakimova",
        "Juraev", "Mirzoeva", "Boboev", "Sharipova", "Yusufi", "Ismoilova"
    ];

    public static async Task SeedAsync(ApplicationDbContext db, IFinanceService financeService, bool resetDatabase = false)
    {
        if (resetDatabase || !await db.Teachers.AnyAsync())
        {
            await ClearDatabaseAsync(db);
            await SeedFreshDataAsync(db, financeService);
            return;
        }
        await EnsureOwnerAndCenterAsync(db, financeService);
    }

    private static async Task ClearDatabaseAsync(ApplicationDbContext db)
    {
        await db.PaymentTransactions.ExecuteDeleteAsync();
        await db.AttendanceRecords.ExecuteDeleteAsync();
        await db.PaymentPeriods.ExecuteDeleteAsync();
        await db.CourseEnrollments.ExecuteDeleteAsync();
        await db.AuditLogs.ExecuteDeleteAsync();
        await db.Groups.ExecuteDeleteAsync();
        await db.Courses.ExecuteDeleteAsync();
        await db.CustomerLeads.ExecuteDeleteAsync();
        await db.UserAccounts.ExecuteDeleteAsync();
        await db.Teachers.ExecuteDeleteAsync();
        await db.Students.ExecuteDeleteAsync();
        await db.LearningCenters.ExecuteDeleteAsync();
        await db.WebsiteSettings.ExecuteDeleteAsync();
    }

    private static async Task SeedFreshDataAsync(ApplicationDbContext db, IFinanceService financeService)
    {
        var enrollmentIds = new List<Guid>();
        var startDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

        db.UserAccounts.Add(new UserAccount
        {
            Username = "owner",
            PasswordHash = PasswordHasher.Hash("owner123"),
            Role = UserRole.Owner,
            IsActive = true
        });

        for (var ci = 0; ci < CenterCount; ci++)
        {
            var center = new LearningCenter
            {
                Name = CenterNames[ci],
                Address = CenterAddresses[ci],
                Phone = $"+992 90 {100 + ci} 00 00",
                Email = $"center{ci + 1}@britishschool.tj",
                DescriptionJson = LocalizedText.Create(
                    $"Маркази British School — {CenterNames[ci]}",
                    $"Центр British School — {CenterNames[ci]}",
                    $"British School center — {CenterNames[ci]}"),
                WorkingHours = "Пн–Ҷм: 08:00–20:00",
                ShowOnWebsite = ci < 3,
                WebsiteDisplayOrder = ci + 1,
                IsActive = true
            };
            db.LearningCenters.Add(center);
            await db.SaveChangesAsync();

            db.UserAccounts.Add(new UserAccount
            {
                Username = $"admin{ci + 1}",
                PasswordHash = PasswordHasher.Hash("admin123"),
                Role = UserRole.CenterAdmin,
                CenterId = center.Id,
                IsActive = true,
                CanManagePayments = true
            });
            await db.SaveChangesAsync();

            for (var ti = 0; ti < TeachersPerCenter; ti++)
            {
                var firstName = FirstNames[(ci * TeachersPerCenter + ti) % FirstNames.Length];
                var lastName = LastNames[(ci * TeachersPerCenter + ti) % LastNames.Length];
                var subject = Subjects[(ci * TeachersPerCenter + ti) % Subjects.Length];

                var teacher = new Teacher
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Subject = subject,
                    Phone = $"+992 90 {200 + ci}{ti} {10 + ti} {20 + ti}",
                    BioJson = LocalizedText.Create(
                        $"Муаллими {subject} дар {CenterNames[ci]}",
                        $"Преподаватель {subject} в {CenterNames[ci]}",
                        $"{subject} teacher at {CenterNames[ci]}"),
                    ExperienceJson = LocalizedText.Create("5+ сол", "5+ лет", "5+ years"),
                    PhotoUrl = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(firstName + "+" + lastName)}&size=256&background=d4af37&color=1a1a1a&bold=true",
                    ShowOnWebsite = ci < 3 && ti < 2,
                    WebsiteDisplayOrder = ci * TeachersPerCenter + ti + 1,
                    IsActive = true,
                    CenterId = center.Id
                };
                db.Teachers.Add(teacher);
                await db.SaveChangesAsync();

                db.UserAccounts.Add(new UserAccount
                {
                    Username = $"teacher{ci + 1}_{ti + 1}",
                    PasswordHash = PasswordHasher.Hash("teacher123"),
                    Role = UserRole.Teacher,
                    TeacherId = teacher.Id,
                    CenterId = center.Id,
                    IsActive = true,
                    CanManagePayments = ti == 0
                });
                await db.SaveChangesAsync();

                for (var coi = 0; coi < CoursesPerTeacher; coi++)
                {
                    var courseIndex = ci * TeachersPerCenter * CoursesPerTeacher + ti * CoursesPerTeacher + coi;
                    var courseName = $"{CourseTemplates[courseIndex % CourseTemplates.Length]} ({firstName})";
                    var durationMonths = 4 + (courseIndex % 3);

                    var course = new Course
                    {
                        Name = courseName,
                        Description = $"{courseName} at {CenterNames[ci]}",
                        DefaultMonthlyFee = 0,
                        DurationMonths = durationMonths,
                        IsArchived = false,
                        PublicDescriptionJson = LocalizedText.Create(
                            $"Курси {courseName}",
                            $"Курс {courseName}",
                            $"Course {courseName}"),
                        WebsiteDurationJson = LocalizedText.Create($"{durationMonths} моҳ", $"{durationMonths} мес.", $"{durationMonths} months"),
                        WebsiteScheduleJson = LocalizedText.Create("2 маротиба дар ҳафта", "2 раза в неделю", "2 times per week"),
                        ShowOnWebsite = ci < 3 && coi == 0,
                        WebsiteDisplayOrder = courseIndex + 1,
                        CenterId = center.Id
                    };
                    db.Courses.Add(course);
                    await db.SaveChangesAsync();

                    var group = new Group
                    {
                        Name = $"{courseName} — Group A",
                        CourseId = course.Id,
                        TeacherId = teacher.Id,
                        ScheduleDays = "Mon,Wed,Fri",
                        StartTime = "09:00",
                        EndTime = "10:30",
                        DaySchedules = """[{"day":"Mon","start":"09:00","end":"10:30"},{"day":"Wed","start":"09:00","end":"10:30"},{"day":"Fri","start":"09:00","end":"10:30"}]""",
                        IsActive = true
                    };
                    db.Groups.Add(group);
                    await db.SaveChangesAsync();

                    var monthlyFee = 250m + (courseIndex % 5) * 50m;

                    for (var si = 0; si < StudentsPerCourse; si++)
                    {
                        var studentIndex = courseIndex * StudentsPerCourse + si;
                        var student = new Student
                        {
                            FirstName = FirstNames[studentIndex % FirstNames.Length],
                            LastName = LastNames[(studentIndex / FirstNames.Length) % LastNames.Length],
                            Phone = $"+992 91 {300 + (studentIndex % 100):D3} {(studentIndex % 90 + 10):D2} {(studentIndex % 80 + 10):D2}",
                            Email = $"student{studentIndex + 1}@example.tj",
                            IsActive = true,
                            CenterId = center.Id
                        };
                        db.Students.Add(student);
                        await db.SaveChangesAsync();

                        var enrollment = new CourseEnrollment
                        {
                            StudentId = student.Id,
                            CourseId = course.Id,
                            GroupId = group.Id,
                            StartDate = startDate,
                            EndDate = startDate.AddMonths(durationMonths - 1),
                            CustomMonthlyFee = monthlyFee,
                            Status = EnrollmentStatus.Active,
                            IsNewStudent = true
                        };
                        db.CourseEnrollments.Add(enrollment);
                        await db.SaveChangesAsync();
                        enrollmentIds.Add(enrollment.Id);
                    }
                }
            }
        }

        if (!await db.WebsiteSettings.AnyAsync())
            db.WebsiteSettings.Add(new WebsiteSettings { SatisfactionPercent = 92 });

        await db.SaveChangesAsync();

        foreach (var enrollmentId in enrollmentIds)
            await financeService.GeneratePaymentPeriodsForEnrollmentAsync(enrollmentId);

        Console.WriteLine($"[Seed] Created: 1 owner, {CenterCount} admins, {CenterCount * TeachersPerCenter} teachers, " +
                          $"{CenterCount * TeachersPerCenter * CoursesPerTeacher} courses, " +
                          $"{CenterCount * TeachersPerCenter * CoursesPerTeacher * StudentsPerCourse} students.");
    }

    private static async Task EnsureOwnerAndCenterAsync(ApplicationDbContext db, IFinanceService financeService)
    {
        if (!await db.LearningCenters.AnyAsync())
            await SeedFreshDataAsync(db, financeService);

        if (!await db.WebsiteSettings.AnyAsync())
        {
            db.WebsiteSettings.Add(new WebsiteSettings());
            await db.SaveChangesAsync();
        }
        if (!await db.UserAccounts.AnyAsync(u => u.Role == UserRole.Owner))
        {
            db.UserAccounts.Add(new UserAccount
            {
                Username = "owner",
                PasswordHash = PasswordHasher.Hash("owner123"),
                Role = UserRole.Owner,
                IsActive = true
            });
            await db.SaveChangesAsync();
        }
    }
}
