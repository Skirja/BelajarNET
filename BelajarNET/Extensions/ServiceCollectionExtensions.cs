using System.Text;
using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using BelajarNET.Data;
using BelajarNET.Models.Entities;

namespace BelajarNET.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        var serverVersion = ServerVersion.AutoDetect(connectionString);

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, serverVersion,
                mysqlOptions =>
                {
                    mysqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null);
                }));

        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        var jwtSecret = configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("JWT Secret not configured.");
        var jwtIssuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT Issuer not configured.");
        var jwtAudience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT Audience not configured.");

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();

        services.AddHealthChecks()
            .AddMySql(connectionString, name: "mysql", tags: ["db", "sql"]);

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(Program).Assembly);

        services.AddValidatorsFromAssembly(typeof(Program).Assembly);

        services.AddHttpContextAccessor();

        // Helpers
        services.AddScoped<Helpers.FileStorageHelper>();
        services.AddScoped<Helpers.NisGenerator>();

        // Business Services - Phase 2
        services.AddScoped<Services.Interfaces.IAuthService, Services.Implementations.AuthService>();
        services.AddScoped<Services.Interfaces.IUserService, Services.Implementations.UserService>();
        services.AddScoped<Services.Interfaces.ITokenBlacklistService, Services.Implementations.TokenBlacklistService>();

        // Business Services - Phase 3: Master Data Akademik
        services.AddScoped<Services.Interfaces.IAcademicYearService, Services.Implementations.AcademicYearService>();
        services.AddScoped<Services.Interfaces.ISemesterService, Services.Implementations.SemesterService>();
        services.AddScoped<Services.Interfaces.ICurriculumService, Services.Implementations.CurriculumService>();
        services.AddScoped<Services.Interfaces.IClassRoomService, Services.Implementations.ClassRoomService>();
        services.AddScoped<Services.Interfaces.ISubjectService, Services.Implementations.SubjectService>();
        services.AddScoped<Services.Interfaces.IActiveDayService, Services.Implementations.ActiveDayService>();
        services.AddScoped<Services.Interfaces.ITeacherService, Services.Implementations.TeacherService>();
        services.AddScoped<Services.Interfaces.IScheduleService, Services.Implementations.ScheduleService>();
        services.AddScoped<Services.Interfaces.IAppSettingService, Services.Implementations.AppSettingService>();

        // Business Services - Phase 4: PPDB & Kesiswaan
        services.AddScoped<Services.Interfaces.IPpdbService, Services.Implementations.PpdbService>();
        services.AddScoped<Services.Interfaces.IPpdbQuotaService, Services.Implementations.PpdbQuotaService>();
        services.AddScoped<Services.Interfaces.IStudentService, Services.Implementations.StudentService>();
        services.AddScoped<Services.Interfaces.IParentStudentService, Services.Implementations.ParentStudentService>();
        services.AddScoped<Services.Interfaces.IExtracurricularService, Services.Implementations.ExtracurricularService>();

        // Business Services - Phase 5: KBM - Absensi
        services.AddScoped<Services.Interfaces.IStudentAttendanceService, Services.Implementations.StudentAttendanceService>();
        services.AddScoped<Services.Interfaces.ITeacherAttendanceService, Services.Implementations.TeacherAttendanceService>();

        // Business Services - Phase 6: E-Learning & CBT
        services.AddScoped<Services.Interfaces.ILearningMaterialService, Services.Implementations.LearningMaterialService>();
        services.AddScoped<Services.Interfaces.IQuestionBankService, Services.Implementations.QuestionBankService>();
        services.AddScoped<Services.Interfaces.IExamService, Services.Implementations.ExamService>();
        services.AddScoped<Services.Interfaces.IExamSessionService, Services.Implementations.ExamSessionService>();
        services.AddScoped<Services.Interfaces.IForumService, Services.Implementations.ForumService>();

        // Business Services - Phase 7: Penilaian & Raport
        services.AddScoped<Services.Interfaces.IGradeComponentService, Services.Implementations.GradeComponentService>();
        services.AddScoped<Services.Interfaces.ISubjectKkmService, Services.Implementations.SubjectKkmService>();
        services.AddScoped<Services.Interfaces.IGradingService, Services.Implementations.GradingService>();
        services.AddScoped<Services.Interfaces.IReportCardService, Services.Implementations.ReportCardService>();

        // Business Services - Phase 8: Keuangan (Billing)
        services.AddScoped<Services.Interfaces.IBillingTypeService, Services.Implementations.BillingTypeService>();
        services.AddScoped<Services.Interfaces.IBillingTemplateService, Services.Implementations.BillingTemplateService>();
        services.AddScoped<Services.Interfaces.IStudentBillingOverrideService, Services.Implementations.StudentBillingOverrideService>();
        services.AddScoped<Services.Interfaces.IInvoiceService, Services.Implementations.InvoiceService>();
        services.AddScoped<Services.Interfaces.IPaymentService, Services.Implementations.PaymentService>();
        services.AddScoped<Services.Interfaces.ILateFeeConfigService, Services.Implementations.LateFeeConfigService>();
        services.AddScoped<Services.Interfaces.IFinanceReportService, Services.Implementations.FinanceReportService>();

        // Background Services - Phase 8
        services.AddHostedService<BackgroundServices.BillingGeneratorService>();

        // Business Services - Phase 9: CMS Profil Sekolah
        services.AddScoped<Services.Interfaces.INewsCategoryService, Services.Implementations.NewsCategoryService>();
        services.AddScoped<Services.Interfaces.INewsService, Services.Implementations.NewsService>();
        services.AddScoped<Services.Interfaces.ISliderService, Services.Implementations.SliderService>();
        services.AddScoped<Services.Interfaces.IAgendaService, Services.Implementations.AgendaService>();
        services.AddScoped<Services.Interfaces.IStaticPageService, Services.Implementations.StaticPageService>();

        // Business Services - Phase 10: Export & Polish
        services.AddScoped<Services.Interfaces.IExportService, Services.Implementations.ExportService>();

        return services;
    }

    public static IServiceCollection AddApiVersioningConfiguration(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        })
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        return services;
    }

    public static IServiceCollection AddCorsConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? ["http://localhost:3000"];

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder.WithOrigins(allowedOrigins)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });

        return services;
    }
}
