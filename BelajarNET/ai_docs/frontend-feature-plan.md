# Frontend Feature & Page Plan — BelajarNET (Vue 3 + Vite)

Dokumen ini berisi daftar lengkap halaman (pages), fitur-fitur antarmuka (UI), dan alur (flow) penggunaan Frontend aplikasi BelajarNET. Tech stack: **Vue 3 + Vite + Pinia + Vue Router + Axios + Tailwind CSS**.

---

## Tech Stack Frontend

| Component | Technology | Purpose |
|-----------|------------|---------|
| **Framework** | Vue 3 (Composition API) | UI framework |
| **Build Tool** | Vite | Fast development & build |
| **State Management** | Pinia | Global state (auth, user, cache) |
| **Routing** | Vue Router 4 | SPA navigation |
| **HTTP Client** | Axios | API communication |
| **Styling** | Tailwind CSS | Utility-first CSS |
| **Icons** | Lucide Vue / Heroicons | Icon library |
| **Charts** | Chart.js / ApexCharts | Dashboard statistics |
| **Rich Text** | Quill.js / TinyMCE | WYSIWYG editor |
| **File Upload** | Dropzone.js | Drag & drop upload |
| **PDF Viewer** | vue-pdf | Display PDF documents |
| **Notifications** | vue-toastification | Toast notifications |
| **Date Picker** | vue-datepicker | Date/time selection |
| **Select** | vue-multiselect | Advanced dropdown |

---

## Project Structure

```
src/
├── api/                    # Axios instances & API endpoints
│   ├── axios.js
│   ├── auth.js
│   ├── academic.js
│   ├── ppdb.js
│   ├── attendance.js
│   ├── elearning.js
│   ├── grading.js
│   ├── finance.js
│   ├── cms.js
│   └── export.js
├── assets/                 # Static assets (images, fonts)
├── components/             # Reusable Vue components
│   ├── common/            # Shared components
│   │   ├── DataTable.vue
│   │   ├── Pagination.vue
│   │   ├── SearchFilter.vue
│   │   ├── FileUploader.vue
│   │   ├── RichTextEditor.vue
│   │   ├── ConfirmDialog.vue
│   │   └── LoadingSpinner.vue
│   ├── layout/            # Layout components
│   │   ├── PublicLayout.vue
│   │   ├── AdminLayout.vue
│   │   ├── Sidebar.vue
│   │   ├── Navbar.vue
│   │   └── Footer.vue
│   ├── charts/            # Chart components
│   └── forms/             # Form components
├── composables/           # Vue composables
│   ├── useAuth.js
│   ├── useApi.js
│   ├── usePagination.js
│   ├── useToast.js
│   └── usePermission.js
├── router/                # Vue Router
│   └── index.js
├── stores/                # Pinia stores
│   ├── auth.js
│   ├── user.js
│   ├── academic.js
│   └── notifications.js
├── views/                 # Page components
│   ├── public/           # Public pages
│   ├── auth/             # Authentication pages
│   ├── admin/            # Admin pages
│   ├── teacher/          # Teacher pages
│   ├── student/          # Student pages
│   └── parent/           # Parent pages
├── utils/                 # Utility functions
│   ├── constants.js
│   ├── helpers.js
│   └── formatters.js
├── App.vue
└── main.js
```

---

## 1. Public Area (Tanpa Login)

### 1.1 Landing Page (/)
**Layout:** PublicLayout dengan Navbar, Footer
**Features:**
- Hero carousel/slider (fetch dari /public/sliders)
- Grid berita terbaru (6 item dari /public/news)
- List agenda mendatang (5 item dari /public/agendas)
- Quick stats: Jumlah Siswa, Guru, Kelas
- CTA buttons: Daftar PPDB, Login

**Flow:**
1. Mount → Fetch sliders, news, agendas, stats
2. Render hero slider dengan auto-play
3. Click berita → navigate ke /news/:slug
4. Click agenda → navigate ke /agenda
5. Click PPDB → navigate ke /ppdb/register

### 1.2 News List Page (/news)
**Features:**
- Filter by kategori (dropdown)
- Search by keyword
- Pagination (10 per page)
- Card layout: image, title, excerpt, date

**API Integration:**
- GET /public/news-categories
- GET /public/news?page={n}&category={id}&search={q}

**Flow:**
1. Load categories → populate filter dropdown
2. Load news with default params
3. Change filter/search → reload with new params
4. Click card → navigate to detail

### 1.3 News Detail Page (/news/:slug)
**Features:**
- Breadcrumb navigation
- Featured image header
- Rich text content (HTML render)
- Author, date, category meta
- Related news section

