using AutoMapper;
using JwtWithIdentity.API.DTOs.AboutDtos;
using JwtWithIdentity.API.DTOs.BannerDtos;
using JwtWithIdentity.API.DTOs.ContactDtos;
using JwtWithIdentity.API.DTOs.ContactInfoDtos;
using JwtWithIdentity.API.DTOs.ProductDtos;
using JwtWithIdentity.API.DTOs.ReservationDtos;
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

            CreateMap<Banner, ResultBannerDto>();
            CreateMap<Banner, CreateBannerDto>().ReverseMap();
            CreateMap<Banner, UpdateBannerDto>().ReverseMap();

            CreateMap<Contact, ResultContactDto>();
            CreateMap<Contact, CreateContactDto>().ReverseMap();
            CreateMap<Contact, UpdateContactDto>().ReverseMap();

            CreateMap<ContactInfo, ResultContactInfoDto>();
            CreateMap<ContactInfo, CreateContactInfoDto>().ReverseMap();
            CreateMap<ContactInfo, UpdateContactInfoDto>().ReverseMap();

            CreateMap<Product, ResultProductDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
            CreateMap<Product, CreateProductDto>().ReverseMap();
            CreateMap<Product, UpdateProductDto>().ReverseMap();

            CreateMap<Reservation, ResultReservationDto>();
            CreateMap<Reservation, CreateReservationDto>().ReverseMap();
            CreateMap<Reservation, UpdateReservationDto>().ReverseMap();
        }
    }
}
