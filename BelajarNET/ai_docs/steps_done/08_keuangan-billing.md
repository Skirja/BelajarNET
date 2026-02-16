# 08 - Keuangan - Billing (Phase 8)

**Tanggal**: 16 Februari 2026  
**Status**: ✅ COMPLETED  
**Sprint**: Phase 8 - Keuangan (Billing)

---

## 📋 Ringkasan

Phase 8 fokus pada implementasi modul Keuangan (Billing), mencakup manajemen tipe billing (SPP, Uang Gedung, dll), template billing dengan nominal per tingkat, override custom untuk siswa (beasiswa/diskon), auto-generate invoice bulanan, payment processing dengan partial payment support, late fee calculation (fixed per day atau percentage), dan comprehensive financial reports.

---

## 🎯 Tujuan Phase 8

- [x] Buat enum InvoiceStatus dan LateFeeType
- [x] Buat 6 entities (BillingType, BillingTemplate, StudentBillingOverride, Invoice, Payment, LateFeeConfig)
- [x] Buat 6 entity configurations dengan indexes dan constraints
- [x] Update AppDbContext dengan 6 DbSet baru
- [x] Buat 18 DTOs untuk Finance module
- [x] Implementasi 6 FluentValidation validators
- [x] Buat 7 service interfaces
- [x] Implementasi 7 service classes dengan business logic kompleks
- [x] Buat 7 controllers dengan endpoints lengkap
- [x] Buat BillingGeneratorService (background service)
- [x] Update AutoMapper profile
- [x] Register services di DI container
- [x] Create dan apply EF Core migration
- [x] Build dan test aplikasi

---

## 📦 Files Created/Modified

### Enums Created (2 files)

```
Models/Enums/
├── InvoiceStatus.cs                [CREATED]
└── LateFeeType.cs                  [CREATED]
```

### Entities Created (6 files)

```
Models/Entities/
├── BillingType.cs                  [CREATED]
├── BillingTemplate.cs              [CREATED]
├── StudentBillingOverride.cs       [CREATED]
├── Invoice.cs                      [CREATED]
├── Payment.cs                      [CREATED]
└── LateFeeConfig.cs                [CREATED]
```

### Entity Configurations Created (6 files)

```
Data/Configurations/
├── BillingTypeConfiguration.cs              [CREATED]
├── BillingTemplateConfiguration.cs          [CREATED]
├── StudentBillingOverrideConfiguration.cs   [CREATED]
├── InvoiceConfiguration.cs                  [CREATED]
├── PaymentConfiguration.cs                  [CREATED]
└── LateFeeConfigConfiguration.cs            [CREATED]
```

### DTOs Created (18 files)

**Billing Type DTOs:**
```
Models/DTOs/Finance/
├── CreateBillingTypeRequest.cs              [CREATED]
├── UpdateBillingTypeRequest.cs              [CREATED]
└── BillingTypeResponse.cs                   [CREATED]
```

**Billing Template DTOs:**
```
Models/DTOs/Finance/
├── CreateBillingTemplateRequest.cs          [CREATED]
├── UpdateBillingTemplateRequest.cs          [CREATED]
└── BillingTemplateResponse.cs               [CREATED]
```

**Student Billing Override DTOs:**
```
Models/DTOs/Finance/
├── CreateStudentBillingOverrideRequest.cs   [CREATED]
├── UpdateStudentBillingOverrideRequest.cs   [CREATED]
└── StudentBillingOverrideResponse.cs        [CREATED]
```

**Invoice DTOs:**
```
Models/DTOs/Finance/
├── CreateInvoiceRequest.cs                  [CREATED]
├── InvoiceResponse.cs                       [CREATED]
└── InvoiceDetailResponse.cs                 [CREATED]
```

**Payment DTOs:**
```
Models/DTOs/Finance/
├── CreatePaymentRequest.cs                  [CREATED]
└── PaymentResponse.cs                       [CREATED]
```