**API Integration:**
- GET /public/news/:slug

**Flow:**
1. Get slug from route param
2. Fetch detail → render content
3. Show loading state while fetching

### 1.4 Static Page (/page/:slug)
**Features:**
- Dynamic content render
- Predefined slugs: tentang-kami, visi-misi, kontak, fasilitas

**API Integration:**
- GET /public/pages/:slug

### 1.5 Agenda List Page (/agenda)
**Features:**
- Calendar view / List view toggle
- Filter by category
- Upcoming events highlight

**API Integration:**
- GET /public/agendas?limit=50

---

## 2. PPDB Module (Public)

### 2.1 PPDB Registration Page (/ppdb/register)
**Features:**
- Multi-step form wizard
- Step 1: Data Diri (nama, gender, TTL, agama, alamat)
- Step 2: Data Orang Tua (nama, pekerjaan, no HP)
- Step 3: Upload Dokumen (multiple file upload)
  - Akta Kelahiran
  - Kartu Keluarga
  - Ijazah/SKL
  - Foto 3x4
- Step 4: Review & Submit
- Registration number display after success

**Validation:**
- Required field validation
- Phone number format
- File type validation (PDF, JPG, PNG)
- File size max 5MB

**API Integration:**
- POST /ppdb/register (multipart/form-data)

**Flow:**
1. User fill step 1 → Next
2. Fill step 2 → Next
3. Upload documents → Next
4. Review all data → Submit
5. Show success modal with registration number
6. Option to print/save registration proof

### 2.2 Check Status Page (/ppdb/status)
**Features:**
- Input registration number
- Status display with visual timeline
- Document verification status
- Result: Accepted/Rejected with reason

**API Integration:**
- GET /ppdb/status?regNumber={no}

**Flow:**
1. Input registration number → Submit
2. Show loading state
3. Display status card with timeline
4. If accepted: show next steps info

---

## 3. Authentication Module

### 3.1 Login Page (/login)
**Features:**
- Username & password inputs
- Show/hide password toggle
- Remember me checkbox
- Error message display
- Role-based redirect after login

**API Integration:**
- POST /auth/login
- Store tokens in localStorage/httpOnly cookie

**Flow:**
1. Input credentials → Submit
2. Validate → Call API
3. Success: Store tokens, fetch user profile
4. Redirect based on role:
   - Admin → /admin/dashboard
   - Guru → /teacher/dashboard
   - Siswa → /student/dashboard
   - OrangTua → /parent/dashboard

### 3.2 Change Password (Modal/Page)
**Features:**
- Current password
- New password with strength indicator
- Confirm password
- Password policy hint

**API Integration:**
- POST /auth/change-password

---

## 4. Admin Portal

### Layout: AdminLayout
- Collapsible sidebar navigation
- Top navbar with user menu
- Notification bell
- Breadcrumb

### 4.1 Dashboard (/admin/dashboard)
**Features:**
- Stat cards (Siswa, Guru, Kelas, Pending Invoice)
- Charts: Enrollment trend, Payment status
- Quick actions: Generate invoice, Validate PPDB
- Recent activities list
- PPDB quota status

**API Integration:**
- GET /dashboard/stats
- GET /dashboard/charts

### 4.2 Master Data - Academic Year (/admin/academic-years)
**Features:**
- DataTable dengan pagination
- CRUD modal forms
- Toggle active status
- Validation: Only one active year

**Flow:**
1. Load list dengan pagination
2. Click Add → Open modal form
3. Fill data → Submit → Refresh table
4. Click Edit → Populate modal → Update
5. Click Delete → Confirm dialog → Soft delete
6. Click Set Active → Toggle status

### 4.3 Master Data - Semester (/admin/semesters)
**Features:**
- List by academic year filter
- CRUD operations
- Set active semester
- Date range picker

### 4.4 Master Data - Curriculum (/admin/curricula)
**Features:**
- CRUD table
- Toggle active status

### 4.5 Master Data - Subjects (/admin/subjects)
**Features:**
- DataTable with search
- CRUD modal
- Link to curriculum

### 4.6 Master Data - ClassRooms (/admin/classrooms)
**Features:**
- List classrooms
- View students per class (modal)
- Assign homeroom teacher
- Set capacity

### 4.7 Master Data - Teachers (/admin/teachers)
**Features:**
- DataTable with photo thumbnail
- CRUD with user account creation
- Assign subjects (multi-select)
- Upload photo

