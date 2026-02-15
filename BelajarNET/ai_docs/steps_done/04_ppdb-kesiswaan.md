# 04 - PPDB & Kesiswaan (Phase 4)

**Tanggal**: 15 Februari 2026  
**Status**: ✅ COMPLETED  
**Sprint**: Phase 4 - PPDB & Kesiswaan

---

## 📋 Ringkasan

Phase 4 fokus pada implementasi modul PPDB (Penerimaan Peserta Didik Baru) dan Kesiswaan lengkap dengan pendaftaran online, pengelolaan dokumen, sistem kuota, penempatan siswa otomatis dengan generate NIS, manajemen data siswa, hubungan orang tua-siswa, dan ekstrakurikuler.

---

## 🎯 Tujuan Phase 4

- [x] Buat entities untuk PPDB dan Kesiswaan (8 entities)
- [x] Buat entity configurations untuk semua entities baru
- [x] Buat DTOs lengkap untuk PPDB, Student, ParentStudent, dan Extracurricular
- [x] Implementasi NisGenerator helper dengan 3 preset format
- [x] Buat service interfaces (5 interfaces)
- [x] Implementasi service classes dengan business logic lengkap
- [x] Buat FluentValidation validators untuk semua DTOs
- [x] Buat 4 controllers dengan endpoints lengkap
- [x] Update AppDbContext, AutoMapper, dan ServiceCollection
- [x] Create dan apply EF Core migration
- [x] Build dan test aplikasi

---

## 📦 Files Created/Modified

### Entities Created (8 files)

```
Models/Entities/
├── PpdbRegistration.cs          [CREATED]
├── PpdbDocument.cs               [CREATED]
├── PpdbQuota.cs                  [CREATED]
├── Student.cs                    [CREATED]
├── StudentClassRoom.cs           [CREATED]
├── ParentStudent.cs              [CREATED]
├── Extracurricular.cs            [CREATED]
└── StudentExtracurricular.cs     [CREATED]
```

### Entity Configurations Created (8 files)

```
Data/Configurations/
├── PpdbRegistrationConfiguration.cs      [CREATED]
├── PpdbDocumentConfiguration.cs          [CREATED]
├── PpdbQuotaConfiguration.cs             [CREATED]
├── StudentConfiguration.cs               [CREATED]
├── StudentClassRoomConfiguration.cs      [CREATED]
├── ParentStudentConfiguration.cs         [CREATED]
├── ExtracurricularConfiguration.cs       [CREATED]
└── StudentExtracurricularConfiguration.cs [CREATED]
```

### DTOs Created (16 files)

**PPDB DTOs:**
```
Models/DTOs/Ppdb/
├── RegisterPpdbRequest.cs           [CREATED]
├── PpdbRegistrationResponse.cs      [CREATED]
├── PpdbDocumentResponse.cs          [CREATED]
├── UpdatePpdbStatusRequest.cs       [CREATED]
├── CreatePpdbQuotaRequest.cs        [CREATED]
├── PpdbQuotaResponse.cs             [CREATED]
└── PlaceStudentRequest.cs           [CREATED]
```

**Student DTOs:**
```
Models/DTOs/Student/
├── StudentResponse.cs               [CREATED]
├── UpdateStudentRequest.cs          [CREATED]
├── AssignClassRequest.cs            [CREATED]
└── LinkParentStudentRequest.cs      [CREATED]
```

**Extracurricular DTOs:**
```
Models/DTOs/Extracurricular/
├── CreateExtracurricularRequest.cs       [CREATED]
├── UpdateExtracurricularRequest.cs       [CREATED]
├── ExtracurricularResponse.cs            [CREATED]
├── EnrollStudentRequest.cs               [CREATED]
└── UpdateExtracurricularGradeRequest.cs  [CREATED]
```

### Services Created (10 files)

**Interfaces:**
```
Services/Interfaces/
├── IPpdbService.cs                  [CREATED]
├── IPpdbQuotaService.cs             [CREATED]
├── IStudentService.cs               [CREATED]
├── IParentStudentService.cs         [CREATED]
└── IExtracurricularService.cs       [CREATED]
```

