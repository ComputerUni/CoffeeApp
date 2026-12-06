using FluentValidation;
using JwtWithIdentity.API.DTOs.BannerDtos;

namespace JwtWithIdentity.API.Validations.BannerValidators
{
    public class CreateBannerValidator : AbstractValidator<CreateBannerDto>
    {
        public CreateBannerValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık alanı boş bırakılamaz.");
            RuleFor(x => x.Subtitle).NotEmpty().WithMessage("Alt başlık alanı boş bırakılamaz.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Görsel URL alanı boş bırakılamaz.");
        }
    }
}