### 4.8 Master Data - Schedules (/admin/schedules)
**Features:**
- Weekly schedule view (grid)
- Filter by class
- Create schedule modal:
  - Select day, time range
  - Select subject
  - Select teacher
  - Validation: Check conflict
- Overlap warning display

**Flow:**
1. Select class filter
2. View existing schedule grid
3. Click empty slot → Create modal
4. Select subject, teacher, time
5. Validation → Check conflict API
6. Save → Refresh grid

### 4.9 PPDB Management (/admin/ppdb)
**Features:**
- DataTable with status filter
- Bulk actions
- Detail modal with document preview
- Status workflow buttons:
  - Verify Documents
  - Accept / Reject (with reason input)
  - Place Student (assign to class + generate NIS)

**Flow for Placement:**
1. Select pendaftar with status "Accepted"
2. Click "Place Student"
3. Modal with:
   - Select target class
   - Input NISN (optional)
   - Generate NIS button
   - Create user account credentials
4. Submit → Auto create Student + User

### 4.10 Students Management (/admin/students)
**Features:**
- DataTable with filters (class, status)
- CRUD operations
- Assign to class
- Link parent
- Upload photo

### 4.11 Extracurricular Management (/admin/extracurriculars)
**Features:**
- List ekskul
- Assign supervisor teacher
- Enroll students
- Input grades

### 4.12 Billing Types (/admin/billing-types)
**Features:**
- CRUD billing types
- Toggle recurring flag

### 4.13 Billing Templates (/admin/billing-templates)
**Features:**
- Setup template by academic year & grade
- Amount input with currency formatter
- Due day configuration (1-28)

### 4.14 Student Billing Override (/admin/billing-overrides)
**Features:**
- List overrides
- Create override modal:
  - Select student
  - Select template
  - Input custom amount
  - Reason text
- Override indicator on invoice list

### 4.15 Invoices (/admin/invoices)
**Features:**
- DataTable with status color coding:
  - Unpaid (red)
  - PartiallyPaid (yellow)
  - Paid (green)
  - Overdue (dark red)
- Filter by status, date range, student
- Manual create invoice
- Generate monthly invoices (batch action)
- View detail with payment history

### 4.16 Payments (/admin/payments)
**Features:**
- Payment recording form (kasir)
- Search invoice by student
- Partial payment input
- Payment method selection
- Print receipt

**Flow:**
1. Search/select student
2. Show unpaid invoices list
3. Select invoice
4. Input payment amount
5. Select method (Cash/Transfer)
6. Submit → Print receipt

### 4.17 Late Fee Config (/admin/late-fee-config)
**Features:**
- Toggle enable/disable
- Type selection: FixedPerDay / Percentage
- Amount input
- Max fee cap

### 4.18 Finance Reports (/admin/reports)
**Features:**
- Monthly report view
- Yearly report view
- Outstanding invoices list
- Export to Excel button
- Chart visualization

### 4.19 CMS - News Categories (/admin/news-categories)
**Features:**
- CRUD table
- Slug generator from name

### 4.20 CMS - News (/admin/news)
**Features:**
- DataTable with status filter
- Create/Edit modal:
  - Title input
  - Slug generator
  - Category select
  - Rich text editor
  - Featured image upload
  - Save as Draft / Publish
- Preview button

### 4.21 CMS - Sliders (/admin/sliders)
**Features:**
- List sliders with thumbnail
- CRUD modal:
  - Title, subtitle
  - Image upload
  - Link URL
  - Order index
  - Active toggle

### 4.22 CMS - Agendas (/admin/agendas)
**Features:**
- Calendar view
- List view
- CRUD modal:
  - Title, description
  - Date range picker
  - Location
  - Category
  - Publish toggle

### 4.23 CMS - Static Pages (/admin/pages)
**Features:**
- List predefined pages
- Edit content with rich text editor

### 4.24 Users Management (/admin/users)
**Features:**
- DataTable with role filter
- CRUD user accounts
- Toggle active status
- Reset password

---

## 5. Teacher Portal

### Layout: TeacherLayout
- Sidebar dengan menu mengajar
- Quick access jadwal hari ini

### 5.1 Dashboard (/teacher/dashboard)
**Features:**
- Jadwal mengajar hari ini
- List ujian yang perlu dinilai
- Notifikasi forum
- Quick stats

### 5.2 Attendance - Students (/teacher/attendance)
**Features:**
- Filter: Class, Date
- Batch attendance input:
  - List students with radio buttons
  - Status: Hadir (default), Izin, Sakit, Alpha
  - Notes input per student
- Save button

