# Program Context — BelajarNET (Smart School System)

**Platform:** ASP.NET Core Web API (.NET 10.0)  
**Database:** MySQL/MariaDB (via Pomelo.EntityFrameworkCore.MySql)  
**Architecture:** Layered REST API (Controller → Service → DbContext)  
**Status:** ✅ **100% COMPLETED** (Phases 1-11 Finished)  
**Last Updated:** 17 Februari 2026

---

## 1. Project Overview

BelajarNET adalah sistem manajemen sekolah (Smart School System) yang dirancang khusus untuk jenjang SMP (Sekolah Menengah Pertama). Sistem ini mencakup seluruh siklus operasional sekolah mulai dari penerimaan siswa baru (PPDB), kegiatan belajar mengajar (KBM), absensi, penilaian & raport, hingga manajemen keuangan (SPP/Billing) dan profil sekolah (CMS).

### Key Features
- **Multi-Role System:** Admin, Guru, Siswa, dan Orang Tua.
- **PPDB Online:** Pendaftaran, upload dokumen, seleksi, dan penempatan kelas otomatis.
- **KBM Terintegrasi:** Jadwal pelajaran, absensi (siswa & guru), dan e-learning.
- **CBT (Computer Based Test):** Ujian online dengan bank soal, acak soal, dan auto-grading.
- **Keuangan:** Tagihan otomatis (SPP), pembayaran partial, dan denda keterlambatan.
- **Laporan Lengkap:** Raport siswa, rekap absensi, dan laporan keuangan bulanan/tahunan.
- **Export Data:** Dukungan export ke Excel untuk data kritikal.

---

## 2. Tech Stack

| Component | Technology | Details |
|---|---|---|
| **Framework** | .NET 10.0 | ASP.NET Core Web API |
| **Language** | C# 13 | Latest features (Records, Required members) |
| **Database** | MySQL / MariaDB | Via XAMPP/Docker |
| **ORM** | EF Core 9.0 | Pomelo.EntityFrameworkCore.MySql |
| **Auth** | JWT Bearer | Access Token (30m) + Refresh Token (7d) |
| **Logging** | Serilog | Console + Rolling File Sinks |
| **Validation** | FluentValidation | Request DTO validation pipeline |
| **Mapping** | AutoMapper | Entity ↔ DTO mapping |
| **Docs** | OpenAPI + Scalar | Modern API Documentation UI |
| **Export** | ClosedXML | Excel (.xlsx) generation |
| **Security** | HtmlSanitizer | Anti-XSS for rich text content |

---

## 3. Implementation Status (Phases)

Seluruh fase pengembangan telah diselesaikan sesuai dengan roadmap.

| Phase | Module | Status | Description |
|---|---|---|---|
| **01** | **Foundation** | ✅ Done | Project setup, EF Core, Logging, Base Entity, Middleware. |
| **02** | **Auth & Users** | ✅ Done | JWT, Role-based Auth, User CRUD, Token Blacklist. |
| **03** | **Master Data** | ✅ Done | Tahun Ajaran, Semester, Kurikulum, Kelas, Mapel, Jadwal. |
| **04** | **PPDB** | ✅ Done | Registrasi, Dokumen, Kuota, Penempatan, Generate NIS. |
| **05** | **Absensi** | ✅ Done | Absensi Siswa (Batch), Absensi Guru (Foto/Lokasi). |
| **06** | **E-Learning** | ✅ Done | Materi, Bank Soal, Ujian (CBT), Forum Diskusi. |
| **07** | **Penilaian** | ✅ Done | Komponen Nilai, KKM, Input Nilai, Generate Raport. |
| **08** | **Keuangan** | ✅ Done | Billing Template, Invoice Generator, Payment, Denda. |
| **09** | **CMS** | ✅ Done | Berita, Slider, Agenda, Halaman Statis (Public API). |
| **10** | **Export** | ✅ Done | Export Excel (Absensi, Nilai, Keuangan, Siswa). |
| **11** | **Docs UI** | ✅ Done | Scalar UI implementation (`/scalar/v1`). |

---

## 4. Database Schema Overview

Database terdiri dari 50+ tabel yang terbagi dalam beberapa modul utama:

