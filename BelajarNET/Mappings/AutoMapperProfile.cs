using AutoMapper;
using BelajarNET.Models.DTOs.User;
using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Models.Entities;

namespace BelajarNET.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Phase 2: Authentication & Authorization
        CreateMap<ApplicationUser, UserResponse>();

        // Phase 3: Master Data Akademik
        CreateMap<AcademicYear, AcademicYearResponse>();
        CreateMap<Curriculum, CurriculumResponse>();

        // Phase 4: PPDB & Kesiswaan
        // Note: Manual mapping in services for complex DTOs

        // Phase 5: KBM - Absensi
        // Note: Manual mapping in services for attendance DTOs (complex relationships)

        // Phase 6: E-Learning & CBT
        // Note: Manual mapping in services for complex DTOs (shuffling, grading, etc.)

        // Phase 7: Penilaian & Raport
        // Note: Manual mapping in services for grading DTOs (complex calculations, aggregations)

        // Phase 8: Keuangan (Billing)
        CreateMap<BillingType, BillingTypeResponse>();
        // Note: Manual mapping in services for billing DTOs (complex relationships with students, academic years)

        // Phase 9: CMS Profil Sekolah
        CreateMap<NewsCategory, NewsCategoryResponse>();
        CreateMap<News, NewsResponse>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.FullName));
        CreateMap<Slider, SliderResponse>();
        CreateMap<Agenda, AgendaResponse>();
        CreateMap<StaticPage, StaticPageResponse>();
    }
}
