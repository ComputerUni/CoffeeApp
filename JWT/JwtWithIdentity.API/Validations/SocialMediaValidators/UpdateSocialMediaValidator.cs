using FluentValidation;
using JwtWithIdentity.API.DTOs.SocialMediaDtos;

namespace JwtWithIdentity.API.Validations.SocialMediaValidators
{
    public class UpdateSocialMediaValidator : AbstractValidator<UpdateSocialMediaDto>
    {
        public UpdateSocialMediaValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz sosyal medya ID.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Platform adı boş bırakılamaz.");
            RuleFor(x => x.Icon).NotEmpty().WithMessage("İkon sınıfı boş bırakılamaz.");
            RuleFor(x => x.Url).NotEmpty().WithMessage("Bağlantı adresi (URL) boş bırakılamaz.");
        }
    }
}
