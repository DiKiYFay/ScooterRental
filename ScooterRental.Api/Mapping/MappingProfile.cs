using AutoMapper;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Models;

namespace ScooterRental.Api.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Службові поля користувача не можна заповнити з DTO.
            CreateMap<RegisterDto, User>()
                .ForMember(u => u.Email, o => o.MapFrom(d => d.Email.Trim().ToLowerInvariant()))
                .ForMember(u => u.Role, o => o.Ignore())
                .ForMember(u => u.PasswordHash, o => o.Ignore());

            CreateMap<CreateUserDto, User>()
                .IncludeBase<RegisterDto, User>()
                .ForMember(u => u.Role, o => o.MapFrom(d => d.Role));

            CreateMap<UpdateUserDto, User>();
            CreateMap<User, UserResponseDto>();

            CreateMap<CreateScooterDto, Scooter>();
            CreateMap<UpdateScooterDto, Scooter>();
            CreateMap<Scooter, ScooterResponseDto>();

            CreateMap<StartRentalDto, Rental>();
            CreateMap<UpdateRentalDto, Rental>();
            CreateMap<Rental, RentalResponseDto>();
        }
    }
}
