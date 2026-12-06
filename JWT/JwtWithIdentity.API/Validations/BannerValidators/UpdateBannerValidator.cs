using FluentValidation;
using JwtWithIdentity.API.DTOs.BannerDtos;

namespace JwtWithIdentity.API.Validations.BannerValidators
{
    public class UpdateBannerValidator : AbstractValidator<UpdateBannerDto>
    {
        public UpdateBannerValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz banner ID.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık alanı boş bırakılamaz.");
            RuleFor(x => x.Subtitle).NotEmpty().WithMessage("Alt başlık alanı boş bırakılamaz.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Görsel URL alanı boş bırakılamaz.");
        }
    }
}