**Implementations:**
```
Services/Implementations/
├── PpdbService.cs                   [CREATED]
├── PpdbQuotaService.cs              [CREATED]
├── StudentService.cs                [CREATED]
├── ParentStudentService.cs          [CREATED]
└── ExtracurricularService.cs        [CREATED]
```

### Validators Created (5 files)

```
Validators/
├── RegisterPpdbRequestValidator.cs       [CREATED]
├── CreatePpdbQuotaRequestValidator.cs    [CREATED]
├── PlaceStudentRequestValidator.cs       [CREATED]
├── UpdateStudentRequestValidator.cs      [CREATED]
└── CreateExtracurricularRequestValidator.cs [CREATED]
```

### Controllers Created (4 files)

```
Controllers/V1/
├── PpdbController.cs                [CREATED]
├── StudentsController.cs            [CREATED]
├── ParentStudentsController.cs      [CREATED]
└── ExtracurricularsController.cs    [CREATED]
```

### Helpers Created (1 file)

```
Helpers/
└── NisGenerator.cs                  [CREATED]
```

### Modified Files (4 files)

```
Data/AppDbContext.cs                      [MODIFIED - Added 8 DbSets]
Mappings/AutoMapperProfile.cs             [MODIFIED - Added comment]
Extensions/ServiceCollectionExtensions.cs [MODIFIED - Registered 6 services]
BackgroundServices/SeedDataService.cs     [MODIFIED - Fixed query filter]
```

**Total Files Created**: 56 files  
**Total Files Modified**: 4 files

---

## 🗄️ Database Schema

### Migration Created

- **Migration Name**: `Phase4_PpdbKesiswaan`
- **Migration File**: `Migrations/20260215122722_Phase4_PpdbKesiswaan.cs`
- **Status**: ✅ Applied to database

### Tables Created (8 tables)

#### 1. PpdbRegistrations

```sql
CREATE TABLE `PpdbRegistrations` (
  `Id` char(36) NOT NULL,
  `AcademicYearId` char(36) NOT NULL,
  `RegistrationNumber` varchar(50) NOT NULL,
  `FullName` varchar(200) NOT NULL,
  `Gender` int(11) NOT NULL,
  `PlaceOfBirth` varchar(100) NOT NULL,
  `DateOfBirth` date NOT NULL,
  `Religion` varchar(50),
  `Address` varchar(500) NOT NULL,
  `Phone` varchar(20),
  `ParentName` varchar(200) NOT NULL,
  `ParentPhone` varchar(20) NOT NULL,
  `PreviousSchool` varchar(200),
  `Status` int(11) NOT NULL,
  `RejectionReason` varchar(500),
  `CreatedAt` datetime(6) NOT NULL,
  `CreatedBy` longtext,
  `UpdatedAt` datetime(6),
  `UpdatedBy` longtext,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletedAt` datetime(6),
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_PpdbRegistrations_RegistrationNumber` (`RegistrationNumber`),
  FOREIGN KEY (`AcademicYearId`) REFERENCES `AcademicYears` (`Id`) ON DELETE RESTRICT
);
```

**Business Logic:**
- Auto-generate nomor pendaftaran: `PPDB-{Tahun}-{Urutan:4}` (e.g., `PPDB-2026-0001`)
- Status flow: Registered → DocumentVerification → Selection → Accepted/Rejected → ReRegistered → Placed
- RejectionReason wajib diisi saat status = Rejected

#### 2. PpdbDocuments

