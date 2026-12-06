using FluentValidation;
using JwtWithIdentity.API.DTOs.ServiceDtos;

namespace JwtWithIdentity.API.Validations.ServiceValidators
{
    public class CreateServiceValidator : AbstractValidator<CreateServiceDto>
    {
        public CreateServiceValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Hizmet başlığı boş bırakılamaz.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Hizmet açıklaması boş bırakılamaz.");
            RuleFor(x => x.Icon).NotEmpty().WithMessage("İkon sınıfı boş bırakılamaz.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Görsel URL alanı boş bırakılamaz.");
        }
    }
}
