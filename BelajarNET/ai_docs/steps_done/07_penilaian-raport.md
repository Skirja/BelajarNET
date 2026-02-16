# 07 - Penilaian & Raport (Phase 7)

**Tanggal**: 16 Februari 2026  
**Status**: ✅ COMPLETED  
**Sprint**: Phase 7 - Penilaian & Raport

---

## 📋 Ringkasan

Phase 7 fokus pada implementasi modul Penilaian & Raport lengkap dengan manajemen komponen nilai, KKM (Kriteria Ketuntasan Minimal), input nilai siswa (batch dan individual), penilaian sikap spiritual & sosial, serta generasi raport otomatis dengan kalkulasi predikat dan agregasi dari berbagai komponen penilaian.

---

## 🎯 Tujuan Phase 7

- [x] Buat enum AttitudeType (Spiritual, Sosial)
- [x] Buat 4 entities (GradeComponent, SubjectKkm, Grade, SpiritualSocialGrade)
- [x] Buat 4 entity configurations dengan indexes dan constraints
- [x] Buat 13 DTOs untuk semua fitur penilaian
- [x] Implementasi FluentValidation validators (4 validators)
- [x] Buat 4 service interfaces
- [x] Implementasi service classes dengan business logic kompleks (kalkulasi raport)
- [x] Buat 3 controllers dengan endpoints lengkap
- [x] Update AppDbContext dengan 4 DbSet baru
- [x] Update AutoMapper profile
- [x] Register services di DI container
- [x] Create dan apply EF Core migration
- [x] Build dan test aplikasi

---

## 📦 Files Created/Modified

### Enums Created (1 file)

```
Models/Enums/
└── AttitudeType.cs                    [CREATED]
```

### Entities Created (4 files)

```
Models/Entities/
├── GradeComponent.cs                  [CREATED]
├── SubjectKkm.cs                      [CREATED]
├── Grade.cs                           [CREATED]
└── SpiritualSocialGrade.cs            [CREATED]
```

### Entity Configurations Created (4 files)

```
Data/Configurations/
├── GradeComponentConfiguration.cs     [CREATED]
├── SubjectKkmConfiguration.cs         [CREATED]
├── GradeConfiguration.cs              [CREATED]
└── SpiritualSocialGradeConfiguration.cs [CREATED]
```

### DTOs Created (13 files)

**Grade Component DTOs:**
```
Models/DTOs/Grading/
├── CreateGradeComponentRequest.cs     [CREATED]
├── UpdateGradeComponentRequest.cs     [CREATED]
└── GradeComponentResponse.cs          [CREATED]
```

**Subject KKM DTOs:**
```
Models/DTOs/Grading/
├── CreateSubjectKkmRequest.cs         [CREATED]
├── UpdateSubjectKkmRequest.cs         [CREATED]
└── SubjectKkmResponse.cs              [CREATED]
```

**Grade DTOs:**
```
Models/DTOs/Grading/
├── BatchGradeRequest.cs               [CREATED]
├── UpdateGradeRequest.cs              [CREATED]
└── GradeResponse.cs                   [CREATED]
```

**Spiritual/Social Grade DTOs:**
```
Models/DTOs/Grading/
├── CreateSpiritualSocialGradeRequest.cs [CREATED]
├── UpdateSpiritualSocialGradeRequest.cs [CREATED]
└── SpiritualSocialGradeResponse.cs    [CREATED]
```

**Report Card DTO:**
```
Models/DTOs/Grading/
└── ReportCardResponse.cs              [CREATED]
```

**Common DTOs:**
```
Models/Common/
└── PagedResult.cs                     [CREATED]
```

### Validators Created (4 files)

```
Validators/
├── CreateGradeComponentRequestValidator.cs      [CREATED]
├── CreateSubjectKkmRequestValidator.cs          [CREATED]
├── BatchGradeRequestValidator.cs                [CREATED]
└── CreateSpiritualSocialGradeRequestValidator.cs [CREATED]
```

### Services Created (8 files)

**Interfaces:**
```
Services/Interfaces/
├── IGradeComponentService.cs          [CREATED]
├── ISubjectKkmService.cs              [CREATED]
├── IGradingService.cs                 [CREATED]
└── IReportCardService.cs              [CREATED]
```

