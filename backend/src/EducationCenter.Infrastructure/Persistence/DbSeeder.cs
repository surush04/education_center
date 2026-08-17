using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Common;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Persistence;

public static class DbSeeder
{
    private record TeacherSeed(
        string First, string Last, string Username, string Subject,
        string BioTg, string BioRu, string BioEn,
        string ExpTg, string ExpRu, string ExpEn,
        int Order);

    private record CourseSeed(
        string Name,
        string DescTg, string DescRu, string DescEn,
        string DurTg, string DurRu, string DurEn,
        string SchTg, string SchRu, string SchEn,
        int Order);

    private record CenterSeed(
        string Name, string Address, string Phone, string Email,
        string DescTg, string DescRu, string DescEn,
        string Hours, int Order);

    private static readonly CenterSeed[] Centers =
    [
        new("British School Dushanbe", "ш. Душанбе, хиёбони Рудакӣ 95", "+992 90 123 45 67", "dushanbe@britishschool.tj",
            "Маркази асосии British School дар пойтахт. Round-Up, IELTS ва General English.",
            "Главный центр British School в столице. Round-Up, IELTS и General English.",
            "Main British School center in the capital. Round-Up, IELTS and General English.",
            "Пн–Ҷм: 08:00–20:00", 1),
        new("British School Kulob", "ш. Кӯлоб, кӯчаи Ленин 12", "+992 90 234 56 78", "kulob@britishschool.tj",
            "Филиали British School дар Кӯлоб — омӯзиши забони англисӣ барои ҳама синну сол.",
            "Филиал British School в Кулябе — обучение английскому для всех возрастов.",
            "British School branch in Kulob — English courses for all ages.",
            "Пн–Ҷм: 09:00–18:00", 2),
        new("British School Khujand", "ш. Хуҷанд, хиёбони И. Сомонӣ 45", "+992 90 345 67 89", "khujand@britishschool.tj",
            "Маркази British School дар Хуҷанд — муаллимони сертификатдошта ва барномаи Round-Up.",
            "Центр British School в Худжанде — сертифицированные преподаватели и программа Round-Up.",
            "British School center in Khujand — certified teachers and Round-Up program.",
            "Пн–Ҷм: 09:00–19:00", 3)
    ];

    private static readonly TeacherSeed[] Teachers =
    [
        new("Ikrom", "Umarzoda", "ikrom", "General English",
            "Муаллими забони англисӣ бо таҷрибаи бисёр. Ба донишҷӯён сабр ва дӯстона омӯзиш медиҳад.",
            "Опытный преподаватель английского. Терпеливо и дружелюбно обучает студентов.",
            "Experienced English teacher. Patient and friendly approach to every student.",
            "6+ сол таҷриба", "6+ лет опыта", "6+ years experience", 1),
        new("Akbar", "Rahimov", "akbar", "Round-Up / Elementary",
            "Мутахассиси Round-Up Elementary. Фокус бар грамматика ва луғати амалӣ.",
            "Специалист Round-Up Elementary. Фокус на грамматике и практической лексике.",
            "Round-Up Elementary specialist. Focus on grammar and practical vocabulary.",
            "5 сол дар British School", "5 лет в British School", "5 years at British School", 2),
        new("Husayn", "Karimov", "husayn", "Pre-Intermediate / Intermediate",
            "Муаллими сатҳҳои миёна. Speaking, listening ва навиштанро пеш мебарад.",
            "Преподаватель средних уровней. Акцент на speaking, listening и writing.",
            "Mid-level instructor. Emphasis on speaking, listening and writing skills.",
            "7 сол таҷриба, TESOL", "7 лет опыта, TESOL", "7 years experience, TESOL", 3),
        new("Zuhro", "Nazarova", "zuhro", "Upper-Intermediate",
            "Муаллими сатҳи баланд. Барои IELTS ва Academic English омода мекунад.",
            "Преподаватель продвинутого уровня. Готовит к IELTS и Academic English.",
            "Advanced level teacher. Prepares students for IELTS and Academic English.",
            "8 сол таҷриба", "8 лет опыта", "8 years experience", 4),
        new("Tahmina", "Saidova", "tahmina", "Round-Up / Kids",
            "Бо кӯдакон ва наврасон кор мекунад. Дарси ҷолиб ва фаъол.",
            "Работает с детьми и подростками. Интересные и активные уроки.",
            "Works with children and teens. Engaging and active lessons.",
            "4 сол таҷриба", "4 года опыта", "4 years experience", 5),
        new("Farhod", "Umarzoda", "umarzoda", "Speaking Club",
            "Масъули Speaking Club. Суханронии озод ва confidence-building.",
            "Руководитель Speaking Club. Свободное общение и уверенность.",
            "Speaking Club lead. Free conversation and confidence building.",
            "5+ сол таҷриба", "5+ лет опыта", "5+ years experience", 6)
    ];

