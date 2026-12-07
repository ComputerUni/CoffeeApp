using FluentValidation;
using JwtWithIdentity.API.Validations.ReservationValidators;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Extensions
{
    public static class ValidationExtensions
    {
        public static void AddValidationServices(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<CreateReservationValidator>();


            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });
        }
    }
}
