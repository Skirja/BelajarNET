using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class ExportService : IExportService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ExportService> _logger;

    public ExportService(AppDbContext context, ILogger<ExportService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<byte[]> ExportAttendanceToExcelAsync(
        Guid? classRoomId,
        Guid? semesterId,
        DateOnly? startDate,
        DateOnly? endDate,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Exporting attendance data to Excel");

        var query = _context.StudentAttendances
            .Include(x => x.Student)
            .Include(x => x.Schedule)
                .ThenInclude(s => s.Subject)
            .Include(x => x.Schedule)
                .ThenInclude(s => s.ClassRoom)
            .AsQueryable();

        if (classRoomId.HasValue)
            query = query.Where(x => x.Schedule.ClassRoomId == classRoomId.Value);

        if (semesterId.HasValue)
            query = query.Where(x => x.Schedule.SemesterId == semesterId.Value);

        if (startDate.HasValue)
            query = query.Where(x => x.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(x => x.Date <= endDate.Value);

        var attendances = await query
            .OrderBy(x => x.Date)
            .ThenBy(x => x.Student.FullName)
            .ToListAsync(ct);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Rekap Absensi");

        // Header
        worksheet.Cell(1, 1).Value = "NIS";
        worksheet.Cell(1, 2).Value = "Nama Siswa";
        worksheet.Cell(1, 3).Value = "Kelas";
        worksheet.Cell(1, 4).Value = "Mata Pelajaran";
        worksheet.Cell(1, 5).Value = "Tanggal";
        worksheet.Cell(1, 6).Value = "Hari";
        worksheet.Cell(1, 7).Value = "Status";
        worksheet.Cell(1, 8).Value = "Keterangan";

        // Style header
        var headerRow = worksheet.Range(1, 1, 1, 8);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;
        headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Data
        var row = 2;
        foreach (var attendance in attendances)
        {
            worksheet.Cell(row, 1).Value = attendance.Student.Nis;
            worksheet.Cell(row, 2).Value = attendance.Student.FullName;
            worksheet.Cell(row, 3).Value = attendance.Schedule.ClassRoom.Name;
            worksheet.Cell(row, 4).Value = attendance.Schedule.Subject.Name;
            worksheet.Cell(row, 5).Value = attendance.Date.ToString("dd/MM/yyyy");
            worksheet.Cell(row, 6).Value = attendance.Date.DayOfWeek.ToString();
            worksheet.Cell(row, 7).Value = attendance.Status.ToString();
            worksheet.Cell(row, 8).Value = attendance.Notes ?? "";
            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportGradesToExcelAsync(
        Guid classRoomId,
        Guid semesterId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Exporting grades for ClassRoom {ClassRoomId}, Semester {SemesterId}", classRoomId, semesterId);

        var classRoom = await _context.ClassRooms
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == classRoomId, ct)
            ?? throw new NotFoundException($"ClassRoom with ID {classRoomId} not found");

        var semester = await _context.Semesters
            .FirstOrDefaultAsync(x => x.Id == semesterId, ct)
            ?? throw new NotFoundException($"Semester with ID {semesterId} not found");

        // Get all students in class
        var students = await _context.StudentClassRooms
            .Where(x => x.ClassRoomId == classRoomId && x.SemesterId == semesterId)
            .Include(x => x.Student)
            .Select(x => x.Student)
            .OrderBy(x => x.Nis)
            .ToListAsync(ct);

        // Get all subjects for this class
        var subjects = await _context.Schedules
            .Where(x => x.ClassRoomId == classRoomId && x.SemesterId == semesterId)
            .Select(x => x.Subject)
            .Distinct()
            .OrderBy(x => x.Name)
            .ToListAsync(ct);

        // Get all grades
        var grades = await _context.Grades
            .Where(x => x.SemesterId == semesterId && students.Select(s => s.Id).Contains(x.StudentId))
            .Include(x => x.Subject)
            .Include(x => x.GradeComponent)
            .ToListAsync(ct);

        // Get KKM values
        var kkms = await _context.SubjectKkms
            .Where(x => x.AcademicYearId == classRoom.AcademicYearId)
            .ToDictionaryAsync(x => x.SubjectId, x => x.KkmValue, ct);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Rekap Nilai");

        // Title
        worksheet.Cell(1, 1).Value = $"REKAP NILAI KELAS {classRoom.Name}";
        worksheet.Cell(2, 1).Value = $"Semester: {semester.Type} - Tahun Ajaran: {classRoom.AcademicYear.Name}";
        worksheet.Range(1, 1, 1, 5).Merge();
        worksheet.Range(2, 1, 2, 5).Merge();
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 14;

        // Header
        var headerRow = 4;
        var col = 1;
        worksheet.Cell(headerRow, col++).Value = "NIS";
        worksheet.Cell(headerRow, col++).Value = "Nama Siswa";

        foreach (var subject in subjects)
        {
            worksheet.Cell(headerRow, col++).Value = subject.Name;
        }

        // Style header
        var headerRange = worksheet.Range(headerRow, 1, headerRow, col - 1);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGreen;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Data
        var dataRow = headerRow + 1;
        foreach (var student in students)
        {
            col = 1;
            worksheet.Cell(dataRow, col++).Value = student.Nis;
            worksheet.Cell(dataRow, col++).Value = student.FullName;

            foreach (var subject in subjects)
            {
                var studentGrades = grades
                    .Where(x => x.StudentId == student.Id && x.SubjectId == subject.Id)
                    .ToList();

                if (studentGrades.Any())
                {
                    // Calculate final score
                    var finalScore = studentGrades.Sum(g =>
                    {
                        var weight = g.GradeComponent.Weight / 100m;
                        return g.Score * weight;
                    });

                    // Get KKM
                    var kkm = kkms.GetValueOrDefault(subject.Id, 75m);

                    // Determine predicate
                    string predicate;
                    if (finalScore >= 92) predicate = "A";
                    else if (finalScore >= 83) predicate = "B";
                    else if (finalScore >= kkm) predicate = "C";
                    else predicate = "D";

                    worksheet.Cell(dataRow, col).Value = $"{finalScore:F2} ({predicate})";
                }
                else
                {
                    worksheet.Cell(dataRow, col).Value = "-";
                }

                col++;
            }

            dataRow++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportFinanceReportToExcelAsync(
        int year,
        int month,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Exporting finance report for {Year}/{Month}", year, month);

        var invoices = await _context.Invoices
            .Where(x => x.Year == year && x.Month == month)
            .Include(x => x.Student)
            .Include(x => x.BillingType)
            .Include(x => x.Payments)
            .OrderBy(x => x.InvoiceNumber)
            .ToListAsync(ct);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Laporan Keuangan");

        // Title
        worksheet.Cell(1, 1).Value = $"LAPORAN KEUANGAN BULAN {month:00}/{year}";
        worksheet.Range(1, 1, 1, 8).Merge();
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 14;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Summary
        var totalInvoiced = invoices.Sum(x => x.Amount + x.LateFee);
        var totalPaid = invoices.Sum(x => x.PaidAmount);
        var totalOutstanding = totalInvoiced - totalPaid;

        worksheet.Cell(3, 1).Value = "Total Tagihan:";
        worksheet.Cell(3, 2).Value = totalInvoiced;
        worksheet.Cell(3, 2).Style.NumberFormat.Format = "#,##0";

        worksheet.Cell(4, 1).Value = "Total Terbayar:";
        worksheet.Cell(4, 2).Value = totalPaid;
        worksheet.Cell(4, 2).Style.NumberFormat.Format = "#,##0";

        worksheet.Cell(5, 1).Value = "Total Tunggakan:";
        worksheet.Cell(5, 2).Value = totalOutstanding;
        worksheet.Cell(5, 2).Style.NumberFormat.Format = "#,##0";
        worksheet.Cell(5, 2).Style.Font.Bold = true;

        // Header detail
        var headerRow = 7;
        worksheet.Cell(headerRow, 1).Value = "No. Invoice";
        worksheet.Cell(headerRow, 2).Value = "NIS";
        worksheet.Cell(headerRow, 3).Value = "Nama Siswa";
        worksheet.Cell(headerRow, 4).Value = "Tipe Tagihan";
        worksheet.Cell(headerRow, 5).Value = "Nominal";
        worksheet.Cell(headerRow, 6).Value = "Denda";
        worksheet.Cell(headerRow, 7).Value = "Terbayar";
        worksheet.Cell(headerRow, 8).Value = "Status";
        worksheet.Cell(headerRow, 9).Value = "Jatuh Tempo";

        var headerRange = worksheet.Range(headerRow, 1, headerRow, 9);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightYellow;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Data
        var row = headerRow + 1;
        foreach (var invoice in invoices)
        {
            worksheet.Cell(row, 1).Value = invoice.InvoiceNumber;
            worksheet.Cell(row, 2).Value = invoice.Student.Nis;
            worksheet.Cell(row, 3).Value = invoice.Student.FullName;
            worksheet.Cell(row, 4).Value = invoice.BillingType.Name;
            worksheet.Cell(row, 5).Value = invoice.Amount;
            worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0";
            worksheet.Cell(row, 6).Value = invoice.LateFee;
            worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0";
            worksheet.Cell(row, 7).Value = invoice.PaidAmount;
            worksheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0";
            worksheet.Cell(row, 8).Value = invoice.Status.ToString();
            worksheet.Cell(row, 9).Value = invoice.DueDate.ToString("dd/MM/yyyy");

            // Color code by status
            if (invoice.Status == InvoiceStatus.Paid)
                worksheet.Cell(row, 8).Style.Fill.BackgroundColor = XLColor.LightGreen;
            else if (invoice.Status == InvoiceStatus.Overdue)
                worksheet.Cell(row, 8).Style.Fill.BackgroundColor = XLColor.LightPink;

            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportStudentsToExcelAsync(
        Guid? classRoomId,
        StudentStatus? status,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Exporting students data to Excel");

        var query = _context.Students.AsQueryable();

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        List<(Models.Entities.Student Student, string? ClassName)> studentData;

        if (classRoomId.HasValue)
        {
            studentData = await _context.StudentClassRooms
                .Where(x => x.ClassRoomId == classRoomId.Value)
                .Include(x => x.Student)
                .Include(x => x.ClassRoom)
                .Select(x => new ValueTuple<Models.Entities.Student, string?>(x.Student, x.ClassRoom.Name))
                .ToListAsync(ct);

            if (status.HasValue)
                studentData = studentData.Where(x => x.Student.Status == status.Value).ToList();
        }
        else
        {
            var students = await query.OrderBy(x => x.Nis).ToListAsync(ct);
            studentData = students.Select(s => (s, (string?)null)).ToList();
        }

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Data Siswa");

        // Header
        worksheet.Cell(1, 1).Value = "NIS";
        worksheet.Cell(1, 2).Value = "NISN";
        worksheet.Cell(1, 3).Value = "Nama Lengkap";
        worksheet.Cell(1, 4).Value = "Jenis Kelamin";
        worksheet.Cell(1, 5).Value = "Tempat Lahir";
        worksheet.Cell(1, 6).Value = "Tanggal Lahir";
        worksheet.Cell(1, 7).Value = "Agama";
        worksheet.Cell(1, 8).Value = "Alamat";
        worksheet.Cell(1, 9).Value = "No. Telp";
        worksheet.Cell(1, 10).Value = "Email";
        worksheet.Cell(1, 11).Value = "Nama Ayah";
        worksheet.Cell(1, 12).Value = "Nama Ibu";
        worksheet.Cell(1, 13).Value = "Pekerjaan Ortu";
        worksheet.Cell(1, 14).Value = "Asal Sekolah";
        worksheet.Cell(1, 15).Value = "Tahun Masuk";
        worksheet.Cell(1, 16).Value = "Kelas";
        worksheet.Cell(1, 17).Value = "Status";

        var headerRow = worksheet.Range(1, 1, 1, 17);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;
        headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Data
        var row = 2;
        foreach (var (student, className) in studentData)
        {
            worksheet.Cell(row, 1).Value = student.Nis;
            worksheet.Cell(row, 2).Value = student.Nisn ?? "";
            worksheet.Cell(row, 3).Value = student.FullName;
            worksheet.Cell(row, 4).Value = student.Gender.ToString();
            worksheet.Cell(row, 5).Value = student.PlaceOfBirth ?? "";
            worksheet.Cell(row, 6).Value = student.DateOfBirth?.ToString("dd/MM/yyyy") ?? "";
            worksheet.Cell(row, 7).Value = student.Religion ?? "";
            worksheet.Cell(row, 8).Value = student.Address ?? "";
            worksheet.Cell(row, 9).Value = student.Phone ?? "";
            worksheet.Cell(row, 10).Value = student.Email ?? "";
            worksheet.Cell(row, 11).Value = student.FatherName ?? "";
            worksheet.Cell(row, 12).Value = student.MotherName ?? "";
            worksheet.Cell(row, 13).Value = student.ParentOccupation ?? "";
            worksheet.Cell(row, 14).Value = student.PreviousSchool ?? "";
            worksheet.Cell(row, 15).Value = student.EnrollmentYear;
            worksheet.Cell(row, 16).Value = className ?? "";
            worksheet.Cell(row, 17).Value = student.Status.ToString();
            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