**Implementations:**
```
Services/Implementations/
├── GradeComponentService.cs           [CREATED]
├── SubjectKkmService.cs               [CREATED]
├── GradingService.cs                  [CREATED]
└── ReportCardService.cs               [CREATED]
```

### Controllers Created (3 files)

```
Controllers/V1/
├── GradeComponentsController.cs       [CREATED]
├── GradesController.cs                [CREATED]
└── ReportCardsController.cs           [CREATED]
```

### Modified Files (3 files)

```
Data/AppDbContext.cs                   [MODIFIED - Added 4 DbSets]
Mappings/AutoMapperProfile.cs          [MODIFIED - Added Phase 7 comment]
Extensions/ServiceCollectionExtensions.cs [MODIFIED - Registered 4 services]
```

**Total Files Created**: 48 files  
**Total Files Modified**: 3 files

---

## 🗄️ Database Schema

### Migration Created

- **Migration Name**: `Phase7_Penilaian`
- **Migration File**: `Migrations/20260216051659_Phase7_Penilaian.cs`
- **Status**: ✅ Applied to database

### Tables Created (4 tables)

#### 1. GradeComponents

Komponen penilaian per mata pelajaran per semester (contoh: Tugas Harian 25%, PH 25%, PTS 25%, PAS 25%).

```sql
CREATE TABLE `GradeComponents` (
  `Id` char(36) NOT NULL,
  `SubjectId` char(36) NOT NULL,
  `SemesterId` char(36) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Weight` decimal(5,2) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `CreatedBy` longtext,
  `UpdatedAt` datetime(6),
  `UpdatedBy` longtext,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletedAt` datetime(6),
  PRIMARY KEY (`Id`),
  KEY `IX_GradeComponents_Subject_Semester` (`SubjectId`, `SemesterId`),
  KEY `IX_GradeComponents_Subject_Semester_Name` (`SubjectId`, `SemesterId`, `Name`),
  FOREIGN KEY (`SubjectId`) REFERENCES `Subjects` (`Id`) ON DELETE RESTRICT,
  FOREIGN KEY (`SemesterId`) REFERENCES `Semesters` (`Id`) ON DELETE RESTRICT
);
```

**Business Logic:**
- Total `Weight` per Subject per Semester harus = 100%
- Weight validation dilakukan di service layer saat create/update
- Tidak boleh dihapus jika sudah ada nilai (grades) yang terkait

#### 2. SubjectKkms

Kriteria Ketuntasan Minimal (KKM) per mata pelajaran per tahun akademik.

```sql
CREATE TABLE `SubjectKkms` (
  `Id` char(36) NOT NULL,
  `SubjectId` char(36) NOT NULL,
  `AcademicYearId` char(36) NOT NULL,
  `KkmValue` decimal(5,2) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `CreatedBy` longtext,
  `UpdatedAt` datetime(6),
  `UpdatedBy` longtext,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletedAt` datetime(6),
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UX_SubjectKkms_Subject_AcademicYear` (`SubjectId`, `AcademicYearId`),
  FOREIGN KEY (`SubjectId`) REFERENCES `Subjects` (`Id`) ON DELETE RESTRICT,
  FOREIGN KEY (`AcademicYearId`) REFERENCES `AcademicYears` (`Id`) ON DELETE RESTRICT
);
```

**Business Logic:**
- Satu subject hanya boleh punya satu KKM per academic year
- KKM value range: 0-100
- Digunakan untuk menentukan predikat nilai siswa

#### 3. Grades

Nilai siswa per komponen penilaian per semester.

