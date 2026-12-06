using FluentValidation;
using JwtWithIdentity.API.DTOs.SpecialOfferDtos;

namespace JwtWithIdentity.API.Validations.SpecialOfferValidators
{
    public class UpdateSpecialOfferValidator : AbstractValidator<UpdateSpecialOfferDto>
    {
        public UpdateSpecialOfferValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz özel teklif ID.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Kampanya başlığı boş bırakılamaz.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Kampanya açıklaması boş bırakılamaz.");
        }
    }
}