**Flow:**
1. Select class → Load students
2. Select schedule (if multiple)
3. Set date (default today)
4. Input attendance for each student
5. Submit batch → API call

### 5.3 Attendance - Self (/teacher/my-attendance)
**Features:**
- Check-in button with photo upload
- Camera capture or file select
- Check-out button
- Attendance history calendar

**Flow Check-In:**
1. Click Check-In
2. Camera modal / File input
3. Preview photo
4. Submit → Save check-in
5. Show success confirmation

### 5.4 Learning Materials (/teacher/materials)
**Features:**
- List materials by subject/class
- Upload modal:
  - Type: File or Link
  - File upload (PDF, DOC, Video)
  - Or external URL input
  - Title, description
- Edit & delete

### 5.5 Question Bank (/teacher/questions)
**Features:**
- Filter by subject
- Question list with type badge
- Create modal:
  - Type: Multiple Choice / Essay
  - Rich text question
  - Image upload (optional)
  - Options A-E (for MC)
  - Correct answer select
  - Points input
- Edit & delete

### 5.6 Exams Management (/teacher/exams)
**Features:**
- List exams with status
- Create exam wizard:
  - Step 1: Basic info (title, subject, class, duration)
  - Step 2: Select questions from bank (checklist)
  - Step 3: Schedule (start/end time)
  - Step 4: Settings (shuffle, active)
- Edit exam
- Activate/Deactivate toggle
- Monitor sessions

### 5.7 Exam Grading - Essay (/teacher/grading)
**Features:**
- List pending essay submissions
- Grading interface:
  - Show question
  - Show student answer
  - Input score
  - Input feedback
- Batch save

### 5.8 Forum (/teacher/forum)
**Features:**
- List threads by subject/class
- Create thread
- Reply with rich text
- Pin/Lock actions

### 5.9 Grading - Components (/teacher/grade-components)
**Features:**
- Setup grade components by subject:
  - Component name (Tugas, PH, PTS, PAS)
  - Weight percentage
  - Validation: Total must be 100%

### 5.10 Grading - Input (/teacher/grades)
**Features:**
- Filter: Class, Subject, Component
- Batch input table:
  - Rows: Students
  - Column: Score input (0-100)
- Auto-save draft
- Submit final

### 5.11 Grading - Spiritual & Social (/teacher/attitudes)
**Features:**
- Filter: Class, Type (Spiritual/Sosial)
- Grade select: SB, B, C, K
- Description textarea

### 5.12 Report Cards (/teacher/report-cards)
**Features:**
- Filter: Class, Semester
- Generate report button
- Preview modal
- Export to PDF

---

## 6. Student Portal

### Layout: StudentLayout
- Sidebar dengan menu akademik
- Notification center

### 6.1 Dashboard (/student/dashboard)
**Features:**
- Jadwal pelajaran hari ini
- Tagihan SPP belum lunas
- Ujian mendatang
- Pengumuman terbaru

### 6.2 Schedule (/student/schedule)
**Features:**
- Weekly schedule view
- Subject, teacher, time
- Download/Print option

### 6.3 Learning Materials (/student/materials)
**Features:**
- List by subject
- Download file
- Open external link

### 6.4 Forum (/student/forum)
**Features:**
- List threads
- Create new thread
- Reply discussion
- Rich text editor

### 6.5 Available Exams (/student/exams)
**Features:**
- List available exams
- Start button (if within time window)
- Show duration, instructions

### 6.6 Exam Interface - CBT (/student/exam/:sessionId)
**Features:**
- Fullscreen mode
- Timer countdown (warning when < 5 min)
- Question navigation panel
- Question display:
  - Text & image
  - Options (Radio for MC, Textarea for Essay)
  - Flag for review
- Save answer (auto-save)
- Submit confirmation modal

**Flow:**
1. Click Start Exam
2. Show instructions → Confirm
3. Load exam session
4. Display first question
5. Select answer → Auto-save
6. Navigate between questions
7. Click Submit → Confirm dialog
8. Or auto-submit when timer ends
9. Show result summary

### 6.7 Grades (/student/grades)
**Features:**
- Filter by semester
- List subjects with scores
- View detail per subject (components breakdown)

### 6.8 Report Card (/student/report-card)
**Features:**
- Select semester
- View raport online
- Download PDF

### 6.9 Finance (/student/invoices)
**Features:**
- List invoices
- Status badge
- View detail
- Payment history

---

## 7. Parent Portal

### Layout: ParentLayout
- Child selector (if multiple children)