```sql
CREATE TABLE `PpdbDocuments` (
  `Id` char(36) NOT NULL,
  `PpdbRegistrationId` char(36) NOT NULL,
  `DocumentType` varchar(100) NOT NULL,
  `FilePath` varchar(500) NOT NULL,
  `FileName` varchar(255) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `CreatedBy` longtext,
  `UpdatedAt` datetime(6),
  `UpdatedBy` longtext,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletedAt` datetime(6),
  PRIMARY KEY (`Id`),
  FOREIGN KEY (`PpdbRegistrationId`) REFERENCES `PpdbRegistrations` (`Id`) ON DELETE CASCADE
);
```

**Features:**
- Support multi-file upload per pendaftaran
- DocumentType: "AktaKelahiran", "Ijazah", "Foto", "KartuKeluarga", etc.
- Files disimpan di `wwwroot/uploads/ppdb-documents/`

#### 3. PpdbQuotas

```sql
CREATE TABLE `PpdbQuotas` (
  `Id` char(36) NOT NULL,
  `AcademicYearId` char(36) NOT NULL,
  `GradeLevel` int(11) NOT NULL,
  `QuotaPerGrade` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `CreatedBy` longtext,
  `UpdatedAt` datetime(6),
  `UpdatedBy` longtext,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletedAt` datetime(6),
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_PpdbQuotas_AcademicYearId_GradeLevel` (`AcademicYearId`, `GradeLevel`),
  FOREIGN KEY (`AcademicYearId`) REFERENCES `AcademicYears` (`Id`) ON DELETE RESTRICT
);
```

**Validation:**
- GradeLevel harus 7, 8, atau 9
- Satu tahun akademik + tingkat hanya boleh punya 1 kuota
- QuotaPerGrade max 500 siswa

#### 4. Students

```sql
CREATE TABLE `Students` (
  `Id` char(36) NOT NULL,
  `UserId` char(36) NOT NULL,
  `Nis` varchar(50) NOT NULL,
  `Nisn` varchar(50),
  `FullName` varchar(200) NOT NULL,
  `Gender` int(11) NOT NULL,
  `PlaceOfBirth` varchar(100),
  `DateOfBirth` date,
  `Religion` varchar(50),
  `Address` varchar(500),
  `Phone` varchar(20),
  `Email` varchar(256),
  `FatherName` varchar(200),
  `MotherName` varchar(200),
  `ParentOccupation` varchar(100),
  `ParentIncome` varchar(100),
  `PreviousSchool` varchar(200),
  `PhotoPath` varchar(500),
  `EnrollmentYear` int(11) NOT NULL,
  `Status` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `CreatedBy` longtext,
  `UpdatedAt` datetime(6),
  `UpdatedBy` longtext,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletedAt` datetime(6),
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_Students_UserId` (`UserId`),
  UNIQUE KEY `IX_Students_Nis` (`Nis`),
  UNIQUE KEY `IX_Students_Nisn` (`Nisn`) WHERE `Nisn` IS NOT NULL,
  FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
);
```

**Features:**
- One-to-one dengan ApplicationUser (role=Siswa)
- NIS auto-generated via NisGenerator helper (3 preset formats)
- NISN optional (nasional)
- StudentStatus: Active, Inactive, Alumni, DroppedOut

#### 5. StudentClassRooms

```sql
CREATE TABLE `StudentClassRooms` (
  `Id` char(36) NOT NULL,
  `StudentId` char(36) NOT NULL,
  `ClassRoomId` char(36) NOT NULL,
  `AcademicYearId` char(36) NOT NULL,
  `SemesterId` char(36) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_StudentClassRooms_StudentId_AcademicYearId_SemesterId` 
    (`StudentId`, `AcademicYearId`, `SemesterId`),
  FOREIGN KEY (`StudentId`) REFERENCES `Students` (`Id`) ON DELETE CASCADE,
  FOREIGN KEY (`ClassRoomId`) REFERENCES `ClassRooms` (`Id`) ON DELETE RESTRICT,
  FOREIGN KEY (`AcademicYearId`) REFERENCES `AcademicYears` (`Id`) ON DELETE RESTRICT,
  FOREIGN KEY (`SemesterId`) REFERENCES `Semesters` (`Id`) ON DELETE RESTRICT
);
```

**Business Logic:**
- Satu siswa hanya bisa di 1 kelas per tahun akademik per semester
- Unique constraint mencegah duplikasi penempatan
- Validasi kapasitas kelas saat assign

#### 6. ParentStudents (Junction Table)

```sql
CREATE TABLE `ParentStudents` (
  `ParentUserId` char(36) NOT NULL,
  `StudentId` char(36) NOT NULL,
  PRIMARY KEY (`ParentUserId`, `StudentId`),
  FOREIGN KEY (`ParentUserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE,
  FOREIGN KEY (`StudentId`) REFERENCES `Students` (`Id`) ON DELETE CASCADE
);
```

**Purpose:**
- Many-to-many: Parent ↔ Student
- Satu orang tua bisa punya banyak anak
- Satu anak bisa punya banyak wali (ayah, ibu, wali lain)

#### 7. Extracurriculars

```sql
CREATE TABLE `Extracurriculars` (
  `Id` char(36) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Description` varchar(500),
  `SupervisorTeacherId` char(36),
  `AcademicYearId` char(36) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `CreatedBy` longtext,
  `UpdatedAt` datetime(6),
  `UpdatedBy` longtext,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletedAt` datetime(6),
  PRIMARY KEY (`Id`),
  FOREIGN KEY (`SupervisorTeacherId`) REFERENCES `Teachers` (`Id`) ON DELETE SET NULL,
  FOREIGN KEY (`AcademicYearId`) REFERENCES `AcademicYears` (`Id`) ON DELETE RESTRICT
);
```

**Features:**
- Pembina ekstrakurikuler optional (bisa null)
- Terikat tahun akademik

#### 8. StudentExtracurriculars

```sql
CREATE TABLE `StudentExtracurriculars` (
  `Id` char(36) NOT NULL,
  `StudentId` char(36) NOT NULL,
  `ExtracurricularId` char(36) NOT NULL,
  `SemesterId` char(36) NOT NULL,
  `Grade` varchar(10),
  `Description` varchar(500),
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_StudentExtracurriculars_StudentId_ExtracurricularId_SemesterId`
    (`StudentId`, `ExtracurricularId`, `SemesterId`),
  FOREIGN KEY (`StudentId`) REFERENCES `Students` (`Id`) ON DELETE CASCADE,
  FOREIGN KEY (`ExtracurricularId`) REFERENCES `Extracurriculars` (`Id`) ON DELETE CASCADE,
  FOREIGN KEY (`SemesterId`) REFERENCES `Semesters` (`Id`) ON DELETE RESTRICT
);
```

**Grading:**
- Grade: "A", "B", "C", "D", "E" (predikat)
- Description: catatan narasi untuk raport

---

## 💡 Key Implementation Details

### 1. NIS Generator (3 Preset Formats)

**File:** `Helpers/NisGenerator.cs`

**Preset 1:** `{TahunMasuk}{Urutan:5}` → `202600001`
```csharp
var nis = await GeneratePreset1Async(enrollmentYear, ct);
// Output: "202600001", "202600002", ...
```

**Preset 2:** `{TahunMasuk}{Tingkat}{Urutan:4}` → `20267001`
```csharp
var nis = await GeneratePreset2Async(enrollmentYear, gradeLevel, ct);
// Output untuk kelas 7: "20267001", "20267002", ...
// Output untuk kelas 8: "20268001", "20268002", ...
```

**Preset 3:** `{Urutan:6}` → `000001`
```csharp
var nis = await GeneratePreset3Async(ct);
// Output: "000001", "000002", ...
```

**Configuration:**
- Preset ID disimpan di `AppSettings` table (key: "NisPreset")
- Default: Preset 1
- Admin bisa ubah via Settings API

### 2. PPDB Registration Flow

**Step 1: Public Registration (AllowAnonymous)**
```
POST /api/v1/ppdb/register
Content-Type: multipart/form-data

Fields:
- academicYearId, fullName, gender, dateOfBirth, etc.
- documents[] (IFormFile array)

Returns: RegistrationNumber (e.g., "PPDB-2026-0001")
```

**Step 2: Check Status (Public)**
```
GET /api/v1/ppdb/status?regNumber=PPDB-2026-0001

Returns: Current status + documents uploaded
```

**Step 3: Admin Update Status**
```
PUT /api/v1/ppdb/registrations/{id}/status
{
  "status": "Accepted",
  "rejectionReason": null
}
```

**Step 4: Place Student (Admin Only)**
```
POST /api/v1/ppdb/place-student
{
  "ppdbRegistrationId": "guid",
  "classRoomId": "guid",
  "username": "siswa001",
  "email": "siswa001@school.local",
  "password": "Siswa@123456",
  "nisn": "0051234567"
}

Process:
1. Validate status = ReRegistered
2. Check class capacity
3. Create ApplicationUser (role=Siswa)
4. Generate NIS via NisGenerator
5. Create Student record
6. Create StudentClassRoom assignment
7. Update PPDB status = Placed
```

### 3. Quota Validation

**On Accept Student:**
```csharp
var quota = await _context.PpdbQuotas
    .FirstOrDefaultAsync(x =>
        x.AcademicYearId == academicYearId &&
        x.GradeLevel == targetGradeLevel, ct);

var currentAccepted = await _context.PpdbRegistrations
    .CountAsync(x =>
        x.AcademicYearId == academicYearId &&
        x.Status == PpdbStatus.Accepted, ct);

if (currentAccepted >= quota.QuotaPerGrade)
    throw new ConflictException("Kuota pendaftaran sudah penuh");
```

**On Place Student:**
```csharp
var currentCount = await _context.StudentClassRooms
    .CountAsync(x => x.ClassRoomId == classRoomId, ct);

if (currentCount >= classRoom.Capacity)
    throw new ConflictException($"Kelas sudah penuh (kapasitas {classRoom.Capacity} siswa)");
```

### 4. Parent-Student Linking

**Link Parent to Student:**
```csharp
POST /api/v1/parent-students
{
  "parentUserId": "guid",
  "studentId": "guid"
}

Validation:
- parentUserId harus role = OrangTua
- Tidak boleh duplikat link
```

**Get Children by Parent:**
```csharp
GET /api/v1/parent-students/{parentId}/children

Authorization:
- Admin: akses semua
- OrangTua: hanya akses anak sendiri
```

### 5. Extracurricular Grading

**Enroll Student:**
```csharp
POST /api/v1/extracurriculars/enroll
{
  "studentId": "guid",
  "extracurricularId": "guid",
  "semesterId": "guid"
}
```

**Update Grade:**
```csharp
PUT /api/v1/extracurriculars/grades/{studentExtracurricularId}
{
  "grade": "B",
  "description": "Aktif mengikuti kegiatan pramuka"
}
```

---

## 🚀 API Endpoints Summary

### PPDB Endpoints (9 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/v1/ppdb/register` | Public | Submit pendaftaran + upload dokumen |
| GET | `/api/v1/ppdb/status` | Public | Cek status by registration number |
| GET | `/api/v1/ppdb/registrations` | Admin | List semua pendaftar (paginated) |
| GET | `/api/v1/ppdb/registrations/{id}` | Admin | Detail pendaftaran |
| PUT | `/api/v1/ppdb/registrations/{id}/status` | Admin | Update status pendaftaran |
| POST | `/api/v1/ppdb/place-student` | Admin | Tempatkan siswa ke kelas + generate NIS |
| GET | `/api/v1/ppdb/quotas` | Admin | List kuota per tingkat |
| POST | `/api/v1/ppdb/quotas` | Admin | Create kuota |
| PUT | `/api/v1/ppdb/quotas/{id}` | Admin | Update kuota |

### Students Endpoints (4 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/students` | Admin, Guru | List students (paginated, searchable) |
| GET | `/api/v1/students/{id}` | Any | Get student detail |
| PUT | `/api/v1/students/{id}` | Admin | Update student profile |
| POST | `/api/v1/students/assign-class` | Admin | Assign student to class |

### Parent-Student Endpoints (3 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/v1/parent-students` | Admin | Link parent to student |
| DELETE | `/api/v1/parent-students` | Admin | Unlink parent from student |
| GET | `/api/v1/parent-students/{parentId}/children` | Admin, OrangTua(self) | Get children list |

### Extracurricular Endpoints (7 endpoints)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/extracurriculars` | Any | List ekstrakurikuler (paginated) |
| GET | `/api/v1/extracurriculars/{id}` | Any | Get detail |
| POST | `/api/v1/extracurriculars` | Admin | Create ekstrakurikuler |
| PUT | `/api/v1/extracurriculars/{id}` | Admin | Update |
| DELETE | `/api/v1/extracurriculars/{id}` | Admin | Delete |
| POST | `/api/v1/extracurriculars/enroll` | Admin, Guru | Enroll student |
| PUT | `/api/v1/extracurriculars/grades/{id}` | Admin, Guru | Update grade |

**Total Endpoints Phase 4**: 23 endpoints

---

## 📈 Statistics

| Metric | Count |
|--------|-------|
| Total Files Created | 56 |
| Total Files Modified | 4 |
| Entities Created | 8 |
| Entity Configurations | 8 |
| DTOs Created | 16 |
| Services Created | 10 (5 interfaces + 5 implementations) |
| Validators Created | 5 |
| Controllers Created | 4 |
| Helpers Created | 1 (NisGenerator) |
| Database Tables Created | 8 |
| API Endpoints Created | 23 |
| Lines of Code (estimated) | 3000+ |

---

## ✅ Build Status

```
✅ Build (Debug): SUCCESS (0 errors, 0 warnings)
✅ Build (Release): SUCCESS (0 errors, 0 warnings)
✅ Migration created: Phase4_PpdbKesiswaan
✅ Migration applied to database
✅ All services registered
✅ All controllers created
✅ All validators configured
```

---

## 🧪 Validation Rules Summary

### RegisterPpdbRequest

| Field | Rules |
|---|---|
| FullName | Required, Min 3, Max 200 |
| PlaceOfBirth | Required, Max 100 |
| DateOfBirth | Required, Age 10-18 years |
| Address | Required, Max 500 |
| ParentName | Required, Max 200 |
| ParentPhone | Required, Valid phone format |

### PlaceStudentRequest

| Field | Rules |
|---|---|
| Username | Required, Min 3, Max 256, Alphanumeric + `._-` |
| Email | Required, Valid email, Max 256 |
| Password | Required, Min 8, 1 upper, 1 lower, 1 digit |

### CreatePpdbQuotaRequest

| Field | Rules |
|---|---|
| GradeLevel | Must be 7, 8, or 9 |
| QuotaPerGrade | > 0, ≤ 500 |

---

## 🔜 Next Steps (Phase 5)

Phase 4 selesai 100%. Ready untuk **Phase 5: KBM - Absensi**

### Phase 5 Scope:
1. **Student Attendance** - Batch input per pertemuan, rekap kehadiran
2. **Teacher Attendance** - Check-in/out dengan foto upload
3. **Attendance Recap** - Summary per siswa, per kelas, per semester
4. **Integration** - Attendance linked to Schedule

---

## 📝 Notes

- Public endpoint `/api/v1/ppdb/register` tidak butuh authentication
- File upload menggunakan `multipart/form-data`
- NIS auto-generated saat placement (tidak bisa manual)
- ParentStudent many-to-many mendukung multiple wali per siswa
- StudentClassRoom unique per semester (siswa hanya bisa di 1 kelas)
- Extracurricular grading: A/B/C/D/E + deskripsi narasi
- Soft delete diterapkan di semua entities (kecuali junction tables)
- Audit trail otomatis untuk CreatedAt, UpdatedAt, CreatedBy, UpdatedBy

---

**Dokumentasi dibuat oleh**: AI Assistant  
**Tanggal**: 15 Februari 2026  
**Versi**: 1.0
