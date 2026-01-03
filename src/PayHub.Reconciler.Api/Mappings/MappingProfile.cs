using AutoMapper;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Api.Models;

namespace PayHub.Reconciler.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()));

        CreateMap<CreateUserRequest, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // Add more mappings as needed
    }
}