### Identity & Users
- `AspNetUsers`, `AspNetRoles`, `AspNetUserClaims`, dll (Standard Identity)
- `TokenBlacklists` (Logout mechanism)

### Akademik
- `AcademicYears`, `Semesters`, `Curricula`
- `ClassRooms`, `Subjects`, `ActiveDays`
- `Teachers`, `TeacherSubjects`
- `Students`, `StudentClassRooms`, `ParentStudents`
- `Schedules`

### PPDB
- `PpdbRegistrations`, `PpdbDocuments`, `PpdbQuotas`
- `AppSettings` (Config NIS, dll)

### KBM & E-Learning
- `StudentAttendances`, `TeacherAttendances`
- `LearningMaterials`
- `QuestionBankItems`, `Exams`, `ExamQuestions`
- `ExamSessions`, `ExamAnswers`
- `ForumThreads`, `ForumReplies`
- `Extracurriculars`, `StudentExtracurriculars`

### Penilaian
- `GradeComponents`, `SubjectKkms`
- `Grades`, `SpiritualSocialGrades`

### Keuangan
- `BillingTypes`, `BillingTemplates`
- `StudentBillingOverrides`
- `Invoices`, `Payments`, `LateFeeConfigs`

### CMS
- `NewsCategories`, `News`
- `Sliders`, `Agendas`, `StaticPages`

---

## 5. Project Structure

Struktur folder mengikuti pola Clean Architecture yang disederhanakan (Layered Monolith):

```
BelajarNET/
├── Controllers/          # API Endpoints (V1)
├── Services/
│   ├── Interfaces/       # Abstractions
│   └── Implementations/  # Business Logic
├── Models/
│   ├── Entities/         # Database Tables
│   ├── DTOs/             # Data Transfer Objects (Request/Response)
│   └── Enums/            # Fixed values (UserRole, Gender, etc.)
├── Data/
│   ├── AppDbContext.cs   # DB Configuration
│   └── Configurations/   # Entity Type Configs (Fluent API)
├── Validators/           # FluentValidation Rules
├── Helpers/              # Utilities (FileStorage, Pagination, NIS Gen)
├── Middleware/           # Global Exception, Request Logging
├── BackgroundServices/   # Hosted Services (Billing Generator, Token Cleanup)
└── wwwroot/              # Static Files (Uploads)
```

---

## 6. Key Workflows

### Authentication
- **Login:** `POST /api/v1/auth/login` → Returns Access Token (30m) & Refresh Token (7d).
- **Logout:** Token dimasukkan ke Blacklist database.

### PPDB Flow
1. Calon siswa daftar (`POST /register`) → Upload Dokumen.
2. Admin verifikasi & seleksi (`PUT /status`).
3. Admin tempatkan siswa (`POST /place-student`) → Auto-create User & Student account + Generate NIS.

### Billing Flow
1. Admin setup `BillingTemplate` (misal: SPP Kelas 7 = Rp 500rb).
2. Background Service generate `Invoice` setiap tanggal 1 bulan baru.
3. Pembayaran dicatat (`POST /payments`), support cicilan (partial payment).
4. Denda dihitung otomatis jika melewati `DueDate`.

### CBT (Ujian Online) Flow
1. Guru buat Bank Soal (`QuestionBankItems`).
2. Guru buat Jadwal Ujian (`Exams`) & pilih soal.
3. Siswa mulai ujian (`POST /start`) → Soal & Opsi diacak (Shuffle).
4. Siswa jawab & submit → Nilai PG keluar otomatis.

---

## 7. API Documentation

Dokumentasi API tersedia secara interaktif melalui Scalar UI:
- **URL:** `http://localhost:5036/scalar/v1`
- **Alternative:** `http://localhost:5036/swagger` (Redirects to Scalar)
- **JSON Spec:** `http://localhost:5036/openapi/v1.json`

---

## 8. Deployment Notes

- **Environment:** Pastikan `appsettings.json` dikonfigurasi dengan benar (Connection Strings, JWT Secret).
- **Database:** Jalankan `dotnet ef database update` untuk apply migrasi.
- **Static Files:** Pastikan folder `wwwroot/uploads` memiliki permission write.
- **Background Tasks:** Pastikan aplikasi berjalan terus-menerus agar `BillingGeneratorService` dan `TokenCleanupService` bekerja.