    private static readonly CourseSeed[] Courses =
    [
        new("Round-Up Elementary",
            "Сатҳи Elementary — грамматика, луғат ва суханронии рӯзмарра бо Round-Up.",
            "Уровень Elementary — грамматика, лексика и разговорная речь с Round-Up.",
            "Elementary level — grammar, vocabulary and daily conversation with Round-Up.",
            "4 моҳ", "4 месяца", "4 months",
            "2 маротиба дар ҳафта", "2 раза в неделю", "2 times per week", 1),
        new("Round-Up Pre-Intermediate",
            "Pre-Intermediate — гузариш аз Elementary ба сатҳи миёна.",
            "Pre-Intermediate — переход от Elementary к среднему уровню.",
            "Pre-Intermediate — bridge from Elementary to intermediate level.",
            "5 моҳ", "5 месяцев", "5 months",
            "3 маротиба дар ҳафта", "3 раза в неделю", "3 times per week", 2),
        new("Round-Up Intermediate",
            "Intermediate — суханронии озод, reading ва writing.",
            "Intermediate — свободное общение, reading и writing.",
            "Intermediate — fluent speaking, reading and writing skills.",
            "6 моҳ", "6 месяцев", "6 months",
            "3 маротиба дар ҳафта", "3 раза в неделю", "3 times per week", 3),
        new("Round-Up Upper-Intermediate",
            "Upper-Intermediate — омода шудан барои IELTS ва кори байналмилалӣ.",
            "Upper-Intermediate — подготовка к IELTS и международной работе.",
            "Upper-Intermediate — preparation for IELTS and international careers.",
            "6 моҳ", "6 месяцев", "6 months",
            "3 маротиба дар ҳафта", "3 раза в неделю", "3 times per week", 4)
    ];

    public static async Task SeedAsync(ApplicationDbContext db, IFinanceService financeService, bool resetDatabase = false)
    {
        if (resetDatabase || !await db.Teachers.AnyAsync())
        {
            await ClearDatabaseAsync(db);
            await SeedFreshDataAsync(db);
            return;
        }
        await EnsureOwnerAndCenterAsync(db);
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

    private static async Task SeedFreshDataAsync(ApplicationDbContext db)
    {
        var centerEntities = Centers.Select(c => new LearningCenter
        {
            Name = c.Name,
            Address = c.Address,
            Phone = c.Phone,
            Email = c.Email,
            DescriptionJson = LocalizedText.Create(c.DescTg, c.DescRu, c.DescEn),
            WorkingHours = c.Hours,
            ShowOnWebsite = true,
            WebsiteDisplayOrder = c.Order,
            IsActive = true
        }).ToList();

        db.LearningCenters.AddRange(centerEntities);
        await db.SaveChangesAsync();

        var mainCenter = centerEntities[0];

        db.UserAccounts.Add(new UserAccount
        {
            Username = "owner",
            PasswordHash = PasswordHasher.Hash("owner123"),
            Role = UserRole.Owner,
            IsActive = true
        });

        db.UserAccounts.Add(new UserAccount
        {
            Username = "admin",
            PasswordHash = PasswordHasher.Hash("admin123"),
            Role = UserRole.CenterAdmin,
            CenterId = mainCenter.Id,
            IsActive = true,
            CanManagePayments = true
        });

        var teacherEntities = Teachers.Select(t => new Teacher
        {
            FirstName = t.First,
            LastName = t.Last,
            Subject = t.Subject,
            Phone = $"+992 90 {100 + t.Order} {10 + t.Order} {20 + t.Order}",
            BioJson = LocalizedText.Create(t.BioTg, t.BioRu, t.BioEn),
            ExperienceJson = LocalizedText.Create(t.ExpTg, t.ExpRu, t.ExpEn),
            PhotoUrl = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(t.First + "+" + t.Last)}&size=256&background=d4af37&color=1a1a1a&bold=true",
            ShowOnWebsite = true,
            WebsiteDisplayOrder = t.Order,
            IsActive = true,
            CenterId = mainCenter.Id
        }).ToList();

        db.Teachers.AddRange(teacherEntities);
        await db.SaveChangesAsync();

        for (var i = 0; i < teacherEntities.Count; i++)
        {
            db.UserAccounts.Add(new UserAccount
            {
                Username = Teachers[i].Username,
                PasswordHash = PasswordHasher.Hash("teacher123"),
                Role = UserRole.Teacher,
                TeacherId = teacherEntities[i].Id,
                CenterId = mainCenter.Id,
                IsActive = true,
                CanManagePayments = i < 2
            });
        }

        for (var ci = 0; ci < Courses.Length; ci++)
        {
            var c = Courses[ci];
            var teacher = teacherEntities[ci % teacherEntities.Count];
            var course = new Course
            {
                Name = c.Name,
                Description = c.DescEn,
                DefaultMonthlyFee = 0,
                DurationMonths = 4 + ci,
                IsArchived = false,
                PublicDescriptionJson = LocalizedText.Create(c.DescTg, c.DescRu, c.DescEn),
                WebsiteDurationJson = LocalizedText.Create(c.DurTg, c.DurRu, c.DurEn),
                WebsiteScheduleJson = LocalizedText.Create(c.SchTg, c.SchRu, c.SchEn),
                ShowOnWebsite = true,
                WebsiteDisplayOrder = c.Order,
                CenterId = mainCenter.Id
            };
            db.Courses.Add(course);
            await db.SaveChangesAsync();

            db.Groups.Add(new Group
            {
                Name = $"{c.Name} — Group A",
                CourseId = course.Id,
                TeacherId = teacher.Id,
                ScheduleDays = "Mon,Wed,Fri",
                StartTime = "09:00",
                EndTime = "10:30",
                DaySchedules = """[{"day":"Mon","start":"09:00","end":"10:30"},{"day":"Wed","start":"09:00","end":"10:30"},{"day":"Fri","start":"09:00","end":"10:30"}]""",
                IsActive = true
            });
        }

        if (!await db.WebsiteSettings.AnyAsync())
        {
            db.WebsiteSettings.Add(new WebsiteSettings { Id = 1, SatisfactionPercent = null });
        }

        await db.SaveChangesAsync();
    }

    private static async Task EnsureOwnerAndCenterAsync(ApplicationDbContext db)
    {
        if (!await db.LearningCenters.AnyAsync())
            await SeedFreshDataAsync(db);

        if (!await db.WebsiteSettings.AnyAsync())
        {
            db.WebsiteSettings.Add(new WebsiteSettings { Id = 1 });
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