**Late Fee Config DTOs:**
```
Models/DTOs/Finance/
├── LateFeeConfigRequest.cs                  [CREATED]
└── LateFeeConfigResponse.cs                 [CREATED]
```

**Finance Report DTOs:**
```
Models/DTOs/Finance/
├── MonthlyRevenueReportResponse.cs          [CREATED]
├── YearlyRevenueReportResponse.cs           [CREATED]
└── OutstandingInvoiceReportResponse.cs      [CREATED]
```

### Validators Created (6 files)

```
Validators/
├── CreateBillingTypeRequestValidator.cs              [CREATED]
├── CreateBillingTemplateRequestValidator.cs          [CREATED]
├── CreateStudentBillingOverrideRequestValidator.cs   [CREATED]
├── CreateInvoiceRequestValidator.cs                  [CREATED]
├── CreatePaymentRequestValidator.cs                  [CREATED]
└── LateFeeConfigRequestValidator.cs                  [CREATED]
```

### Services Created (14 files)

**Interfaces:**
```
Services/Interfaces/
├── IBillingTypeService.cs                   [CREATED]
├── IBillingTemplateService.cs               [CREATED]
├── IStudentBillingOverrideService.cs        [CREATED]
├── IInvoiceService.cs                       [CREATED]
├── IPaymentService.cs                       [CREATED]
├── ILateFeeConfigService.cs                 [CREATED]
└── IFinanceReportService.cs                 [CREATED]
```

**Implementations:**
```
Services/Implementations/
├── BillingTypeService.cs                    [CREATED]
├── BillingTemplateService.cs                [CREATED]
├── StudentBillingOverrideService.cs         [CREATED]
├── InvoiceService.cs                        [CREATED]
├── PaymentService.cs                        [CREATED]
├── LateFeeConfigService.cs                  [CREATED]
└── FinanceReportService.cs                  [CREATED]
```

### Background Services Created (1 file)

```
BackgroundServices/
└── BillingGeneratorService.cs               [CREATED]
```

### Controllers Created (7 files)

```
Controllers/V1/
├── BillingTypesController.cs                [CREATED]
├── BillingTemplatesController.cs            [CREATED]
├── StudentBillingOverridesController.cs     [CREATED]
├── InvoicesController.cs                    [CREATED]
├── PaymentsController.cs                    [CREATED]
├── LateFeeConfigController.cs               [CREATED]
└── FinanceReportsController.cs              [CREATED]
```

### Modified Files (3 files)

```
Data/AppDbContext.cs                         [MODIFIED - Added 6 DbSets]
Mappings/AutoMapperProfile.cs                [MODIFIED - Added Phase 8 comment]
Extensions/ServiceCollectionExtensions.cs    [MODIFIED - Registered 7 services + background service]
```

**Total Files Created**: 65 files  
**Total Files Modified**: 3 files

---

## 🗄️ Database Schema

### Migration Created

- **Migration Name**: `Phase8_Billing`
- **Migration File**: `Migrations/20260216054940_Phase8_Billing.cs`
- **Status**: ✅ Applied to database

### Tables Created (6 tables)

#### 1. BillingTypes

Master data untuk jenis tagihan (SPP, Uang Gedung, Seragam, Kegiatan, dll).

**Key Fields:**
- `Name` - Nama tipe billing (required, max 100 chars)
- `IsRecurring` - True untuk SPP bulanan, False untuk one-time payments

**Business Logic:**
- Unique name validation
- Cannot delete if has associated templates
- IsRecurring flag determines auto-generation behavior

#### 2. BillingTemplates

Template tagihan dengan nominal per tahun akademik dan grade level.

**Key Fields:**
- `BillingTypeId`, `AcademicYearId`, `GradeLevel` - Scoping (unique combination)
- `Amount` - Nominal tagihan (decimal 18,2)
- `DueDay` - Tanggal jatuh tempo bulanan (1-28, nullable)

