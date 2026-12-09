using AutoMapper;
using JwtWithIdentity.API.DTOs.AboutDtos;
using JwtWithIdentity.API.DTOs.BannerDtos;
using JwtWithIdentity.API.DTOs.CategoryDtos;
using JwtWithIdentity.API.DTOs.ContactDtos;
using JwtWithIdentity.API.DTOs.ContactInfoDtos;
using JwtWithIdentity.API.DTOs.OfferDtos;
using JwtWithIdentity.API.DTOs.ProductDtos;
using JwtWithIdentity.API.DTOs.ReservationDtos;
using JwtWithIdentity.API.DTOs.ServiceDtos;
using JwtWithIdentity.API.DTOs.SocialMediaDtos;
using JwtWithIdentity.API.DTOs.SpecialOfferDtos;
using JwtWithIdentity.API.DTOs.SubscriberDtos;
using JwtWithIdentity.API.DTOs.TestimonialDtos;
using JwtWithIdentity.API.DTOs.WorkingHourDtos;
using JwtWithIdentity.API.Entities;

namespace JwtWithIdentity.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, ResultCategoryDto>();
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, CategoryWithProductsDto>();


            CreateMap<About, ResultAboutDto>();
            CreateMap<About, CreateAboutDto>().ReverseMap();
            CreateMap<About, UpdateAboutDto>().ReverseMap();

            CreateMap<Banner, ResultBannerDto>();
            CreateMap<Banner, CreateBannerDto>().ReverseMap();
            CreateMap<Banner, UpdateBannerDto>().ReverseMap();

            CreateMap<Contact, ResultContactDto>();
            CreateMap<Contact, CreateContactDto>().ReverseMap();
            CreateMap<Contact, UpdateContactDto>().ReverseMap();
            CreateMap<Contact, ReplyContactDto>().ReverseMap();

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

            CreateMap<Service, ResultServiceDto>();
            CreateMap<Service, CreateServiceDto>().ReverseMap();
            CreateMap<Service, UpdateServiceDto>().ReverseMap();

            CreateMap<SpecialOffer, ResultSpecialOfferDto>();
            CreateMap<SpecialOffer, CreateSpecialOfferDto>().ReverseMap();
            CreateMap<SpecialOffer, UpdateSpecialOfferDto>().ReverseMap();

            CreateMap<Testimonial, ResultTestimonialDto>();
            CreateMap<Testimonial, CreateTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, UpdateTestimonialDto>().ReverseMap();

            CreateMap<Subscriber, ResultSubscriberDto>();
            CreateMap<Subscriber, CreateSubscriberDto>().ReverseMap();

            CreateMap<SocialMedia, ResultSocialMediaDto>();
            CreateMap<SocialMedia, CreateSocialMediaDto>().ReverseMap();
            CreateMap<SocialMedia, UpdateSocialMediaDto>().ReverseMap(); 

            CreateMap<WorkingHour, ResultWorkingHourDto>();
            CreateMap<WorkingHour, CreateWorkingHourDto>().ReverseMap();
            CreateMap<WorkingHour, UpdateWorkingHourDto>().ReverseMap();

            CreateMap<Offer, ResultOfferDto>();
            CreateMap<Offer, CreateOfferDto>().ReverseMap();
            CreateMap<Offer, UpdateOfferDto>().ReverseMap();
        }
    }
}
