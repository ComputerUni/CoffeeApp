using FluentValidation;
using JwtWithIdentity.API.DTOs.AboutDtos;

namespace JwtWithIdentity.API.Validations.AboutValidators
{
    public class UpdateAboutValidator : AbstractValidator<UpdateAboutDto>
    {
        public UpdateAboutValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz Hakkımızda ID.");
            RuleFor(x => x.Subtitle).NotEmpty().WithMessage("Alt başlık alanı boş bırakılamaz.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Ana başlık alanı boş bırakılamaz.");
            RuleFor(x => x.StoryTitle).NotEmpty().WithMessage("Hikayemiz başlığı boş bırakılamaz.");
            RuleFor(x => x.StoryDescription).NotEmpty().WithMessage("Hikayemiz açıklaması boş bırakılamaz.");
            RuleFor(x => x.StorySubDescription).NotEmpty().WithMessage("Hikayemiz alt açıklaması boş bırakılamaz.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Görsel URL alanı boş bırakılamaz.");
            RuleFor(x => x.VisionTitle).NotEmpty().WithMessage("Vizyon başlığı boş bırakılamaz.");
            RuleFor(x => x.VisionDescription).NotEmpty().WithMessage("Vizyon açıklaması boş bırakılamaz.");
            RuleFor(x => x.VisionItem1).NotEmpty().WithMessage("Vizyon 1. madde boş bırakılamaz.");
            RuleFor(x => x.VisionItem2).NotEmpty().WithMessage("Vizyon 2. madde boş bırakılamaz.");
            RuleFor(x => x.VisionItem3).NotEmpty().WithMessage("Vizyon 3. madde boş bırakılamaz.");
        }
    }
}
