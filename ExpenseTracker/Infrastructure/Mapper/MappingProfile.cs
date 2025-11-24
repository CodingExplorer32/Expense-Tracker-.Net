using AutoMapper;
using ExpenseTracker.Domain.Constracts;
using ExpenseTracker.Domain.Contracts;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Infrastructure.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Expense mapping
            CreateMap<Expense, ExpenseDto>().ReverseMap();

            // User mappings
            CreateMap<UserRegisterDto, ApplicationUser>();

            CreateMap<ApplicationUser, UserResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.RefreshToken, opt => opt.MapFrom(src => src.RefreshToken))
                .ForMember(dest => dest.AccessToken, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));

            CreateMap<ApplicationUser, CurrentUserResponseDto>();
            CreateMap<UpdateUserDto, ApplicationUser>();
        }
    }
}
