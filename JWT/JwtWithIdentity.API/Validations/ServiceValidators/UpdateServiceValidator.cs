using FluentValidation;
using JwtWithIdentity.API.DTOs.ServiceDtos;

namespace JwtWithIdentity.API.Validations.ServiceValidators
{
    public class UpdateServiceValidator : AbstractValidator<UpdateServiceDto>
    {
        public UpdateServiceValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz hizmet ID.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Hizmet başlığı boş bırakılamaz.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Hizmet açıklaması boş bırakılamaz.");
            RuleFor(x => x.Icon).NotEmpty().WithMessage("İkon sınıfı boş bırakılamaz.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Görsel URL alanı boş bırakılamaz.");
        }
    }
}
