using FluentValidation;
using JwtWithIdentity.API.DTOs.SpecialOfferDtos;

namespace JwtWithIdentity.API.Validations.SpecialOfferValidators
{
    public class CreateSpecialOfferValidator : AbstractValidator<CreateSpecialOfferDto>
    {
        public CreateSpecialOfferValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Kampanya başlığı boş bırakılamaz.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Kampanya açıklaması boş bırakılamaz.");
        }
    }
}
