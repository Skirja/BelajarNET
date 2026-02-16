using System.Linq.Expressions;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor? httpContextAccessor = null)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<TokenBlacklist> TokenBlacklists => Set<TokenBlacklist>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();
    
    // Phase 3: Master Data Akademik
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Curriculum> Curricula => Set<Curriculum>();
    public DbSet<ClassRoom> ClassRooms => Set<ClassRoom>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<ActiveDay> ActiveDays => Set<ActiveDay>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<TeacherSubject> TeacherSubjects => Set<TeacherSubject>();
    public DbSet<Schedule> Schedules => Set<Schedule>();

    // Phase 4: PPDB & Kesiswaan
    public DbSet<PpdbRegistration> PpdbRegistrations => Set<PpdbRegistration>();
    public DbSet<PpdbDocument> PpdbDocuments => Set<PpdbDocument>();
    public DbSet<PpdbQuota> PpdbQuotas => Set<PpdbQuota>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentClassRoom> StudentClassRooms => Set<StudentClassRoom>();
    public DbSet<ParentStudent> ParentStudents => Set<ParentStudent>();
    public DbSet<Extracurricular> Extracurriculars => Set<Extracurricular>();
    public DbSet<StudentExtracurricular> StudentExtracurriculars => Set<StudentExtracurricular>();

    // Phase 5: KBM - Absensi
    public DbSet<StudentAttendance> StudentAttendances => Set<StudentAttendance>();
    public DbSet<TeacherAttendance> TeacherAttendances => Set<TeacherAttendance>();

    // Phase 6: E-Learning & CBT
    public DbSet<LearningMaterial> LearningMaterials => Set<LearningMaterial>();
    public DbSet<QuestionBankItem> QuestionBankItems => Set<QuestionBankItem>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();
    public DbSet<ExamSession> ExamSessions => Set<ExamSession>();
    public DbSet<ExamAnswer> ExamAnswers => Set<ExamAnswer>();
    public DbSet<ForumThread> ForumThreads => Set<ForumThread>();
    public DbSet<ForumReply> ForumReplies => Set<ForumReply>();

    // Phase 7: Penilaian & Raport
    public DbSet<GradeComponent> GradeComponents => Set<GradeComponent>();
    public DbSet<SubjectKkm> SubjectKkms => Set<SubjectKkm>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<SpiritualSocialGrade> SpiritualSocialGrades => Set<SpiritualSocialGrade>();

    // Phase 8: Keuangan (Billing)
    public DbSet<BillingType> BillingTypes => Set<BillingType>();
    public DbSet<BillingTemplate> BillingTemplates => Set<BillingTemplate>();
    public DbSet<StudentBillingOverride> StudentBillingOverrides => Set<StudentBillingOverride>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<LateFeeConfig> LateFeeConfigs => Set<LateFeeConfig>();

    // Phase 9: CMS Profil Sekolah
    public DbSet<NewsCategory> NewsCategories => Set<NewsCategory>();
    public DbSet<News> News => Set<News>();
    public DbSet<Slider> Sliders => Set<Slider>();
    public DbSet<Agenda> Agendas => Set<Agenda>();
    public DbSet<StaticPage> StaticPages => Set<StaticPage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(
                    Expression.Lambda(
                        Expression.Equal(
                            Expression.Property(
                                Expression.Parameter(entityType.ClrType, "e"),
                                nameof(BaseEntity.IsDeleted)
                            ),
                            Expression.Constant(false)
                        ),
                        Expression.Parameter(entityType.ClrType, "e")
                    )
                );
            }
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var currentUserId = _httpContextAccessor?.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.Id = Guid.NewGuid();
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = currentUserId;
                    entry.Entity.IsDeleted = false;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = currentUserId;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = now;
                    break;
            }
        }

        foreach (var entry in ChangeTracker.Entries<ApplicationUser>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
