using AutoMapper;
using BelajarNET.Models.DTOs.User;
using BelajarNET.Models.Entities;

namespace BelajarNET.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // User mappings
        CreateMap<ApplicationUser, UserResponse>();
        
        // Additional mappings will be added in future phases
    }
}
