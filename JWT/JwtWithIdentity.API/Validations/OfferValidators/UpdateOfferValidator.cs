using FluentValidation;
using JwtWithIdentity.API.DTOs.OfferDtos;

namespace JwtWithIdentity.API.Validations.OfferValidators
{
    public class UpdateOfferValidator : AbstractValidator<UpdateOfferDto>
    {
        public UpdateOfferValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz teklif ID.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("İndirim başlığı boş bırakılamaz.");
            RuleFor(x => x.Subtitle).NotEmpty().WithMessage("Alt başlık boş bırakılamaz.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama alanı boş bırakılamaz.");
        }
    }
}