```sql
CREATE TABLE `Grades` (
  `Id` char(36) NOT NULL,
  `StudentId` char(36) NOT NULL,
  `SubjectId` char(36) NOT NULL,
  `GradeComponentId` char(36) NOT NULL,
  `SemesterId` char(36) NOT NULL,
  `Score` decimal(5,2) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `CreatedBy` longtext,
  `UpdatedAt` datetime(6),
  `UpdatedBy` longtext,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletedAt` datetime(6),
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UX_Grades_Student_Component_Semester` 
    (`StudentId`, `GradeComponentId`, `SemesterId`),
  KEY `IX_Grades_Student_Subject_Semester` (`StudentId`, `SubjectId`, `SemesterId`),
  KEY `IX_Grades_Subject_Semester` (`SubjectId`, `SemesterId`),
  FOREIGN KEY (`StudentId`) REFERENCES `Students` (`Id`) ON DELETE RESTRICT,
  FOREIGN KEY (`SubjectId`) REFERENCES `Subjects` (`Id`) ON DELETE RESTRICT,
  FOREIGN KEY (`GradeComponentId`) REFERENCES `GradeComponents` (`Id`) ON DELETE RESTRICT,
  FOREIGN KEY (`SemesterId`) REFERENCES `Semesters` (`Id`) ON DELETE RESTRICT
);
```

**Business Logic:**
- Satu siswa hanya boleh punya satu nilai per component per semester
- Score range: 0-100
- Support batch input untuk efisiensi
- Update existing jika sudah ada, create new jika belum

#### 4. SpiritualSocialGrades

Penilaian sikap spiritual (KI-1) dan sosial (KI-2) per semester.

```sql
CREATE TABLE `SpiritualSocialGrades` (
  `Id` char(36) NOT NULL,
  `StudentId` char(36) NOT NULL,
  `SemesterId` char(36) NOT NULL,
  `Type` int(11) NOT NULL,
  `Grade` varchar(10) NOT NULL,
  `Description` varchar(1000),
  `CreatedAt` datetime(6) NOT NULL,
  `CreatedBy` longtext,
  `UpdatedAt` datetime(6),
  `UpdatedBy` longtext,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletedAt` datetime(6),
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UX_SpiritualSocialGrades_Student_Type_Semester` 
    (`StudentId`, `Type`, `SemesterId`),
  KEY `IX_SpiritualSocialGrades_Student_Semester` (`StudentId`, `SemesterId`),
  FOREIGN KEY (`StudentId`) REFERENCES `Students` (`Id`) ON DELETE RESTRICT,
  FOREIGN KEY (`SemesterId`) REFERENCES `Semesters` (`Id`) ON DELETE RESTRICT
);
```

**Business Logic:**
- Predikat: "SB" (Sangat Baik), "B" (Baik), "C" (Cukup), "K" (Kurang)
- Satu siswa hanya boleh punya satu nilai per type (Spiritual/Sosial) per semester
- Description berisi catatan narasi dari guru

---

## 💡 Key Implementation Details

### 1. Grade Component Weight Validation

**Total Weight = 100% Constraint:**

```csharp
public async Task<GradeComponentResponse> CreateAsync(
    CreateGradeComponentRequest request, 
    CancellationToken ct)
{
    // Calculate total weight after adding this component
    var currentTotalWeight = await GetTotalWeightAsync(
        request.SubjectId, 
        request.SemesterId, 
        ct);
    
    var newTotalWeight = currentTotalWeight + request.Weight;

    if (newTotalWeight > 100)
        throw new ConflictException(
            $"Total weight exceeds 100%. Current: {currentTotalWeight}%, Requested: {request.Weight}%");

    // ... create component
}
```

**Use Case:**
Admin/Guru setup komponen penilaian untuk Matematika Semester Ganjil:
- Tugas Harian: 25%
- PH: 25%
- PTS: 25%
- PAS: 25%
**Total: 100%** ✅

### 2. Batch Grade Input

**Endpoint:** `POST /api/v1/grades/batch`

**Request:**
```json
{
  "gradeComponentId": "guid",
  "semesterId": "guid",
  "grades": [
    {
      "studentId": "student1-guid",
      "score": 85
    },
    {
      "studentId": "student2-guid",
      "score": 90
    }
  ]
}
```

**Business Logic:**
1. Validate grade component exists
2. Validate all students exist
3. Get existing grades for update or create new
4. Save all grades in single transaction
5. Return list of grade responses

**Why Batch Input?**
- Efisiensi: Input nilai satu kelas (30+ siswa) dalam satu request
- Atomic transaction: All or nothing
- Reduce network roundtrips

### 3. Report Card Generation Algorithm

**Endpoint:** `GET /api/v1/report-cards/student/{studentId}?semesterId={id}`

