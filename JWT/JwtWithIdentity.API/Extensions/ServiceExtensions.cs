using JwtWithIdentity.API.Context;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Mappings;
using JwtWithIdentity.API.Options;
using JwtWithIdentity.API.Repositories.Abouts;
using JwtWithIdentity.API.Repositories.Banners;
using JwtWithIdentity.API.Repositories.Categories;
using JwtWithIdentity.API.Repositories.ContactInfos;
using JwtWithIdentity.API.Repositories.Contacts;
using JwtWithIdentity.API.Repositories.Dashboards;
using JwtWithIdentity.API.Repositories.GenericRepositories;
using JwtWithIdentity.API.Repositories.Offers;
using JwtWithIdentity.API.Repositories.Products;
using JwtWithIdentity.API.Repositories.Reservations;
using JwtWithIdentity.API.Repositories.Services;
using JwtWithIdentity.API.Repositories.SocialMedias;
using JwtWithIdentity.API.Repositories.SpecialOffers;
using JwtWithIdentity.API.Repositories.Subscribers;
using JwtWithIdentity.API.Repositories.Testimonials;
using JwtWithIdentity.API.Repositories.WorkingHours;
using JwtWithIdentity.API.Services.AboutServices;
using JwtWithIdentity.API.Services.BannerServices;
using JwtWithIdentity.API.Services.CategoryServices;
using JwtWithIdentity.API.Services.ContactInfoServices;
using JwtWithIdentity.API.Services.ContactServices;
using JwtWithIdentity.API.Services.DashboardServices;
using JwtWithIdentity.API.Services.JwtServices;
using JwtWithIdentity.API.Services.MailServices;
using JwtWithIdentity.API.Services.OfferServices;
using JwtWithIdentity.API.Services.ProductServices;
using JwtWithIdentity.API.Services.ReservationServices;
using JwtWithIdentity.API.Services.ServiceServices;
using JwtWithIdentity.API.Services.SocialMediaServices;
using JwtWithIdentity.API.Services.SpecialOfferServices;
using JwtWithIdentity.API.Services.SubscriberServices;
using JwtWithIdentity.API.Services.TestimonialServices;
using JwtWithIdentity.API.Services.WorkingHourServices;
using JwtWithIdentity.API.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace JwtWithIdentity.API.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddRepositoryServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<IAboutRepository, AboutRepository>();
            services.AddScoped<IBannerRepository, BannerRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IContactInfoRepository, ContactInfoRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IReservationRepository, ReservationRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<ISpecialOfferRepository, SpecialOfferRepository>();
            services.AddScoped<ISubscriberRepository, SubscriberRepository>();
            services.AddScoped<ITestimonialRepository, TestimonialRepository>();
            services.AddScoped<ISocialMediaRepository, SocialMediaRepository>();
            services.AddScoped<IWorkingHourRepository, WorkingHourRepository>();
            services.AddScoped<IOfferRepository, OfferRepository>();
            services.AddScoped<IDashboardRepository, DashboardRepository>();
        }

        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);
            services.AddScoped<IAboutService, AboutService>();
            services.AddScoped<IBannerService, BannerService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IContactInfoService, ContactInfoService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IReservationService, ReservationService>();
            services.AddScoped<IServiceService, ServiceService>();
            services.AddScoped<ISpecialOfferService, SpecialOfferService>();
            services.AddScoped<ISubscriberService, SubscriberService>();
            services.AddScoped<ITestimonialService, TestimonialService>();
            services.AddScoped<ISocialMediaService, SocialMediaService>();
            services.AddScoped<IWorkingHourService, WorkingHourService>();
            services.AddScoped<IOfferService, OfferService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IMailService, MailService>();
        }

        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });


            
            services.Configure<JwtOptions>(configuration.GetSection(nameof(JwtOptions)));
            services.Configure<MailSettings>(configuration.GetSection(nameof(MailSettings)));

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<AppDbContext>();


            var jwtOptions = configuration.GetSection(nameof(JwtOptions)).Get<JwtOptions>();

            services.AddAuthentication(config =>
            {
                config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = ClaimTypes.Role
                };
            });

        }

    }
}
