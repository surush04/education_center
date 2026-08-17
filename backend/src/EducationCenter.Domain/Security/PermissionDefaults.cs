using EducationCenter.Domain.Enums;

namespace EducationCenter.Domain.Security;

public static class PermissionDefaults
{
    public static readonly IReadOnlyList<string> CenterAdmin =
    [
        PermissionKeys.DashboardView,
        PermissionKeys.StudentsView, PermissionKeys.StudentsCreate, PermissionKeys.StudentsEdit, PermissionKeys.StudentsDelete,
        PermissionKeys.TeachersView, PermissionKeys.TeachersCreate, PermissionKeys.TeachersEdit, PermissionKeys.TeachersDelete, PermissionKeys.TeachersPermissions,
        PermissionKeys.CoursesView, PermissionKeys.CoursesCreate, PermissionKeys.CoursesEdit, PermissionKeys.CoursesDelete, PermissionKeys.CoursesArchive,
        PermissionKeys.LeadsView, PermissionKeys.LeadsCreate, PermissionKeys.LeadsEdit, PermissionKeys.LeadsDelete,
        PermissionKeys.FinanceView, PermissionKeys.FinanceCreate, PermissionKeys.FinanceEdit, PermissionKeys.FinanceDelete,
        PermissionKeys.CalendarView, PermissionKeys.CalendarEdit, PermissionKeys.CalendarDelete,
        PermissionKeys.RolesManage,
        PermissionKeys.AttendanceView, PermissionKeys.AttendanceEdit,
        PermissionKeys.JournalView, PermissionKeys.JournalEdit, PermissionKeys.JournalPayments
    ];

    public static readonly IReadOnlyList<string> Teacher =
    [
        PermissionKeys.AttendanceView, PermissionKeys.AttendanceEdit,
        PermissionKeys.JournalView,
        PermissionKeys.StudentsView, PermissionKeys.StudentsCreate
    ];

    public static IReadOnlyList<string> ForRole(UserRole role) => role switch
    {
        UserRole.Owner => PermissionKeys.All,
        UserRole.CenterAdmin => CenterAdmin,
        UserRole.Teacher => Teacher,
        _ => []
    };

    public static readonly IReadOnlyList<string> AssignableToCenterAdmin = CenterAdmin
        .Concat([
            PermissionKeys.CentersView, PermissionKeys.CentersCreate, PermissionKeys.CentersEdit, PermissionKeys.CentersDelete,
            PermissionKeys.AdminsView, PermissionKeys.AdminsCreate, PermissionKeys.AdminsEdit, PermissionKeys.AdminsDelete, PermissionKeys.AdminsPermissions
        ]).Distinct().ToList();

    public static readonly IReadOnlyList<string> AssignableToTeacher =
    [
        PermissionKeys.AttendanceView, PermissionKeys.AttendanceEdit,
        PermissionKeys.JournalView, PermissionKeys.JournalEdit, PermissionKeys.JournalPayments,
        PermissionKeys.StudentsView, PermissionKeys.StudentsCreate, PermissionKeys.StudentsEdit,
        PermissionKeys.CoursesView, PermissionKeys.LeadsView, PermissionKeys.LeadsEdit,
        PermissionKeys.FinanceView, PermissionKeys.FinanceCreate,
        PermissionKeys.CalendarView
    ];

    public static IReadOnlyList<string> AssignableForRole(UserRole role) => role switch
    {
        UserRole.CenterAdmin => AssignableToCenterAdmin,
        UserRole.Teacher => AssignableToTeacher,
        _ => []
    };
}
