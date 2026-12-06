using FluentValidation;
using JwtWithIdentity.API.Validations.ReservationValidators;

namespace JwtWithIdentity.API.Extensions
{
    public static class ValidationExtensions
    {
        public static void AddValidationServices(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<CreateReservationValidator>();
        }
    }
}
