using FluentValidation;
using JwtWithIdentity.API.DTOs.OfferDtos;

namespace JwtWithIdentity.API.Validations.OfferValidators
{
    public class CreateOfferValidator : AbstractValidator<CreateOfferDto>
    {
        public CreateOfferValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("İndirim başlığı boş bırakılamaz.");
            RuleFor(x => x.Subtitle).NotEmpty().WithMessage("Alt başlık boş bırakılamaz.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama alanı boş bırakılamaz.");
        }
    }
}