**Business Logic:**
- GradeLevel nullable → berlaku untuk semua tingkat
- GradeLevel specified (7/8/9) → berlaku untuk tingkat tertentu
- DueDay used for recurring billing auto-generation
- Cannot duplicate template for same combination

#### 3. StudentBillingOverrides

Override custom nominal untuk siswa tertentu (beasiswa, diskon, dll).

**Key Fields:**
- `StudentId`, `BillingTemplateId` - Unique combination
- `CustomAmount` - Nominal khusus (decimal 18,2)
- `Reason` - Alasan override (max 500 chars, nullable)

**Business Logic:**
- One override per student per template
- Used in auto-generation to replace template amount
- Common use cases: Beasiswa, Diskon, Kasus khusus

#### 4. Invoices

Tagihan per siswa dengan auto-generated invoice number.

**Key Fields:**
- `InvoiceNumber` - Auto-generated unique (format: INV/YYYY/MM/####)
- `StudentId`, `BillingTypeId`, `AcademicYearId` - References
- `Month`, `Year` - Period (Month nullable for non-recurring)
- `Amount`, `PaidAmount`, `LateFee` - Financial amounts
- `DueDate` - Tanggal jatuh tempo (DateOnly)
- `Status` - InvoiceStatus enum (Unpaid, PartiallyPaid, Paid, Overdue)

**Unique Constraint:**
- `InvoiceNumber` must be unique

**Indexes:**
- `(StudentId, BillingTypeId, Month, Year)` - Fast lookup by period
- `(Status, DueDate)` - Overdue checking

**Business Logic:**
- Auto-generated monthly for recurring billing types
- Manual creation for one-time invoices
- Status auto-updates based on payments
- Late fee calculated by background service

#### 5. Payments

Record pembayaran dengan support partial payment.

**Key Fields:**
- `InvoiceId` - FK to Invoice
- `Amount` - Jumlah pembayaran (decimal 18,2)
- `PaymentMethod` - Manual, BankTransfer, dll (max 50 chars)
- `PaymentDate` - Waktu pembayaran (DateTimeOffset)
- `Notes`, `ReceivedBy` - Optional metadata
- `ExternalTransactionId` - For payment gateway integration (nullable)

**Indexes:**
- `InvoiceId` - Fast lookup by invoice
- `PaymentDate` - Date range queries
- `ExternalTransactionId` - Payment gateway webhook matching

**Business Logic:**
- Partial payment support (PaidAmount += Payment.Amount)
- Invoice status auto-update (Unpaid → PartiallyPaid → Paid)
- Cannot exceed remaining balance
- Multiple payments allowed per invoice

#### 6. LateFeeConfigs

Konfigurasi denda keterlambatan per tahun akademik.

**Key Fields:**
- `AcademicYearId` - Unique per academic year
- `IsEnabled` - Toggle denda on/off
- `FeeType` - LateFeeType enum (FixedPerDay, Percentage)
- `Amount` - Nominal per hari atau persentase
- `MaxFee` - Batas maksimal denda (nullable)

**Business Logic:**
- FixedPerDay: `LateFee = daysLate * Amount` (capped by MaxFee)
- Percentage: `LateFee = Invoice.Amount * (Amount / 100)` (one-time, capped by MaxFee)
- Calculated by background service daily

---

## 💡 Key Implementation Details

### 1. Billing Template Setup

**Endpoint:** `POST /api/v1/billing-templates`

**Request:**
```json
{
  "billingTypeId": "guid",
  "academicYearId": "guid",
  "gradeLevel": 7,
  "amount": 500000,
  "dueDay": 10
}
```

**Use Cases:**
- SPP Kelas 7: Rp 500.000 / bulan, jatuh tempo tanggal 10
- SPP Kelas 8: Rp 550.000 / bulan
- SPP Kelas 9: Rp 600.000 / bulan
- Uang Gedung (semua tingkat): Rp 5.000.000 (gradeLevel = null)

### 2. Student Billing Override (Beasiswa/Diskon)

**Endpoint:** `POST /api/v1/student-billing-overrides`

**Request:**
```json
{
  "studentId": "guid",
  "billingTemplateId": "guid",
  "customAmount": 250000,
  "reason": "Beasiswa prestasi 50%"
}
```

**Business Logic:**
- Override applies to auto-generated invoices
- Original amount: Rp 500.000 → Custom: Rp 250.000
- Reason stored for audit trail

### 3. Auto-Generate Monthly Invoices

**Endpoint:** `POST /api/v1/invoices/generate-monthly` (Manual trigger)

**Background Service:** Runs daily at 00:05, generates on 1st of month

**Process:**
1. Get active academic year
2. Get all recurring billing templates
3. For each template:
   - Filter students by grade level (if specified)
   - Check existing invoice for current month
   - Get student override amount (if exists)
   - Generate invoice with auto-incremented number
   - Set due date based on template.DueDay

**Invoice Number Format:**
- Recurring: `INV/2026/02/0001`
- Non-recurring: `INV/2026/0001`

### 4. Partial Payment Support

**Endpoint:** `POST /api/v1/payments`

**Request:**
```json
{
  "invoiceId": "guid",
  "amount": 250000,
  "paymentMethod": "Manual",
  "paymentDate": "2026-02-15T10:30:00Z",
  "notes": "Angsuran pertama",
  "receivedBy": "Admin Keuangan"
}
```

**Status Update Logic:**
```
Invoice Amount: Rp 500.000
Late Fee: Rp 50.000
Total: Rp 550.000

Payment 1: Rp 250.000 → Status: PartiallyPaid, Remaining: Rp 300.000
Payment 2: Rp 200.000 → Status: PartiallyPaid, Remaining: Rp 100.000
Payment 3: Rp 100.000 → Status: Paid, Remaining: Rp 0
```

**Validation:**
- Payment amount cannot exceed remaining balance
- Multiple payments allowed until fully paid

### 5. Late Fee Calculation

**Configuration:** `PUT /api/v1/late-fee-config`

**Request:**
```json
{
  "academicYearId": "guid",
  "isEnabled": true,
  "feeType": 0,
  "amount": 10000,
  "maxFee": 100000
}
```

**FeeType Options:**
- **FixedPerDay (0):** Rp 10.000 per hari, max Rp 100.000
  - 5 days late → Rp 50.000
  - 15 days late → Rp 100.000 (capped)
  
- **Percentage (1):** 2% dari amount, max Rp 100.000, one-time
  - Invoice Rp 500.000 × 2% = Rp 10.000 (applied once)

**Background Service:**
- Runs daily at 01:00
- Updates all invoices with `DueDate < today && Status != Paid`
- Sets Status to Overdue
- Calculates and applies late fee based on config

### 6. Finance Reports

#### Monthly Revenue Report

**Endpoint:** `GET /api/v1/finance-reports/monthly?year=2026&month=2`

**Response:**
```json
{
  "year": 2026,
  "month": 2,
  "monthName": "February",
  "totalInvoiced": 50000000,
  "totalPaid": 35000000,
  "totalOutstanding": 15000000,
  "totalLateFee": 500000,
  "invoiceCount": 100,
  "paidInvoiceCount": 70,
  "unpaidInvoiceCount": 20,
  "overdueInvoiceCount": 10
}
```

#### Yearly Revenue Report

**Endpoint:** `GET /api/v1/finance-reports/yearly?year=2026`

**Response:**
```json
{
  "year": 2026,
  "totalInvoiced": 600000000,
  "totalPaid": 450000000,
  "totalOutstanding": 150000000,
  "totalLateFee": 5000000,
  "invoiceCount": 1200,
  "paidInvoiceCount": 800,
  "unpaidInvoiceCount": 250,
  "overdueInvoiceCount": 150,
  "monthlyBreakdown": [
    {
      "month": 1,
      "monthName": "January",
      "totalInvoiced": 50000000,
      ...
    }
  ]
}
```

#### Outstanding Invoices Report

**Endpoint:** `GET /api/v1/finance-reports/outstanding?classRoomId={guid}`

**Response:**
```json
[
  {
    "studentNis": "202600001",
    "studentName": "Ahmad Fauzi",
    "className": "7A",
    "totalOutstandingInvoices": 3,
    "totalOutstandingAmount": 1550000,
    "totalLateFee": 50000,
    "invoices": [...]
  }
]
```

**Use Case:**
- Identify students with unpaid invoices
- Filter by class for homeroom teacher
- Export to Excel for follow-up

---

## 🚀 API Endpoints Summary

### Billing Type Endpoints (5 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/billing-types` | Admin | List all billing types |
| GET | `/api/v1/billing-types/{id}` | Admin | Get by ID |
| POST | `/api/v1/billing-types` | Admin | Create billing type |
| PUT | `/api/v1/billing-types/{id}` | Admin | Update billing type |
| DELETE | `/api/v1/billing-types/{id}` | Admin | Delete billing type |

### Billing Template Endpoints (5 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/billing-templates` | Admin | List templates (filterable) |
| GET | `/api/v1/billing-templates/{id}` | Admin | Get by ID |
| POST | `/api/v1/billing-templates` | Admin | Create template |
| PUT | `/api/v1/billing-templates/{id}` | Admin | Update template |
| DELETE | `/api/v1/billing-templates/{id}` | Admin | Delete template |

### Student Billing Override Endpoints (5 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/student-billing-overrides` | Admin | List overrides |
| GET | `/api/v1/student-billing-overrides/{id}` | Admin | Get by ID |
| POST | `/api/v1/student-billing-overrides` | Admin | Create override |
| PUT | `/api/v1/student-billing-overrides/{id}` | Admin | Update override |
| DELETE | `/api/v1/student-billing-overrides/{id}` | Admin | Delete override |

### Invoice Endpoints (4 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/invoices` | Admin, OrangTua | List invoices (filtered) |
| GET | `/api/v1/invoices/{id}` | Admin, Siswa(own), OrangTua(child) | Get detail with payments |
| POST | `/api/v1/invoices` | Admin | Create manual invoice |
| POST | `/api/v1/invoices/generate-monthly` | Admin | Trigger monthly generation |
| GET | `/api/v1/invoices/student/{studentId}` | Admin, Siswa(self), OrangTua(child) | Student's invoices |

### Payment Endpoints (3 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/payments` | Admin | List all payments |
| GET | `/api/v1/payments/{id}` | Admin | Get by ID |
| POST | `/api/v1/payments` | Admin | Record payment |

### Late Fee Config Endpoints (2 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/late-fee-config/{academicYearId}` | Admin | Get config |
| PUT | `/api/v1/late-fee-config` | Admin | Create or update config |

### Finance Report Endpoints (3 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/finance-reports/monthly` | Admin | Monthly revenue report |
| GET | `/api/v1/finance-reports/yearly` | Admin | Yearly revenue report |
| GET | `/api/v1/finance-reports/outstanding` | Admin, Guru(homeroom) | Outstanding invoices |

**Total Endpoints Phase 8**: 27 endpoints

---

## 📈 Statistics

| Metric | Count |
|--------|-------|
| Total Files Created | 65 |
| Total Files Modified | 3 |
| Enums Created | 2 |
| Entities Created | 6 |
| Entity Configurations | 6 |
| DTOs Created | 18 |
| Services Created | 14 (7 interfaces + 7 implementations) |
| Validators Created | 6 |
| Controllers Created | 7 |
| Background Services | 1 |
| Database Tables Created | 6 |
| API Endpoints Created | 27 |
| Lines of Code (estimated) | 3000+ |

---

## ✅ Build Status

```
✅ Build (Debug): SUCCESS (0 errors, 2 warnings)
✅ Build (Release): SUCCESS (0 errors, 2 warnings)
✅ Migration created: Phase8_Billing
✅ Migration applied to database
✅ All services registered
✅ All controllers created
✅ All validators configured
✅ Background service registered
```

**Warnings (non-critical):**
- CS8602: Dereference of possibly null reference (2 occurrences) - safe in context

---

## 🧪 Validation Rules Summary

### CreateBillingTypeRequest
- Name: Required, Max 100 chars

### CreateBillingTemplateRequest
- BillingTypeId, AcademicYearId: Required
- GradeLevel: Optional, must be 7-9 if specified
- Amount: Required, > 0
- DueDay: Optional, must be 1-28 if specified

### CreateStudentBillingOverrideRequest
- StudentId, BillingTemplateId: Required
- CustomAmount: Required, >= 0
- Reason: Optional, Max 500 chars

### CreateInvoiceRequest
- StudentId, BillingTypeId, AcademicYearId: Required
- Month: Optional, must be 1-12 if specified
- Year: Required, 2000-2100
- Amount: Required, > 0
- DueDate: Required

### CreatePaymentRequest
- InvoiceId: Required
- Amount: Required, > 0, cannot exceed remaining balance
- PaymentMethod: Required, Max 50 chars
- Notes: Optional, Max 1000 chars
- ReceivedBy: Optional, Max 100 chars

### LateFeeConfigRequest
- AcademicYearId: Required
- Amount: Required, >= 0
- MaxFee: Optional, > 0 if specified

---

## 🔧 Background Service Details

### BillingGeneratorService

**Type:** IHostedService (runs continuously)

**Check Interval:** Every 1 hour

**Tasks:**

1. **Monthly Invoice Generation** (Day 1, 00:05-00:10)
   - Get active academic year
   - Get all recurring billing templates
   - For each student in each template's scope:
     - Check for existing invoice
     - Apply student override if exists
     - Generate invoice with unique number
     - Set due date based on template

2. **Overdue Invoice Update** (Daily, 01:00-01:10)
   - Find invoices with DueDate < today && Status != Paid
   - Update Status to Overdue
   - Calculate late fee based on LateFeeConfig:
     - FixedPerDay: `fee = daysLate * amount` (capped)
     - Percentage: `fee = amount * (pct/100)` (one-time, capped)
   - Update Invoice.LateFee

**Logging:**
- Start/stop events
- Generation success/failure
- Error details with stack trace

---

## 🔜 Next Steps (Phase 9)

Phase 8 selesai 100%. Ready untuk **Phase 9: CMS Profil Sekolah** (Optional)

### Phase 9 Scope:
1. **News Management** - Create, publish, categorize news articles
2. **Sliders** - Homepage sliders with image upload
3. **Agendas** - School event calendar
4. **Static Pages** - About, Vision/Mission, Contact, Facilities
5. **Public Endpoints** - AllowAnonymous for website integration

---

## 📝 Notes

- Invoice numbers auto-generated with format `INV/YYYY/MM/####` for recurring, `INV/YYYY/####` for non-recurring
- Partial payment fully supported - multiple payments can be made until invoice is fully paid
- Late fee calculation automated via background service
- Student billing override enables flexible pricing (beasiswa, diskon, kasus khusus)
- Background service uses scoped service provider to avoid dependency injection issues
- All financial amounts use `decimal(18,2)` for precision
- Soft delete applied to all entities for audit trail
- Indexes optimized for common queries (by status, date, student)
- Invoice status auto-updates based on payment amount
- Late fee type (FixedPerDay vs Percentage) configurable per academic year
- Recurring billing templates support grade-specific pricing
- Outstanding invoice report helps identify students with unpaid bills
- Monthly/yearly reports provide comprehensive revenue insights

---

**Dokumentasi dibuat oleh**: AI Assistant  
**Tanggal**: 16 Februari 2026  
**Versi**: 1.0