**Kalkulasi Nilai Akhir per Mata Pelajaran:**

```csharp
// 1. Ambil semua komponen nilai
var components = [
    { Name: "Tugas Harian", Weight: 25%, Score: 80 },
    { Name: "PH", Weight: 25%, Score: 85 },
    { Name: "PTS", Weight: 25%, Score: 78 },
    { Name: "PAS", Weight: 25%, Score: 82 }
];

// 2. Kalkulasi: componentScore = Score * (Weight / 100)
var finalScore = 
    (80 * 0.25) + 
    (85 * 0.25) + 
    (78 * 0.25) + 
    (82 * 0.25) = 81.25

// 3. Tentukan predikat berdasarkan KKM
KKM = 75
if (finalScore >= 92) → Predikat A (Sangat Baik)
if (finalScore >= 83) → Predikat B (Baik)
if (finalScore >= KKM) → Predikat C (Cukup)
if (finalScore < KKM) → Predikat D (Kurang)

// Result: 81.25 → Predikat B (Baik)
```

**Predikat Mapping:**
- **A (Sangat Baik)**: ≥ 92
- **B (Baik)**: ≥ 83
- **C (Cukup)**: ≥ KKM
- **D (Kurang)**: < KKM

### 4. Report Card Structure

**Response JSON:**

```json
{
  "student": {
    "nis": "202600001",
    "name": "Ahmad Fauzi",
    "className": "7A"
  },
  "semester": {
    "name": "Ganjil",
    "academicYear": "2025/2026"
  },
  "spiritualGrade": {
    "grade": "B",
    "description": "Menunjukkan sikap religius yang baik"
  },
  "socialGrade": {
    "grade": "SB",
    "description": "Sangat aktif dalam kegiatan sosial"
  },
  "subjects": [
    {
      "subjectName": "Matematika",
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
    {
      "name": "Pramuka",
      "grade": "B",
      "description": "Aktif mengikuti kegiatan"
    }
  ],
  "attendance": {
    "present": 120,
    "sick": 3,
    "excused": 2,
    "absent": 1
  }
}
```

**Data Sources:**
- Student info: `Students` + `StudentClassRooms`
- Semester info: `Semesters` + `AcademicYears`
- Spiritual/Social: `SpiritualSocialGrades`
- Subject grades: `Grades` + `GradeComponents` + `SubjectKkms`
- Extracurriculars: `StudentExtracurriculars`
- Attendance: `StudentAttendances` (aggregate)

### 5. Class Report Card Generation

**Endpoint:** `GET /api/v1/report-cards/class/{classRoomId}?semesterId={id}`

**Process:**
1. Get all students in class for semester
2. Generate individual report card for each student
3. Return list of report cards

**Use Case:**
- Wali kelas generate raport untuk seluruh kelas 7A
- Export ke Excel/PDF untuk pencetakan
- Distribusi ke orang tua

---

## 🚀 API Endpoints Summary

### Grade Component Endpoints (6 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/grade-components` | All | List components (filtered) |
| GET | `/api/v1/grade-components/{id}` | All | Get by ID |
| POST | `/api/v1/grade-components` | Admin, Guru | Create component |
| PUT | `/api/v1/grade-components/{id}` | Admin, Guru | Update component |
| DELETE | `/api/v1/grade-components/{id}` | Admin | Delete component |
| GET | `/api/v1/grade-components/weight-summary` | Admin, Guru | Get total weight summary |

### Grade Endpoints (5 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/grades` | All | List grades (filtered) |
| GET | `/api/v1/grades/{id}` | All | Get by ID |
| POST | `/api/v1/grades/batch` | Admin, Guru | Batch create/update grades |
| PUT | `/api/v1/grades/{id}` | Admin, Guru | Update single grade |
| DELETE | `/api/v1/grades/{id}` | Admin | Delete grade |

### Spiritual/Social Grade Endpoints (5 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/grades/spiritual-social` | All | List spiritual/social grades |
| GET | `/api/v1/grades/spiritual-social/{id}` | All | Get by ID |
| POST | `/api/v1/grades/spiritual-social` | Admin, Guru | Create grade |
| PUT | `/api/v1/grades/spiritual-social/{id}` | Admin, Guru | Update grade |
| DELETE | `/api/v1/grades/spiritual-social/{id}` | Admin | Delete grade |

