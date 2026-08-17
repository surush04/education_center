# Education Center CRM — Finance Module

Monthly payment tracking for an education center (маркази омузиши).

## Stack

- **Backend:** ASP.NET Core 10, EF Core, SQLite
- **Frontend:** Angular (standalone components, reactive forms)

## Run Backend

```powershell
cd backend/src/EducationCenter.API
dotnet run --launch-profile http
```

API: `http://localhost:5080`  
Swagger: `http://localhost:5080/swagger`

## Run Frontend

```powershell
cd frontend/education-center
npm start
```

App: `http://localhost:4200`

## Finance Features

- `PaymentPeriod` and `PaymentTransaction` entities
- Auto-generated monthly payment periods from enrollment dates
- Payment statuses: Paid, Partially Paid, Unpaid, Overdue
- Multiple transactions per month (never overwritten)
- Overpayment tracked via `OverpaidAmount`
- Audit log for payment changes
- Payment journal (attendance-style grid with clickable cells)
- Finance dashboard, debts, transactions, reports
- Student profile finance tab

## API Endpoints

```
GET    /api/finance/payment-periods
GET    /api/finance/payment-periods/{id}
POST   /api/finance/payment-periods
PUT    /api/finance/payment-periods/{id}
POST   /api/finance/payment-transactions
GET    /api/finance/payment-transactions
GET    /api/finance/payment-journal
GET    /api/finance/student/{studentId}
GET    /api/finance/student/{studentId}/history
GET    /api/finance/debts
GET    /api/finance/reports
GET    /api/finance/dashboard
POST   /api/finance/enrollments/{enrollmentId}/generate-periods
```

## Demo Data

On first run, the system seeds:

- 3 students (Ali, Behruz, Farid)
- English Book 1 and IELTS courses
- Sample enrollments and payment periods Aug 2026 – Jan 2027
- Sample payments for Ali (Aug paid) and Behruz (Sep partial)

## Project Structure

```
backend/
  src/EducationCenter.Domain/       # Entities
  src/EducationCenter.Application/  # DTOs, FinanceService
  src/EducationCenter.Infrastructure/
  src/EducationCenter.API/          # Controllers

frontend/education-center/src/app/
  core/models/finance.models.ts
  core/services/finance.service.ts
  features/finance/
    finance-dashboard/
    payment-journal/
    payment-dialog/
    transactions/
    debts/
    reports/
  features/students/student-profile/
  features/dashboard/
```
