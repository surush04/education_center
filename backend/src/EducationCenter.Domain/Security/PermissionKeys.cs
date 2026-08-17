namespace EducationCenter.Domain.Security;

public static class PermissionKeys
{
    public const string DashboardView = "dashboard.view";

    public const string StudentsView = "students.view";
    public const string StudentsCreate = "students.create";
    public const string StudentsEdit = "students.edit";
    public const string StudentsDelete = "students.delete";

    public const string TeachersView = "teachers.view";
    public const string TeachersCreate = "teachers.create";
    public const string TeachersEdit = "teachers.edit";
    public const string TeachersDelete = "teachers.delete";
    public const string TeachersPermissions = "teachers.permissions";

    public const string CoursesView = "courses.view";
    public const string CoursesCreate = "courses.create";
    public const string CoursesEdit = "courses.edit";
    public const string CoursesDelete = "courses.delete";
    public const string CoursesArchive = "courses.archive";

    public const string LeadsView = "leads.view";
    public const string LeadsCreate = "leads.create";
    public const string LeadsEdit = "leads.edit";
    public const string LeadsDelete = "leads.delete";

    public const string FinanceView = "finance.view";
    public const string FinanceCreate = "finance.create";
    public const string FinanceEdit = "finance.edit";
    public const string FinanceDelete = "finance.delete";

    public const string CalendarView = "calendar.view";
    public const string CalendarEdit = "calendar.edit";
    public const string CalendarDelete = "calendar.delete";

    public const string CentersView = "centers.view";
    public const string CentersCreate = "centers.create";
    public const string CentersEdit = "centers.edit";
    public const string CentersDelete = "centers.delete";

    public const string AdminsView = "admins.view";
    public const string AdminsCreate = "admins.create";
    public const string AdminsEdit = "admins.edit";
    public const string AdminsDelete = "admins.delete";
    public const string AdminsPermissions = "admins.permissions";

    public const string RolesManage = "roles.manage";

    public const string AttendanceView = "attendance.view";
    public const string AttendanceEdit = "attendance.edit";

    public const string JournalView = "journal.view";
    public const string JournalEdit = "journal.edit";
    public const string JournalPayments = "journal.payments";

    public static readonly IReadOnlyList<string> All =
    [
        DashboardView,
        StudentsView, StudentsCreate, StudentsEdit, StudentsDelete,
        TeachersView, TeachersCreate, TeachersEdit, TeachersDelete, TeachersPermissions,
        CoursesView, CoursesCreate, CoursesEdit, CoursesDelete, CoursesArchive,
        LeadsView, LeadsCreate, LeadsEdit, LeadsDelete,
        FinanceView, FinanceCreate, FinanceEdit, FinanceDelete,
        CalendarView, CalendarEdit, CalendarDelete,
        CentersView, CentersCreate, CentersEdit, CentersDelete,
        AdminsView, AdminsCreate, AdminsEdit, AdminsDelete, AdminsPermissions,
        RolesManage,
        AttendanceView, AttendanceEdit,
        JournalView, JournalEdit, JournalPayments
    ];
}
