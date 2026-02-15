# SPEC.md — Smart School System (SMP) — Full Implementation Plan

**Platform:** ASP.NET Core Web API (.NET 10.0)
**Database:** MySQL/MariaDB (via Pomelo.EntityFrameworkCore.MySql)
**Jenjang:** SMP (Kelas 7, 8, 9) — Single School, Single Tenant
**Architecture:** Controller-based REST API, Layered (Controller → Service → Repository/DbContext)

---

## Table of Contents

1. [Tech Stack & NuGet Packages](#1-tech-stack--nuget-packages)
2. [Project Structure](#2-project-structure)
3. [Cross-Cutting Concerns](#3-cross-cutting-concerns)
4. [Database Schema (Entities)](#4-database-schema-entities)
5. [Module 1: Authentication & Authorization](#5-module-1-authentication--authorization)
6. [Module 2: Master Data Akademik](#6-module-2-master-data-akademik)
7. [Module 3: PPDB & Kesiswaan](#7-module-3-ppdb--kesiswaan)
8. [Module 4: KBM — Absensi](#8-module-4-kbm--absensi)
9. [Module 5: KBM — E-Learning & CBT](#9-module-5-kbm--e-learning--cbt)
10. [Module 6: Penilaian & Raport](#10-module-6-penilaian--raport)
11. [Module 7: Keuangan (Billing)](#11-module-7-keuangan-billing)
12. [Module 8: CMS Profil Sekolah](#12-module-8-cms-profil-sekolah)
13. [Module 9: Security](#13-module-9-security)
14. [Phased Implementation Plan](#14-phased-implementation-plan)
15. [Seed Data](#15-seed-data)

---

## 1. Tech Stack & NuGet Packages

| Category | Package | Purpose |
|---|---|---|
| ORM | `Pomelo.EntityFrameworkCore.MySql` | EF Core provider for MySQL/MariaDB |
| Identity | `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | User/role management, password hashing |
| JWT | `Microsoft.AspNetCore.Authentication.JwtBearer` | JWT Bearer token authentication |
| Validation | `FluentValidation.AspNetCore` | Request DTO validation |
| Mapping | `AutoMapper.Extensions.Microsoft.DependencyInjection` | DTO ↔ Entity mapping |
| API Versioning | `Asp.Versioning.Mvc` + `Asp.Versioning.Mvc.ApiExplorer` | URL path versioning `/api/v1/...` |
| Logging | `Serilog.AspNetCore` + `Serilog.Sinks.Console` + `Serilog.Sinks.File` | Structured logging |
| OpenAPI | `Microsoft.AspNetCore.OpenApi` (already installed) | Swagger/OpenAPI docs |
| Health Check | `AspNetCore.HealthChecks.MySql` | DB health check |
| Excel Export | `ClosedXML` | Export data to .xlsx |
| HTML Sanitizer | `HtmlSanitizer` | Anti-XSS for rich text input |
| Testing | `xUnit` + `Moq` + `Microsoft.AspNetCore.Mvc.Testing` + `FluentAssertions` | Unit + Integration tests |

---

## 2. Project Structure

```
BelajarNET/
├── Controllers/
│   └── V1/                          # Versioned controllers
│       ├── AuthController.cs
│       ├── UsersController.cs
│       ├── AcademicYearsController.cs
│       ├── SemestersController.cs
│       ├── CurriculaController.cs
│       ├── ClassRoomsController.cs
│       ├── SubjectsController.cs
│       ├── TeachersController.cs
│       ├── StudentsController.cs
│       ├── SchedulesController.cs
│       ├── PpdbController.cs
│       ├── ExtracurricularsController.cs
│       ├── AttendanceController.cs
│       ├── TeacherAttendanceController.cs
│       ├── LearningMaterialsController.cs
│       ├── QuestionBankController.cs
│       ├── ExamsController.cs
│       ├── ExamSessionsController.cs
│       ├── ForumController.cs
│       ├── GradesController.cs
│       ├── GradeComponentsController.cs
│       ├── ReportCardsController.cs
│       ├── BillingController.cs
│       ├── PaymentsController.cs
│       ├── NewsController.cs
│       ├── SlidersController.cs
│       ├── AgendasController.cs
│       ├── PagesController.cs
│       ├── PromotionsController.cs
│       ├── ExportController.cs
│       └── HealthController.cs
├── Services/
│   ├── Interfaces/                  # Service interfaces
│   └── Implementations/            # Service implementations
├── Models/
│   ├── Entities/                    # EF Core entity classes
│   ├── DTOs/
│   │   ├── Auth/                   # Login, token DTOs
│   │   ├── Academic/               # AcademicYear, Curriculum, etc.
│   │   ├── Student/                # Student, PPDB DTOs
│   │   ├── Teacher/                # Teacher DTOs
│   │   ├── Schedule/               # Schedule DTOs
│   │   ├── Attendance/             # Attendance DTOs
│   │   ├── Elearning/              # Material, Exam, Forum DTOs
│   │   ├── Grading/                # Grade, ReportCard DTOs
│   │   ├── Finance/                # Billing, Payment DTOs
│   │   ├── Cms/                    # News, Slider, Agenda DTOs
│   │   └── Common/                 # PagedResult, ApiResponse, etc.
│   └── Enums/
├── Data/
│   ├── AppDbContext.cs
│   ├── Configurations/             # IEntityTypeConfiguration<T> files
│   └── Migrations/
├── Middleware/
│   ├── GlobalExceptionMiddleware.cs
│   └── RequestLoggingMiddleware.cs
├── Filters/
│   └── ValidateModelFilter.cs
├── Extensions/
│   ├── ServiceCollectionExtensions.cs
│   ├── ApplicationBuilderExtensions.cs
│   └── ClaimsPrincipalExtensions.cs
├── Validators/                      # FluentValidation validators
├── Helpers/
│   ├── FileStorageHelper.cs
│   ├── NisGenerator.cs
│   └── PaginationHelper.cs
├── BackgroundServices/
│   └── BillingGeneratorService.cs
├── Mappings/
│   └── AutoMapperProfile.cs
├── Properties/
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
└── appsettings.Development.json

BelajarNET.Tests/                    # Test project (separate)
├── Unit/
│   ├── Services/
│   └── Validators/
├── Integration/
│   └── Controllers/
└── Helpers/
```

---

## 3. Cross-Cutting Concerns

### 3.1 Base Entity

Semua entity utama inherit dari `BaseEntity`:

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
```

- **Soft Delete:** Semua query default filter `IsDeleted == false` via EF Core Global Query Filter.
- **Audit Fields:** `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy` diisi otomatis via `SaveChangesAsync` override di `AppDbContext`.

### 3.2 Standard API Response

```csharp
public record ApiResponse<T>(bool Success, string Message, T? Data, List<string>? Errors = null);
```

### 3.3 Paginated Response

```csharp
public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
```

- Semua list endpoint mendukung query parameters: `?page=1&pageSize=10&search=&sortBy=&sortOrder=asc`.
- Default `pageSize = 10`, max `pageSize = 100`.

### 3.4 Global Exception Handling

Middleware yang menangkap semua exception dan mengembalikan `ProblemDetails`:

| Exception Type | HTTP Status | Description |
|---|---|---|
| `NotFoundException` | 404 | Resource not found |
| `ConflictException` | 409 | Duplicate / conflict |
| `BadRequestException` | 400 | Business rule violation |
| `ForbiddenException` | 403 | Access denied |
| `UnauthorizedException` | 401 | Invalid credentials |
| `ValidationException` | 422 | FluentValidation errors |
| `Exception` (generic) | 500 | Unhandled server error |

### 3.5 CORS

Configured via `appsettings.json`:

```json
{
  "Cors": {
    "AllowedOrigins": ["http://localhost:3000", "https://school.example.com"]
  }
}
```

### 3.6 Rate Limiting

Rate limiting diterapkan pada endpoint publik:
- `POST /api/v1/auth/login` — 10 requests/menit per IP
- `POST /api/v1/ppdb/register` — 5 requests/menit per IP
- Public CMS endpoints — 60 requests/menit per IP

### 3.7 File Storage

- Base path: `wwwroot/uploads/`
- Sub-folders: `ppdb-documents/`, `teacher-attendance/`, `exam-images/`, `learning-materials/`, `cms/news/`, `cms/sliders/`
- Max file size: 10 MB (konfigurabel)
- Allowed types per category (e.g., images: jpg/png/webp, documents: pdf/doc/docx)
- Filename di-rename ke `{Guid}_{original}` untuk menghindari collision

### 3.8 Logging (Serilog)

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft.AspNetCore": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      { "Name": "File", "Args": { "path": "logs/log-.txt", "rollingInterval": "Day" } }
    ]
  }
}
```

### 3.9 Health Check

Endpoint: `GET /health`
- Cek koneksi MySQL/MariaDB
- Return status `Healthy` / `Unhealthy`

---

## 4. Database Schema (Entities)

### 4.1 Identity & Auth

#### `ApplicationUser` (extends `IdentityUser<Guid>`)
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK (from IdentityUser) |
| FullName | `string` | Required |
| Role | `UserRole` (enum) | Admin, Guru, Siswa, OrangTua |
| IsActive | `bool` | Default true |
| RefreshToken | `string?` | Current refresh token |
| RefreshTokenExpiryTime | `DateTimeOffset?` | |
| CreatedAt | `DateTimeOffset` | |
| UpdatedAt | `DateTimeOffset?` | |

#### `TokenBlacklist`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Token | `string` | JTI (JWT ID) of revoked token |
| ExpiresAt | `DateTimeOffset` | Auto-cleanup setelah expired |
| RevokedAt | `DateTimeOffset` | |

#### Enum `UserRole`
```
Admin = 0, Guru = 1, Siswa = 2, OrangTua = 3
```

### 4.2 Akademik — Master Data

#### `AcademicYear`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Name | `string` | e.g. "2025/2026" |
| StartDate | `DateOnly` | |
| EndDate | `DateOnly` | |
| IsActive | `bool` | Hanya satu yang aktif |
| _Audit fields_ | | CreatedAt, CreatedBy, UpdatedAt, UpdatedBy, IsDeleted, DeletedAt |

#### `Semester`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| AcademicYearId | `Guid` | FK → AcademicYear |
| Type | `SemesterType` (enum) | Ganjil = 1, Genap = 2 |
| StartDate | `DateOnly` | |
| EndDate | `DateOnly` | |
| IsActive | `bool` | Hanya satu semester aktif di satu waktu |
| _Audit fields_ | | |

#### `Curriculum`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Name | `string` | e.g. "Kurikulum 2013", "Kurikulum Merdeka" |
| Description | `string?` | |
| IsActive | `bool` | Bisa lebih dari satu aktif |
| _Audit fields_ | | |

#### `ClassRoom`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Name | `string` | e.g. "7A", "8B", "9C" (format bebas) |
| GradeLevel | `int` | 7, 8, atau 9 |
| RoomLocation | `string?` | Lokasi/ruangan opsional |
| Capacity | `int` | Kapasitas maksimal siswa |
| AcademicYearId | `Guid` | FK → AcademicYear (kelas terikat tahun) |
| HomeroomTeacherId | `Guid?` | FK → Teacher (wali kelas, bisa null) |
| _Audit fields_ | | |

#### `Subject`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Code | `string` | Kode unik mapel, e.g. "MTK", "BIN" |
| Name | `string` | e.g. "Matematika" |
| CurriculumId | `Guid` | FK → Curriculum |
| Description | `string?` | |
| _Audit fields_ | | |

#### `ActiveDay`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| AcademicYearId | `Guid` | FK → AcademicYear |
| DayOfWeek | `DayOfWeek` | Monday=1 ... Saturday=6 |
| IsActive | `bool` | |

### 4.3 Guru (Teacher)

#### `Teacher`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| UserId | `Guid` | FK → ApplicationUser (1:1) |
| Nip | `string?` | NIP (bisa kosong untuk honorer) |
| Nuptk | `string?` | |
| FullName | `string` | |
| Gender | `Gender` (enum) | LakiLaki, Perempuan |
| PlaceOfBirth | `string?` | |
| DateOfBirth | `DateOnly?` | |
| Address | `string?` | |
| Phone | `string?` | |
| Email | `string?` | |
| LastEducation | `string?` | Pendidikan terakhir |
| EmploymentStatus | `string?` | PNS, Honorer, Kontrak, dll |
| PhotoPath | `string?` | Path ke file foto |
| _Audit fields_ | | |

#### `TeacherSubject` (junction table — Many-to-Many)
| Column | Type | Notes |
|---|---|---|
| TeacherId | `Guid` | FK → Teacher (composite PK) |
| SubjectId | `Guid` | FK → Subject (composite PK) |

### 4.4 Siswa (Student)

#### `Student`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| UserId | `Guid` | FK → ApplicationUser (1:1) |
| Nis | `string` | Nomor Induk Siswa (generated) |
| Nisn | `string?` | Nomor Induk Siswa Nasional |
| FullName | `string` | |
| Gender | `Gender` (enum) | |
| PlaceOfBirth | `string?` | |
| DateOfBirth | `DateOnly?` | |
| Religion | `string?` | |
| Address | `string?` | |
| Phone | `string?` | |
| Email | `string?` | |
| FatherName | `string?` | |
| MotherName | `string?` | |
| ParentOccupation | `string?` | |
| ParentIncome | `string?` | |
| PreviousSchool | `string?` | Asal sekolah |
| PhotoPath | `string?` | |
| EnrollmentYear | `int` | Tahun masuk |
| Status | `StudentStatus` (enum) | Active, Inactive, Alumni, DroppedOut |
| _Audit fields_ | | |

#### Enum `StudentStatus`
```
Active = 0, Inactive = 1, Alumni = 2, DroppedOut = 3
```

#### `StudentClassRoom` (penempatan siswa per tahun)
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| StudentId | `Guid` | FK → Student |
| ClassRoomId | `Guid` | FK → ClassRoom |
| AcademicYearId | `Guid` | FK → AcademicYear |
| SemesterId | `Guid` | FK → Semester |

#### `ParentStudent` (junction — Many-to-Many)
| Column | Type | Notes |
|---|---|---|
| ParentUserId | `Guid` | FK → ApplicationUser (role=OrangTua) |
| StudentId | `Guid` | FK → Student |

### 4.5 Penjadwalan (Schedule)

#### `Schedule`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| AcademicYearId | `Guid` | FK → AcademicYear |
| SemesterId | `Guid` | FK → Semester |
| ClassRoomId | `Guid` | FK → ClassRoom |
| SubjectId | `Guid` | FK → Subject |
| TeacherId | `Guid` | FK → Teacher |
| DayOfWeek | `DayOfWeek` | |
| StartTime | `TimeOnly` | Jam mulai (free-form) |
| EndTime | `TimeOnly` | Jam selesai (free-form) |
| _Audit fields_ | | |

**Validasi Bentrok (Overlap Checking):**
Saat create/update jadwal, validasi bahwa:
1. **Guru tidak bentrok:** Guru yang sama tidak boleh mengajar di jam yang overlap pada hari yang sama.
2. **Kelas tidak bentrok:** Kelas yang sama tidak boleh punya jadwal overlap pada hari yang sama.
3. **Hari harus aktif:** `DayOfWeek` harus termasuk dalam `ActiveDay` untuk tahun akademik tersebut.

Overlap check formula (LINQ):
```
existing.DayOfWeek == new.DayOfWeek
&& existing.StartTime < new.EndTime
&& existing.EndTime > new.StartTime
```

### 4.6 PPDB

#### `PpdbRegistration`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| AcademicYearId | `Guid` | FK → AcademicYear |
| RegistrationNumber | `string` | Auto-generated unique reg number |
| FullName | `string` | |
| Gender | `Gender` | |
| PlaceOfBirth | `string` | |
| DateOfBirth | `DateOnly` | |
| Religion | `string?` | |
| Address | `string` | |
| Phone | `string?` | |
| ParentName | `string` | |
| ParentPhone | `string` | |
| PreviousSchool | `string?` | |
| Status | `PpdbStatus` (enum) | |
| RejectionReason | `string?` | |
| _Audit fields_ | | |

#### Enum `PpdbStatus`
```
Registered = 0, DocumentVerification = 1, Selection = 2,
Accepted = 3, Rejected = 4, ReRegistered = 5, Placed = 6
```

**Alur PPDB:**
1. `Registered` — Calon siswa submit form + upload dokumen
2. `DocumentVerification` — Admin verifikasi kelengkapan berkas
3. `Selection` — Proses seleksi (Admin update manual)
4. `Accepted` / `Rejected` — Hasil seleksi
5. `ReRegistered` — Daftar ulang (siswa confirm enrollment)
6. `Placed` — Admin tempatkan ke kelas, generate NIS, buat akun User + Student

#### `PpdbDocument`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| PpdbRegistrationId | `Guid` | FK → PpdbRegistration |
| DocumentType | `string` | e.g. "AktaKelahiran", "Ijazah", "Foto", "KartuKeluarga" |
| FilePath | `string` | Path ke file |
| FileName | `string` | Nama file original |
| _Audit fields_ | | |

#### `PpdbQuota`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| AcademicYearId | `Guid` | FK → AcademicYear |
| GradeLevel | `int` | 7, 8, atau 9 |
| QuotaPerGrade | `int` | Total kuota per tingkat |
| _Audit fields_ | | |

**NIS Generation (Preset-based):**
Admin memilih format dari preset yang tersedia:
- Preset 1: `{TahunMasuk}{Urutan:5}` → `202500001`
- Preset 2: `{TahunMasuk}{Tingkat}{Urutan:4}` → `20257001`
- Preset 3: `{Urutan:6}` → `000001` (sequential global)

Config disimpan di `AppSetting` table (key-value).

#### `AppSetting`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Key | `string` | Unique key, e.g. "NisPreset" |
| Value | `string` | Preset ID atau value |
| Description | `string?` | |

**Kuota Validation:**
- Cek kuota per tingkat (`PpdbQuota.QuotaPerGrade`) saat accept siswa
- Cek kapasitas per kelas (`ClassRoom.Capacity`) saat penempatan

### 4.7 Ekstrakurikuler

#### `Extracurricular`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Name | `string` | e.g. "Pramuka", "Basket" |
| Description | `string?` | |
| SupervisorTeacherId | `Guid?` | FK → Teacher (pembina) |
| AcademicYearId | `Guid` | FK → AcademicYear |
| _Audit fields_ | | |

#### `StudentExtracurricular` (junction + grading)
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| StudentId | `Guid` | FK → Student |
| ExtracurricularId | `Guid` | FK → Extracurricular |
| SemesterId | `Guid` | FK → Semester |
| Grade | `string?` | Predikat: "A", "B", "C", "D", "E" |
| Description | `string?` | Catatan narasi |

### 4.8 Absensi

#### `StudentAttendance`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| StudentId | `Guid` | FK → Student |
| ScheduleId | `Guid` | FK → Schedule (per mapel per pertemuan) |
| Date | `DateOnly` | Tanggal kehadiran |
| Status | `AttendanceStatus` (enum) | Hadir, Izin, Sakit, Alpha |
| Notes | `string?` | |
| _Audit fields_ | | |

#### Enum `AttendanceStatus`
```
Hadir = 0, Izin = 1, Sakit = 2, Alpha = 3
```

#### `TeacherAttendance`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| TeacherId | `Guid` | FK → Teacher |
| Date | `DateOnly` | |
| CheckInTime | `TimeOnly?` | |
| CheckOutTime | `TimeOnly?` | |
| Status | `AttendanceStatus` | |
| PhotoPath | `string?` | Path ke foto bukti kehadiran |
| Notes | `string?` | |
| _Audit fields_ | | |

### 4.9 E-Learning

#### `LearningMaterial`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| SubjectId | `Guid` | FK → Subject |
| TeacherId | `Guid` | FK → Teacher (uploader) |
| ClassRoomId | `Guid` | FK → ClassRoom |
| SemesterId | `Guid` | FK → Semester |
| Title | `string` | |
| Description | `string?` | Rich text content |
| MaterialType | `MaterialType` (enum) | File, Link |
| FilePath | `string?` | Path (jika file) |
| FileName | `string?` | Original filename |
| ExternalUrl | `string?` | URL (jika link/video) |
| _Audit fields_ | | |

### 4.10 CBT (Computer Based Test)

#### `QuestionBankItem`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| SubjectId | `Guid` | FK → Subject (shared per mapel) |
| CreatedByTeacherId | `Guid` | FK → Teacher |
| QuestionType | `QuestionType` (enum) | MultipleChoice, Essay |
| QuestionText | `string` | Rich text (sanitized) |
| QuestionImagePath | `string?` | Gambar soal (opsional) |
| OptionA | `string?` | |
| OptionB | `string?` | |
| OptionC | `string?` | |
| OptionD | `string?` | |
| OptionE | `string?` | |
| CorrectAnswer | `string?` | "A"/"B"/"C"/"D"/"E" (untuk PG) |
| Points | `decimal` | Bobot poin soal |
| _Audit fields_ | | |

#### `Exam`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| SubjectId | `Guid` | FK → Subject |
| TeacherId | `Guid` | FK → Teacher (pembuat ujian) |
| ClassRoomId | `Guid` | FK → ClassRoom |
| SemesterId | `Guid` | FK → Semester |
| Title | `string` | e.g. "UTS Matematika Kelas 7A" |
| ExamType | `ExamType` (enum) | UlanganHarian, PTS, PAS, Lainnya |
| DurationMinutes | `int` | Durasi ujian (menit) |
| StartTime | `DateTimeOffset` | Waktu mulai ujian |
| EndTime | `DateTimeOffset` | Waktu berakhir ujian |
| ShuffleQuestions | `bool` | Acak urutan soal |
| ShuffleOptions | `bool` | Acak urutan opsi jawaban |
| IsActive | `bool` | |
| _Audit fields_ | | |

#### `ExamQuestion` (soal yang dimasukkan ke ujian)
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| ExamId | `Guid` | FK → Exam |
| QuestionBankItemId | `Guid` | FK → QuestionBankItem |
| OrderIndex | `int` | Urutan soal |

#### `ExamSession` (sesi siswa mengerjakan ujian)
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| ExamId | `Guid` | FK → Exam |
| StudentId | `Guid` | FK → Student |
| Token | `string` | Unique token ujian per siswa |
| StartedAt | `DateTimeOffset?` | Waktu siswa mulai |
| SubmittedAt | `DateTimeOffset?` | Waktu submit |
| IsAutoSubmitted | `bool` | True jika timer habis |
| TotalScore | `decimal?` | Nilai total (setelah grading) |
| QuestionOrder | `string?` | JSON array of shuffled question IDs |
| OptionOrders | `string?` | JSON map of shuffled option orders per question |
| _Audit fields_ | | |

#### `ExamAnswer`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| ExamSessionId | `Guid` | FK → ExamSession |
| ExamQuestionId | `Guid` | FK → ExamQuestion |
| SelectedOption | `string?` | "A"/"B"/"C"/"D"/"E" (untuk PG) |
| EssayAnswer | `string?` | Jawaban esai (rich text) |
| IsCorrect | `bool?` | Null jika belum dinilai (esai) |
| Score | `decimal?` | Nilai per soal |
| GradedByTeacherId | `Guid?` | FK → Teacher (untuk esai) |
| GradedAt | `DateTimeOffset?` | |

**Auto-Grading Logic (PG):**
Saat siswa submit ujian (`POST /api/v1/exam-sessions/{id}/submit`):
1. Untuk setiap jawaban PG: compare `SelectedOption` dengan `QuestionBankItem.CorrectAnswer`
2. Set `IsCorrect` dan `Score` (poin soal jika benar, 0 jika salah)
3. Hitung `TotalScore` = sum semua `ExamAnswer.Score` yang sudah dinilai
4. Jawaban esai tetap `null` di `IsCorrect` sampai guru menilai manual

**Timer Logic:**
- Backend menyimpan `ExamSession.StartedAt` saat siswa memulai
- Frontend menghitung countdown berdasarkan `DurationMinutes`
- Endpoint `POST /submit` validasi: jika `now > StartedAt + DurationMinutes`, set `IsAutoSubmitted = true`
- Siswa tidak bisa submit jika sudah `SubmittedAt != null`

### 4.11 Forum Diskusi

#### `ForumThread`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| SubjectId | `Guid` | FK → Subject (forum per mapel) |
| ClassRoomId | `Guid` | FK → ClassRoom |
| SemesterId | `Guid` | FK → Semester |
| Title | `string` | |
| Content | `string` | Rich text (sanitized) |
| AuthorUserId | `Guid` | FK → ApplicationUser |
| IsPinned | `bool` | |
| IsLocked | `bool` | Jika true, tidak bisa reply |
| _Audit fields_ | | |

#### `ForumReply`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| ForumThreadId | `Guid` | FK → ForumThread |
| Content | `string` | Rich text (sanitized) |
| AuthorUserId | `Guid` | FK → ApplicationUser |
| _Audit fields_ | | |

### 4.12 Penilaian & Raport

#### `GradeComponent`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| SubjectId | `Guid` | FK → Subject |
| SemesterId | `Guid` | FK → Semester |
| Name | `string` | e.g. "Tugas Harian", "PH", "PTS", "PAS" |
| Weight | `decimal` | Bobot persentase (e.g. 25.00 = 25%) |
| _Audit fields_ | | |

**Constraint:** Total `Weight` per Subject per Semester harus = 100%.

#### `SubjectKkm`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| SubjectId | `Guid` | FK → Subject |
| AcademicYearId | `Guid` | FK → AcademicYear |
| KkmValue | `decimal` | Nilai KKM (e.g. 75) |

#### `Grade`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| StudentId | `Guid` | FK → Student |
| SubjectId | `Guid` | FK → Subject |
| GradeComponentId | `Guid` | FK → GradeComponent |
| SemesterId | `Guid` | FK → Semester |
| Score | `decimal` | Nilai angka (0-100) |
| _Audit fields_ | | |

#### `SpiritualSocialGrade` (KI-1 & KI-2)
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| StudentId | `Guid` | FK → Student |
| SemesterId | `Guid` | FK → Semester |
| Type | `AttitudeType` (enum) | Spiritual, Sosial |
| Grade | `string` | Predikat: "SB", "B", "C", "K" (Sangat Baik / Baik / Cukup / Kurang) |
| Description | `string?` | Catatan deskripsi |
| _Audit fields_ | | |

**Raport Generation Logic (`GradingService`):**

Endpoint: `GET /api/v1/report-cards/generate/{studentId}?semesterId={id}`

Kalkulasi per Subject:
1. Ambil semua `Grade` siswa untuk mapel tersebut di semester aktif
2. Untuk setiap `GradeComponent`, hitung: `componentScore = Grade.Score * (GradeComponent.Weight / 100)`
3. `FinalScore = SUM(componentScore)`
4. Predikat berdasarkan KKM:
   - A (Sangat Baik): ≥ 92
   - B (Baik): ≥ 83
   - C (Cukup): ≥ KKM
   - D (Kurang): < KKM

Response JSON:
```json
{
  "student": { "nis": "...", "name": "...", "class": "7A" },
  "semester": { "name": "Ganjil", "academicYear": "2025/2026" },
  "spiritualGrade": { "grade": "B", "description": "..." },
  "socialGrade": { "grade": "SB", "description": "..." },
  "subjects": [
    {
      "name": "Matematika",
      "kkm": 75,
      "components": [
        { "name": "Tugas Harian", "weight": 25, "score": 80 },
        { "name": "PH", "weight": 25, "score": 85 },
        { "name": "PTS", "weight": 25, "score": 78 },
        { "name": "PAS", "weight": 25, "score": 82 }
      ],
      "finalScore": 81.25,
      "predicate": "B",
      "description": "Baik"
    }
  ],
  "extracurriculars": [
    { "name": "Pramuka", "grade": "B", "description": "Aktif" }
  ],
  "attendance": {
    "present": 120, "sick": 3, "excused": 2, "absent": 1
  }
}
```

### 4.13 Keuangan (Billing)

#### `BillingType`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Name | `string` | e.g. "SPP", "Uang Gedung", "Seragam", "Kegiatan" |
| IsRecurring | `bool` | True untuk SPP (bulanan) |
| _Audit fields_ | | |

#### `BillingTemplate`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| BillingTypeId | `Guid` | FK → BillingType |
| AcademicYearId | `Guid` | FK → AcademicYear |
| GradeLevel | `int?` | Null = semua tingkat, 7/8/9 = per tingkat |
| Amount | `decimal` | Nominal default |
| DueDay | `int?` | Tanggal jatuh tempo bulanan (1-28) |
| _Audit fields_ | | |

#### `StudentBillingOverride` (override nominal per siswa)
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| StudentId | `Guid` | FK → Student |
| BillingTemplateId | `Guid` | FK → BillingTemplate |
| CustomAmount | `decimal` | Nominal khusus untuk siswa ini |
| Reason | `string?` | Alasan (beasiswa, diskon, dll) |
| _Audit fields_ | | |

#### `Invoice`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| InvoiceNumber | `string` | Auto-generated unique |
| StudentId | `Guid` | FK → Student |
| BillingTypeId | `Guid` | FK → BillingType |
| AcademicYearId | `Guid` | FK → AcademicYear |
| Month | `int?` | 1-12 (untuk SPP bulanan) |
| Year | `int` | |
| Amount | `decimal` | Nominal tagihan |
| PaidAmount | `decimal` | Total yang sudah dibayar |
| LateFee | `decimal` | Denda keterlambatan |
| DueDate | `DateOnly` | Tanggal jatuh tempo |
| Status | `InvoiceStatus` (enum) | |
| _Audit fields_ | | |

#### Enum `InvoiceStatus`
```
Unpaid = 0, PartiallyPaid = 1, Paid = 2, Overdue = 3
```

#### `Payment`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| InvoiceId | `Guid` | FK → Invoice |
| Amount | `decimal` | Jumlah pembayaran |
| PaymentMethod | `string` | "Manual", "BankTransfer", dll |
| PaymentDate | `DateTimeOffset` | |
| Notes | `string?` | Keterangan |
| ReceivedBy | `string?` | Admin yang memproses (jika manual) |
| ExternalTransactionId | `string?` | ID transaksi dari payment gateway |
| _Audit fields_ | | |

#### `LateFeeConfig`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| AcademicYearId | `Guid` | FK → AcademicYear |
| IsEnabled | `bool` | Denda aktif/tidak |
| FeeType | `LateFeeType` (enum) | FixedPerDay, Percentage |
| Amount | `decimal` | Nominal (Rp/hari) atau persentase |
| MaxFee | `decimal?` | Batas maksimal denda |
| _Audit fields_ | | |

**Background Service (`BillingGeneratorService`):**
- Berjalan sebagai `IHostedService` menggunakan periodic timer
- Cek setiap hari jam 00:05
- Pada tanggal 1 setiap bulan:
  1. Ambil semua `BillingTemplate` yang `IsRecurring = true` untuk tahun akademik aktif
  2. Untuk setiap siswa aktif, generate `Invoice` dengan nominal dari template (atau `StudentBillingOverride` jika ada)
  3. Set `DueDate` berdasarkan `BillingTemplate.DueDay`
- Setiap hari: cek `Invoice` yang `DueDate < today && Status != Paid`, update status ke `Overdue`, hitung denda jika `LateFeeConfig.IsEnabled`

**Payment Gateway Abstraction:**
```csharp
public interface IPaymentGateway
{
    Task<PaymentResult> CreatePaymentAsync(CreatePaymentRequest request, CancellationToken ct);
    Task<PaymentStatus> CheckStatusAsync(string transactionId, CancellationToken ct);
    Task<bool> ValidateCallbackAsync(PaymentCallbackData data, CancellationToken ct);
}
```
Implementasi awal: `ManualPaymentGateway` (Admin input manual). Interface siap untuk ditambahkan `MidtransPaymentGateway` atau `XenditPaymentGateway` di masa depan.

### 4.14 Kenaikan Kelas (Promotion)

#### `Promotion`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| StudentId | `Guid` | FK → Student |
| FromAcademicYearId | `Guid` | FK → AcademicYear |
| FromClassRoomId | `Guid` | FK → ClassRoom |
| ToAcademicYearId | `Guid?` | FK → AcademicYear |
| ToClassRoomId | `Guid?` | FK → ClassRoom |
| Status | `PromotionStatus` | Suggested, Approved, Rejected |
| Decision | `PromotionDecision` | Promoted, Retained, Graduated |
| Notes | `string?` | |
| DecidedBy | `string?` | Admin yang memutuskan |
| DecidedAt | `DateTimeOffset?` | |
| _Audit fields_ | | |

**Alur:**
1. Sistem generate suggestion berdasarkan nilai raport (semua mapel ≥ KKM → `Promoted`)
2. Admin review dan approve/reject per siswa
3. Setelah approve: sistem auto-suggest penempatan kelas baru berdasarkan distribusi rata kapasitas
4. Admin confirm/edit penempatan → buat `StudentClassRoom` baru

### 4.15 CMS

#### `NewsCategory`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Name | `string` | e.g. "Pengumuman", "Prestasi", "Kegiatan" |
| Slug | `string` | URL-friendly, unique |
| _Audit fields_ | | |

#### `News`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| CategoryId | `Guid` | FK → NewsCategory |
| Title | `string` | |
| Slug | `string` | URL-friendly, unique |
| Content | `string` | Rich text (sanitized) |
| FeaturedImagePath | `string?` | Path ke gambar utama |
| Status | `ContentStatus` (enum) | Draft, Published |
| PublishedAt | `DateTimeOffset?` | |
| AuthorUserId | `Guid` | FK → ApplicationUser |
| _Audit fields_ | | |

#### `Slider`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Title | `string` | |
| Subtitle | `string?` | |
| ImagePath | `string` | |
| LinkUrl | `string?` | URL tujuan saat klik |
| OrderIndex | `int` | Urutan tampil |
| IsActive | `bool` | |
| _Audit fields_ | | |

#### `Agenda`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Title | `string` | |
| Description | `string?` | |
| StartDate | `DateTimeOffset` | |
| EndDate | `DateTimeOffset?` | |
| Location | `string?` | |
| Category | `string?` | e.g. "Akademik", "Olahraga" |
| Status | `ContentStatus` | Draft, Published |
| _Audit fields_ | | |

#### `StaticPage`
| Column | Type | Notes |
|---|---|---|
| Id | `Guid` | PK |
| Slug | `string` | Predefined: "tentang-kami", "visi-misi", "sejarah", "kontak", "fasilitas" |
| Title | `string` | |
| Content | `string` | Rich text (sanitized) |
| _Audit fields_ | | |

#### Enum `ContentStatus`
```
Draft = 0, Published = 1
```

---

## 5. Module 1: Authentication & Authorization

### Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/v1/auth/login` | Public | Login, return JWT + refresh token |
| POST | `/api/v1/auth/refresh-token` | Public | Refresh expired access token |
| POST | `/api/v1/auth/logout` | Authenticated | Revoke token (blacklist) |
| POST | `/api/v1/auth/change-password` | Authenticated | Change own password |
| GET | `/api/v1/users` | Admin | List all users (paginated) |
| POST | `/api/v1/users` | Admin | Create user (Guru/Siswa/OrangTua) |
| GET | `/api/v1/users/{id}` | Admin | Get user detail |
| PUT | `/api/v1/users/{id}` | Admin | Update user |
| DELETE | `/api/v1/users/{id}` | Admin | Soft-delete user |
| PUT | `/api/v1/users/{id}/toggle-active` | Admin | Activate/deactivate user |
| GET | `/api/v1/users/me` | Authenticated | Get current user profile |

### JWT Config (appsettings.json)
```json
{
  "Jwt": {
    "Secret": "CHANGE_ME_IN_PRODUCTION_min_32_chars",
    "Issuer": "BelajarNET",
    "Audience": "BelajarNET-Client",
    "AccessTokenExpirationMinutes": 30,
    "RefreshTokenExpirationDays": 7
  }
}
```

### Business Rules
- Login: validate credentials → generate JWT (access + refresh token) → return both
- JWT payload: `sub` (userId), `role`, `jti` (unique token ID), `exp`
- Token blacklist: saat logout, simpan `jti` ke `TokenBlacklist`. Middleware cek setiap request.
- Cleanup: background task hapus expired entries dari `TokenBlacklist` setiap 24 jam
- Password hashing handled by ASP.NET Identity (PBKDF2)

---

## 6. Module 2: Master Data Akademik

### Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/academic-years` | Admin, Guru | List all |
| POST | `/api/v1/academic-years` | Admin | Create |
| GET | `/api/v1/academic-years/{id}` | Admin, Guru | Get detail |
| PUT | `/api/v1/academic-years/{id}` | Admin | Update |
| DELETE | `/api/v1/academic-years/{id}` | Admin | Soft delete |
| PUT | `/api/v1/academic-years/{id}/set-active` | Admin | Set as active year |
| GET | `/api/v1/semesters` | Admin, Guru | List semesters |
| POST | `/api/v1/semesters` | Admin | Create semester |
| PUT | `/api/v1/semesters/{id}` | Admin | Update semester |
| PUT | `/api/v1/semesters/{id}/set-active` | Admin | Set active semester |
| GET | `/api/v1/curricula` | Admin, Guru | List curricula |
| POST | `/api/v1/curricula` | Admin | Create |
| PUT | `/api/v1/curricula/{id}` | Admin | Update |
| DELETE | `/api/v1/curricula/{id}` | Admin | Soft delete |
| GET | `/api/v1/classrooms` | Admin, Guru | List classrooms |
| POST | `/api/v1/classrooms` | Admin | Create |
| PUT | `/api/v1/classrooms/{id}` | Admin | Update |
| DELETE | `/api/v1/classrooms/{id}` | Admin | Soft delete |
| GET | `/api/v1/classrooms/{id}/students` | Admin, Guru | List students in class |
| GET | `/api/v1/subjects` | Admin, Guru | List subjects |
| POST | `/api/v1/subjects` | Admin | Create |
| PUT | `/api/v1/subjects/{id}` | Admin | Update |
| DELETE | `/api/v1/subjects/{id}` | Admin | Soft delete |
| GET | `/api/v1/active-days` | Admin, Guru | List active days for current year |
| PUT | `/api/v1/active-days` | Admin | Update active days configuration |
| GET | `/api/v1/schedules` | Admin, Guru, Siswa | List schedules (filtered) |
| POST | `/api/v1/schedules` | Admin | Create (with overlap validation) |
| PUT | `/api/v1/schedules/{id}` | Admin | Update (with overlap validation) |
| DELETE | `/api/v1/schedules/{id}` | Admin | Soft delete |
| GET | `/api/v1/settings` | Admin | List app settings |
| PUT | `/api/v1/settings/{key}` | Admin | Update setting value |

---

## 7. Module 3: PPDB & Kesiswaan

### Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/v1/ppdb/register` | Public | Submit pendaftaran + upload dokumen |
| GET | `/api/v1/ppdb/status?regNumber={no}` | Public | Cek status pendaftaran |
| GET | `/api/v1/ppdb/registrations` | Admin | List semua pendaftar (paginated, filterable) |
| GET | `/api/v1/ppdb/registrations/{id}` | Admin | Detail pendaftaran |
| PUT | `/api/v1/ppdb/registrations/{id}/status` | Admin | Update status (advance stage) |
| GET | `/api/v1/ppdb/quotas` | Admin | List kuota per tingkat |
| POST | `/api/v1/ppdb/quotas` | Admin | Set kuota |
| PUT | `/api/v1/ppdb/quotas/{id}` | Admin | Update kuota |
| GET | `/api/v1/teachers` | Admin | List teachers (paginated) |
| POST | `/api/v1/teachers` | Admin | Create teacher + user account |
| GET | `/api/v1/teachers/{id}` | Admin, Guru(self) | Get detail |
| PUT | `/api/v1/teachers/{id}` | Admin, Guru(self) | Update profile |
| DELETE | `/api/v1/teachers/{id}` | Admin | Soft delete |
| GET | `/api/v1/students` | Admin, Guru | List students (paginated) |
| GET | `/api/v1/students/{id}` | Admin, Guru, Siswa(self), OrangTua(child) | Get detail |
| PUT | `/api/v1/students/{id}` | Admin | Update profile |
| POST | `/api/v1/students/{id}/assign-class` | Admin | Assign student to class |
| POST | `/api/v1/parent-students` | Admin | Link parent to student |
| DELETE | `/api/v1/parent-students` | Admin | Unlink parent from student |
| GET | `/api/v1/parent-students/{parentId}` | Admin, OrangTua(self) | List children of parent |
| GET | `/api/v1/extracurriculars` | Admin, Guru | List extracurriculars |
| POST | `/api/v1/extracurriculars` | Admin | Create |
| PUT | `/api/v1/extracurriculars/{id}` | Admin | Update |
| DELETE | `/api/v1/extracurriculars/{id}` | Admin | Soft delete |
| POST | `/api/v1/extracurriculars/{id}/enroll` | Admin, Guru | Enroll student to ekskul |
| PUT | `/api/v1/extracurriculars/grades/{id}` | Admin, Guru | Update grade predikat |

---

## 8. Module 4: KBM — Absensi

### Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/attendance/students` | Admin, Guru | List student attendance (filtered by schedule, date, class) |
| POST | `/api/v1/attendance/students/batch` | Guru | Batch input attendance per pertemuan |
| PUT | `/api/v1/attendance/students/{id}` | Guru | Update single attendance record |
| GET | `/api/v1/attendance/students/recap` | Admin, Guru, OrangTua(child) | Rekap kehadiran per siswa per semester |
| GET | `/api/v1/attendance/teachers` | Admin | List teacher attendance |
| POST | `/api/v1/attendance/teachers` | Guru(self) | Check-in with photo upload (multipart/form-data) |
| PUT | `/api/v1/attendance/teachers/{id}/checkout` | Guru(self) | Check-out |
| GET | `/api/v1/attendance/teachers/recap` | Admin | Rekap kehadiran guru |

### Business Rules — Student Attendance
- Guru hanya bisa input absensi untuk jadwal mapel yang dia ajar
- Input absensi berupa batch: satu request berisi array `[{studentId, status, notes}]` untuk satu schedule + tanggal
- Tidak bisa input absensi untuk tanggal di masa depan
- Duplikasi check: satu siswa hanya bisa punya satu record per schedule per tanggal

### Business Rules — Teacher Attendance
- Guru upload foto saat check-in (`multipart/form-data`)
- Foto disimpan di `wwwroot/uploads/teacher-attendance/{date}/{teacherId}_{guid}.jpg`
- Satu guru hanya bisa check-in sekali per hari
- Check-out mengupdate `CheckOutTime`

---

## 9. Module 5: KBM — E-Learning & CBT

### Endpoints — Learning Materials

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/learning-materials` | Guru, Siswa | List materials (filtered by subject, class) |
| POST | `/api/v1/learning-materials` | Guru | Upload material (file/link) |
| GET | `/api/v1/learning-materials/{id}` | Guru, Siswa | Get detail |
| PUT | `/api/v1/learning-materials/{id}` | Guru(owner) | Update |
| DELETE | `/api/v1/learning-materials/{id}` | Guru(owner), Admin | Soft delete |

### Endpoints — Question Bank

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/question-bank` | Guru | List soal (filtered by subject, type) — shared per mapel |
| POST | `/api/v1/question-bank` | Guru | Create soal (PG/Esai) |
| GET | `/api/v1/question-bank/{id}` | Guru | Get detail |
| PUT | `/api/v1/question-bank/{id}` | Guru | Update soal |
| DELETE | `/api/v1/question-bank/{id}` | Guru, Admin | Soft delete |

### Endpoints — Exams

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/exams` | Guru | List exams by teacher |
| POST | `/api/v1/exams` | Guru | Create exam (select questions from bank) |
| GET | `/api/v1/exams/{id}` | Guru | Get exam detail + questions |
| PUT | `/api/v1/exams/{id}` | Guru(owner) | Update exam |
| DELETE | `/api/v1/exams/{id}` | Guru(owner), Admin | Soft delete |
| POST | `/api/v1/exams/{id}/activate` | Guru(owner) | Activate exam |
| POST | `/api/v1/exams/{id}/deactivate` | Guru(owner) | Deactivate exam |

### Endpoints — Exam Sessions (Siswa)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/exam-sessions/available` | Siswa | List ujian yang tersedia untuk siswa |
| POST | `/api/v1/exam-sessions/{examId}/start` | Siswa | Start exam session → return token + shuffled questions |
| GET | `/api/v1/exam-sessions/{sessionId}` | Siswa(own), Guru | Get session detail + answers |
| PUT | `/api/v1/exam-sessions/{sessionId}/answer` | Siswa(own) | Save/update answer for a question |
| POST | `/api/v1/exam-sessions/{sessionId}/submit` | Siswa(own) | Submit exam → auto-grade PG |
| PUT | `/api/v1/exam-sessions/{sessionId}/grade-essay` | Guru | Grade essay answers manually |

### Endpoints — Forum

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/forums/threads` | Guru, Siswa | List threads (filtered by subject + class) |
| POST | `/api/v1/forums/threads` | Guru, Siswa | Create thread |
| GET | `/api/v1/forums/threads/{id}` | Guru, Siswa | Get thread + replies |
| PUT | `/api/v1/forums/threads/{id}` | Author, Admin | Update thread |
| DELETE | `/api/v1/forums/threads/{id}` | Author, Admin | Soft delete |
| POST | `/api/v1/forums/threads/{id}/replies` | Guru, Siswa | Post reply |
| PUT | `/api/v1/forums/replies/{id}` | Author, Admin | Update reply |
| DELETE | `/api/v1/forums/replies/{id}` | Author, Admin | Soft delete |
| PUT | `/api/v1/forums/threads/{id}/pin` | Guru, Admin | Pin/unpin thread |
| PUT | `/api/v1/forums/threads/{id}/lock` | Guru, Admin | Lock/unlock thread |

---

## 10. Module 6: Penilaian & Raport

### Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/grade-components` | Guru, Admin | List grade components (by subject + semester) |
| POST | `/api/v1/grade-components` | Guru, Admin | Create component (validate total weight ≤ 100%) |
| PUT | `/api/v1/grade-components/{id}` | Guru, Admin | Update |
| DELETE | `/api/v1/grade-components/{id}` | Admin | Delete |
| GET | `/api/v1/subject-kkm` | Guru, Admin | List KKM per subject |
| POST | `/api/v1/subject-kkm` | Admin | Set KKM |
| PUT | `/api/v1/subject-kkm/{id}` | Admin | Update KKM |
| GET | `/api/v1/grades` | Guru, Admin | List grades (filtered by student, subject, component, semester) |
| POST | `/api/v1/grades/batch` | Guru | Batch input grades per component per class |
| PUT | `/api/v1/grades/{id}` | Guru | Update single grade |
| POST | `/api/v1/spiritual-social-grades` | Guru | Input KI-1 / KI-2 grades |
| PUT | `/api/v1/spiritual-social-grades/{id}` | Guru | Update |
| GET | `/api/v1/report-cards/generate/{studentId}` | Guru, Admin, Siswa(self), OrangTua(child) | Generate report card JSON |
| GET | `/api/v1/report-cards/class/{classRoomId}` | Guru(homeroom), Admin | Generate all report cards for class |

### Monitoring Orang Tua Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/monitoring/children` | OrangTua | List children (linked students) |
| GET | `/api/v1/monitoring/children/{studentId}/grades` | OrangTua | Grades of child per semester |
| GET | `/api/v1/monitoring/children/{studentId}/attendance` | OrangTua | Attendance recap of child |
| GET | `/api/v1/monitoring/children/{studentId}/invoices` | OrangTua | Billing/invoices of child |
| GET | `/api/v1/monitoring/children/{studentId}/report-card` | OrangTua | Report card of child |

---

## 11. Module 7: Keuangan (Billing)

### Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/billing-types` | Admin | List billing types |
| POST | `/api/v1/billing-types` | Admin | Create billing type |
| PUT | `/api/v1/billing-types/{id}` | Admin | Update |
| GET | `/api/v1/billing-templates` | Admin | List billing templates |
| POST | `/api/v1/billing-templates` | Admin | Create template (SPP amount per grade) |
| PUT | `/api/v1/billing-templates/{id}` | Admin | Update |
| POST | `/api/v1/student-billing-overrides` | Admin | Set custom amount for student |
| PUT | `/api/v1/student-billing-overrides/{id}` | Admin | Update override |
| DELETE | `/api/v1/student-billing-overrides/{id}` | Admin | Remove override |
| GET | `/api/v1/invoices` | Admin | List all invoices (filtered, paginated) |
| GET | `/api/v1/invoices/{id}` | Admin, Siswa(own), OrangTua(child) | Get invoice detail + payments |
| POST | `/api/v1/invoices` | Admin | Create manual invoice (non-recurring) |
| POST | `/api/v1/invoices/generate-monthly` | Admin | Manually trigger monthly SPP generation |
| GET | `/api/v1/payments` | Admin | List all payments |
| POST | `/api/v1/payments` | Admin | Record manual payment (full or partial) |
| GET | `/api/v1/late-fee-config` | Admin | Get late fee configuration |
| PUT | `/api/v1/late-fee-config` | Admin | Update config (enable/disable, type, amount) |
| POST | `/api/v1/payment-callback` | Public (webhook) | Payment gateway webhook receiver |
| GET | `/api/v1/finance/report/monthly` | Admin | Monthly revenue recap |
| GET | `/api/v1/finance/report/yearly` | Admin | Yearly revenue recap |
| GET | `/api/v1/finance/report/outstanding` | Admin | Outstanding invoices report |

### Business Rules — Payment
- Partial payment: `Payment.Amount` bisa kurang dari `Invoice.Amount`. `Invoice.PaidAmount += payment.Amount`. Jika `PaidAmount >= Amount`, status → `Paid`. Jika `PaidAmount > 0 && PaidAmount < Amount`, status → `PartiallyPaid`.
- Late fee calculation (daily check by background service):
  - `FixedPerDay`: `LateFee = daysLate * Config.Amount` (capped by `MaxFee`)
  - `Percentage`: `LateFee = Invoice.Amount * (Config.Amount / 100)` (one-time, capped by `MaxFee`)

---

## 12. Module 8: CMS Profil Sekolah

### Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/news-categories` | Admin | List categories |
| POST | `/api/v1/news-categories` | Admin | Create category |
| PUT | `/api/v1/news-categories/{id}` | Admin | Update |
| DELETE | `/api/v1/news-categories/{id}` | Admin | Soft delete |
| GET | `/api/v1/news` | Admin | List news (all statuses) |
| POST | `/api/v1/news` | Admin | Create news article |
| GET | `/api/v1/news/{id}` | Admin | Get detail |
| PUT | `/api/v1/news/{id}` | Admin | Update |
| DELETE | `/api/v1/news/{id}` | Admin | Soft delete |
| PUT | `/api/v1/news/{id}/publish` | Admin | Publish / unpublish |
| GET | `/api/v1/sliders` | Admin | List sliders (all) |
| POST | `/api/v1/sliders` | Admin | Create slider |
| PUT | `/api/v1/sliders/{id}` | Admin | Update |
| DELETE | `/api/v1/sliders/{id}` | Admin | Soft delete |
| GET | `/api/v1/agendas` | Admin | List agendas (all statuses) |
| POST | `/api/v1/agendas` | Admin | Create agenda |
| PUT | `/api/v1/agendas/{id}` | Admin | Update |
| DELETE | `/api/v1/agendas/{id}` | Admin | Soft delete |
| PUT | `/api/v1/agendas/{id}/publish` | Admin | Publish / unpublish |
| GET | `/api/v1/pages` | Admin | List static pages |
| PUT | `/api/v1/pages/{slug}` | Admin | Update static page content |

### Public Endpoints (AllowAnonymous)

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/v1/public/news` | List published news (paginated) |
| GET | `/api/v1/public/news/{slug}` | Get single news by slug |
| GET | `/api/v1/public/news-categories` | List categories |
| GET | `/api/v1/public/sliders` | List active sliders (ordered) |
| GET | `/api/v1/public/agendas` | List published upcoming agendas |
| GET | `/api/v1/public/pages/{slug}` | Get static page by slug |

---

## 13. Module 9: Security

### Anti-XSS
- Semua input rich text (berita content, forum content, soal ujian, dll) di-sanitize menggunakan `HtmlSanitizer` sebelum disimpan ke database
- Sanitization dilakukan di service layer, bukan di controller

### SQL Injection Prevention
- Seluruh query melalui EF Core (parameterized queries)
- Tidak ada raw SQL tanpa parameterized queries

### CSRF
- Full REST API (Stateless JWT) → CSRF mitigation via:
  - JWT di `Authorization` header (bukan cookie)
  - Validasi `Origin` / `Referer` header di middleware

### Input Validation
- Semua request DTO divalidasi via FluentValidation
- `[ApiController]` attribute otomatis return 400 untuk invalid model state
- File upload: validasi extension, content type, dan file size

---

## 14. Phased Implementation Plan

### Export Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/export/attendance` | Admin | Export rekap absensi siswa ke Excel |
| GET | `/api/v1/export/grades/{classRoomId}` | Admin, Guru(homeroom) | Export rekap nilai per kelas ke Excel |
| GET | `/api/v1/export/finance/monthly` | Admin | Export laporan keuangan bulanan ke Excel |
| GET | `/api/v1/export/students` | Admin | Export data siswa ke Excel |

---

### Phase 1: Foundation (Core Infrastructure)
**Estimasi: Sprint 1-2**

| # | Task | Detail |
|---|---|---|
| 1.1 | Setup NuGet packages | Install semua dependencies |
| 1.2 | Project structure | Buat semua folder sesuai layout |
| 1.3 | Base entity + Enums | `BaseEntity`, semua enum classes |
| 1.4 | AppDbContext | Context, audit override, global query filters |
| 1.5 | Global exception middleware | Custom exceptions + ProblemDetails mapping |
| 1.6 | Standard response models | `ApiResponse<T>`, `PagedResult<T>` |
| 1.7 | Serilog setup | Console + File sinks |
| 1.8 | CORS configuration | Via appsettings |
| 1.9 | API versioning setup | `Asp.Versioning.Mvc` configuration |
| 1.10 | Health check endpoint | MySQL health check |
| 1.11 | AutoMapper profile | Base mapping config |
| 1.12 | Service collection extensions | `AddApplicationServices()`, `AddInfrastructure()` |
| 1.13 | Program.cs wiring | Register all middleware & services |
| 1.14 | FluentValidation setup | Validator pipeline + base validators |
| 1.15 | File storage helper | Upload, serve, delete files |
| 1.16 | Initial EF Core migration | Create database schema |
| 1.17 | AppSetting entity + seeding | Settings table with NIS preset config |

### Phase 2: Authentication & Authorization
**Estimasi: Sprint 3**

| # | Task | Detail |
|---|---|---|
| 2.1 | ASP.NET Identity setup | ApplicationUser, role seeding |
| 2.2 | JWT configuration | Bearer auth, token generation |
| 2.3 | AuthController | Login, refresh, logout, change-password |
| 2.4 | Token blacklist | Entity + middleware check + cleanup service |
| 2.5 | UsersController | CRUD users (Admin only) |
| 2.6 | Authorization policies | Role-based policies |
| 2.7 | Rate limiting | Login + public endpoints |
| 2.8 | ClaimsPrincipal extensions | GetUserId(), GetRole() helpers |
| 2.9 | Seed default Admin | Admin account on first run |
| 2.10 | Auth unit tests | Service + controller tests |

### Phase 3: Master Data Akademik
**Estimasi: Sprint 4-5**

| # | Task | Detail |
|---|---|---|
| 3.1 | AcademicYear CRUD | Entity, service, controller, validators, tests |
| 3.2 | Semester CRUD | With active semester logic |
| 3.3 | Curriculum CRUD | Multi-curriculum support |
| 3.4 | ClassRoom CRUD | With capacity, grade level, homeroom teacher |
| 3.5 | Subject CRUD | Linked to curriculum |
| 3.6 | ActiveDay configuration | Day config per academic year |
| 3.7 | Teacher CRUD | Full profile + user account creation |
| 3.8 | TeacherSubject management | Many-to-many assignment |
| 3.9 | Schedule CRUD | With overlap validation (guru + kelas) |
| 3.10 | AppSetting management | Settings endpoints |
| 3.11 | Unit + integration tests | All master data endpoints |

### Phase 4: PPDB & Kesiswaan
**Estimasi: Sprint 6-7**

| # | Task | Detail |
|---|---|---|
| 4.1 | PPDB Registration | Public endpoint + document upload |
| 4.2 | PPDB Status management | Multi-stage workflow |
| 4.3 | PPDB Quota | Per-grade + per-class validation |
| 4.4 | NIS generation | Preset-based generator |
| 4.5 | Student acceptance flow | Accept → create User + Student + assign class |
| 4.6 | Student CRUD | Full profile management |
| 4.7 | StudentClassRoom | Assignment + history per tahun |
| 4.8 | ParentStudent linking | Many-to-many management |
| 4.9 | Extracurricular CRUD | With enrollment + grading |
| 4.10 | Tests | All PPDB + student endpoints |

### Phase 5: KBM — Absensi
**Estimasi: Sprint 8**

| # | Task | Detail |
|---|---|---|
| 5.1 | Student attendance | Batch input per schedule, recap |
| 5.2 | Teacher attendance | Photo upload check-in/out |
| 5.3 | Attendance recap queries | Per student, per class, per semester |
| 5.4 | Tests | Attendance endpoints |

### Phase 6: KBM — E-Learning & CBT
**Estimasi: Sprint 9-11**

| # | Task | Detail |
|---|---|---|
| 6.1 | Learning materials | CRUD + file upload + link |
| 6.2 | Question bank | CRUD soal PG + Esai (shared per mapel) |
| 6.3 | Exam management | Create exam, select questions from bank |
| 6.4 | Exam session | Start, answer, submit flow |
| 6.5 | Question + option shuffling | Random order per student |
| 6.6 | Timer logic | Auto-submit on expiry |
| 6.7 | Auto-grading (PG) | Instant grading on submit |
| 6.8 | Manual grading (Esai) | Guru grade endpoint |
| 6.9 | Forum threads + replies | Hierarchical data, pin, lock |
| 6.10 | HTML sanitization | Anti-XSS for all rich text |
| 6.11 | Tests | E-learning + CBT + forum tests |

### Phase 7: Penilaian & Raport
**Estimasi: Sprint 12-13**

| # | Task | Detail |
|---|---|---|
| 7.1 | Grade components | CRUD + weight validation (sum = 100%) |
| 7.2 | KKM per subject | Configuration endpoints |
| 7.3 | Grade input | Batch input per component per class |
| 7.4 | Spiritual/Social grades | KI-1 + KI-2 input |
| 7.5 | GradingService | Report card JSON generation with K13 calculation |
| 7.6 | Monitoring endpoints | Parent-facing grade/attendance/billing view |
| 7.7 | Promotion system | Auto-suggest + admin approval + class placement |
| 7.8 | Tests | Grading engine + report card tests |

### Phase 8: Keuangan
**Estimasi: Sprint 14-15**

| # | Task | Detail |
|---|---|---|
| 8.1 | Billing types + templates | CRUD + per-grade amounts |
| 8.2 | Student billing overrides | Per-student custom amounts |
| 8.3 | Invoice management | Manual + auto-generated invoices |
| 8.4 | BillingGeneratorService | IHostedService for monthly SPP |
| 8.5 | Payment recording | Full + partial payments |
| 8.6 | Late fee system | Config + auto-calculation |
| 8.7 | Payment gateway abstraction | Interface + ManualPaymentGateway |
| 8.8 | Finance reports | Monthly, yearly, outstanding |
| 8.9 | Tests | Billing + payment tests |

### Phase 9: CMS & Public API
**Estimasi: Sprint 16**

| # | Task | Detail |
|---|---|---|
| 9.1 | News categories | CRUD |
| 9.2 | News articles | CRUD + draft/published + image upload |
| 9.3 | Sliders | CRUD + ordering + image upload |
| 9.4 | Agendas | CRUD + draft/published |
| 9.5 | Static pages | Predefined pages + content update |
| 9.6 | Public endpoints | AllowAnonymous read-only endpoints |
| 9.7 | Tests | CMS endpoints |

### Phase 10: Export & Polish
**Estimasi: Sprint 17**

| # | Task | Detail |
|---|---|---|
| 10.1 | Excel export — Absensi | ClosedXML implementation |
| 10.2 | Excel export — Nilai | Per class grade recap |
| 10.3 | Excel export — Keuangan | Monthly finance report |
| 10.4 | Excel export — Data Siswa | Student data export |
| 10.5 | Integration test suite | End-to-end API tests |
| 10.6 | API documentation | OpenAPI/Swagger annotations review |
| 10.7 | Performance tuning | Query optimization, indexing |
| 10.8 | Security audit | Final security review |

---

## 15. Seed Data

Saat pertama kali run (`DbContext.Database.MigrateAsync()` + seeding):

1. **Admin User:**
   - Username: `admin`
   - Email: `admin@school.local`
   - Password: `Admin@123456` (harus diganti saat first login)
   - Role: `Admin`

2. **App Settings:**
   - `NisPreset`: `"1"` (default preset: `{TahunMasuk}{Urutan:5}`)
   - `NisPresetOptions`: JSON array of available presets

3. **Static Pages:**
   - "tentang-kami", "visi-misi", "sejarah", "kontak", "fasilitas" (empty content, ready to edit)

---

## Appendix: Connection String (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=smart_school;User=root;Password=;CharSet=utf8mb4;"
  }
}
```

## Appendix: Enum Summary

| Enum | Values |
|---|---|
| `UserRole` | Admin, Guru, Siswa, OrangTua |
| `Gender` | LakiLaki, Perempuan |
| `SemesterType` | Ganjil, Genap |
| `StudentStatus` | Active, Inactive, Alumni, DroppedOut |
| `PpdbStatus` | Registered, DocumentVerification, Selection, Accepted, Rejected, ReRegistered, Placed |
| `AttendanceStatus` | Hadir, Izin, Sakit, Alpha |
| `MaterialType` | File, Link |
| `QuestionType` | MultipleChoice, Essay |
| `ExamType` | UlanganHarian, PTS, PAS, Lainnya |
| `InvoiceStatus` | Unpaid, PartiallyPaid, Paid, Overdue |
| `LateFeeType` | FixedPerDay, Percentage |
| `ContentStatus` | Draft, Published |
| `AttitudeType` | Spiritual, Sosial |
| `PromotionStatus` | Suggested, Approved, Rejected |
| `PromotionDecision` | Promoted, Retained, Graduated |