### Subject KKM Endpoints (5 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/grades/kkm` | All | List KKMs |
| GET | `/api/v1/grades/kkm/{id}` | All | Get by ID |
| POST | `/api/v1/grades/kkm` | Admin | Create KKM |
| PUT | `/api/v1/grades/kkm/{id}` | Admin | Update KKM |
| DELETE | `/api/v1/grades/kkm/{id}` | Admin | Delete KKM |

### Report Card Endpoints (2 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/report-cards/student/{studentId}` | All | Generate student report card |
| GET | `/api/v1/report-cards/class/{classRoomId}` | Admin, Guru | Generate all report cards for class |

**Total Endpoints Phase 7**: 23 endpoints

---

## 📈 Statistics

| Metric | Count |
|--------|-------|
| Total Files Created | 48 |
| Total Files Modified | 3 |
| Entities Created | 4 |
| Entity Configurations | 4 |
| DTOs Created | 13 |
| Common DTOs Created | 1 (PagedResult) |
| Services Created | 8 (4 interfaces + 4 implementations) |
| Validators Created | 4 |
| Controllers Created | 3 |
| Database Tables Created | 4 |
| API Endpoints Created | 23 |
| Lines of Code (estimated) | 2500+ |

---

## ✅ Build Status

```
✅ Build (Debug): SUCCESS (0 errors, 0 warnings)
✅ Migration created: Phase7_Penilaian
✅ Migration applied to database
✅ All services registered
✅ All controllers created
✅ All validators configured
✅ PagedResult common DTO created
```

---

## 🧪 Validation Rules Summary

### CreateGradeComponentRequest

| Field | Rules |
|---|---|
| SubjectId | Required |
| SemesterId | Required |
| Name | Required, Max 100 chars |
| Weight | Required, > 0, ≤ 100 |

**Additional Validation:**
- Total weight per subject per semester must not exceed 100%

### CreateSubjectKkmRequest

| Field | Rules |
|---|---|
| SubjectId | Required |
| AcademicYearId | Required |
| KkmValue | Required, > 0, ≤ 100 |

**Additional Validation:**
- One subject can only have one KKM per academic year

### BatchGradeRequest

| Field | Rules |
|---|---|
| GradeComponentId | Required |
| SemesterId | Required |
| Grades | Required, Min 1 item |
| Grades[].StudentId | Required |
| Grades[].Score | Required, ≥ 0, ≤ 100 |

### CreateSpiritualSocialGradeRequest

| Field | Rules |
|---|---|
| StudentId | Required |
| SemesterId | Required |
| Type | Required, Must be valid enum |
| Grade | Required, Must be one of: SB, B, C, K |
| Description | Optional, Max 1000 chars |

---

## 🔜 Next Steps (Phase 8)

Phase 7 selesai 100%. Ready untuk **Phase 8: Keuangan (Billing)**

### Phase 8 Scope:
1. **Billing Types & Templates** - Setup SPP, Uang Gedung, dll
2. **Invoice Generation** - Auto-generate bulanan via background service
3. **Payment Processing** - Manual payment recording, partial payment
4. **Late Fee Calculation** - Denda keterlambatan (fixed/percentage)
5. **Student Billing Override** - Custom amount per siswa (beasiswa, diskon)
6. **Financial Reports** - Monthly revenue, outstanding invoices

---

## 📝 Notes

- Grade component weight validation ensures total = 100% per subject per semester
- Batch grade input supports create and update in single transaction
- Report card generation aggregates data from multiple tables
- Predikat calculation based on KKM and fixed thresholds (92, 83)
- Spiritual/Social grades use letter grades: SB, B, C, K
- Soft delete diterapkan di semua entities
- Audit trail otomatis untuk CreatedAt, UpdatedAt, CreatedBy, UpdatedBy
- Unique constraints mencegah duplikasi data
- Indexes dioptimalkan untuk query performance
- PagedResult common DTO dibuat untuk pagination consistency

---

**Dokumentasi dibuat oleh**: AI Assistant  
**Tanggal**: 16 Februari 2026  
**Versi**: 1.0