### 7.1 Dashboard (/parent/dashboard)
**Features:**
- Child selector dropdown
- Summary cards:
  - Attendance rate
  - Current grades average
  - Outstanding invoices

### 7.2 Child Attendance (/parent/attendance)
**Features:**
- Calendar view
- Attendance status color coding
- Monthly recap

### 7.3 Child Grades (/parent/grades)
**Features:**
- Subject list with final scores
- Detail modal with component breakdown
- Trend chart

### 7.4 Child Report Card (/parent/report-card)
**Features:**
- Semester selector
- View raport
- Download PDF

### 7.5 Child Finance (/parent/invoices)
**Features:**
- Invoice list
- Status tracking
- Payment instruction

---

## 8. Shared Components Detail

### 8.1 DataTable Component
**Props:**
- columns: Array of column definitions
- data: Array of data
- pagination: Object { page, pageSize, total }
- loading: Boolean
- actions: Array of action buttons

**Features:**
- Sortable columns
- Search input
- Row actions (Edit, Delete, View)
- Empty state
- Loading skeleton

### 8.2 FileUploader Component
**Props:**
- accept: String (file types)
- maxSize: Number (MB)
- multiple: Boolean

**Features:**
- Drag & drop zone
- File list with progress
- Preview for images
- Remove button
- Validation messages

### 8.3 RichTextEditor Component
**Features:**
- Toolbar: Bold, Italic, Underline, Lists, Link
- HTML output
- Image upload integration
- Validation

### 8.4 ConfirmDialog Component
**Props:**
- title: String
- message: String
- confirmText: String
- cancelText: String

**Events:**
- confirm
- cancel

### 8.5 ScheduleGrid Component
**Props:**
- schedules: Array
- days: Array
- timeSlots: Array

**Features:**
- Grid layout
- Color coding by subject
- Click to edit
- Conflict highlighting

---

## 9. Route Guard & Permissions

### Auth Guard
```javascript
// Check authentication
if (!isAuthenticated) redirect to /login

// Check role permission
const routeRole = to.meta.role
if (routeRole && !hasRole(routeRole)) redirect to /forbidden
```

### Route Meta Examples
```javascript
{
  path: '/admin/dashboard',
  component: AdminDashboard,
  meta: { 
    requiresAuth: true,
    role: 'Admin'
  }
}
```

---

## 10. State Management (Pinia Stores)

### auth.js
- token, refreshToken
- user profile
- login, logout, refresh actions
- permission getters

### academic.js
- activeYear, activeSemester
- academic cache
- utility getters

### notifications.js
- toast messages
- unread count
- actions: add, remove, clear

---

## 11. API Integration Pattern

### Axios Instance
```javascript
const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  timeout: 30000
})

// Request interceptor: Add token
api.interceptors.request.use(config => {
  const token = useAuthStore().token
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

// Response interceptor: Handle 401, refresh token
api.interceptors.response.use(
  response => response,
  async error => {
    if (error.response?.status === 401) {
      // Try refresh or logout
    }
    return Promise.reject(error)
  }
)
```

---

## Implementation Phases

### Phase 1: Setup & Auth
- [ ] Project setup with Vite + Vue 3 + Tailwind
- [ ] Router & Pinia setup
- [ ] Layout components
- [ ] Login page
- [ ] Role-based routing

### Phase 2: Public Pages
- [ ] Landing page
- [ ] News pages
- [ ] PPDB registration
- [ ] Static pages

### Phase 3: Admin Master Data
- [ ] Dashboard
- [ ] Academic year, semester
- [ ] Curriculum, subjects
- [ ] Classrooms, teachers
- [ ] Schedules

### Phase 4: PPDB & Students
- [ ] PPDB management
- [ ] Student management
- [ ] Extracurricular

### Phase 5: KBM (Teacher)
- [ ] Attendance
- [ ] Learning materials
- [ ] Question bank
- [ ] Exams

### Phase 6: CBT & Grading
- [ ] Exam interface (student)
- [ ] Essay grading (teacher)
- [ ] Grade input
- [ ] Report cards

### Phase 7: Finance
- [ ] Billing setup
- [ ] Invoices
- [ ] Payments
- [ ] Reports

### Phase 8: CMS
- [ ] News management
- [ ] Sliders
- [ ] Agendas
- [ ] Static pages

### Phase 9: Parent Portal
- [ ] Dashboard
- [ ] Monitoring features

### Phase 10: Polish
- [ ] Export features
- [ ] Print styles
- [ ] Mobile responsiveness
- [ ] Error handling
- [ ] Loading states

---

**Dokumen ini akan diupdate seiring pengembangan.**
