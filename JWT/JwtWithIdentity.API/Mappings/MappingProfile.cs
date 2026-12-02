using AutoMapper;
using JwtWithIdentity.API.DTOs.AboutDtos;
using JwtWithIdentity.API.Entities;

namespace JwtWithIdentity.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<About, ResultAboutDto>();
            CreateMap<About, CreateAboutDto>().ReverseMap();
            CreateMap<About, UpdateAboutDto>().ReverseMap();
        }
    }
}
