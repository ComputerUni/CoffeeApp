using FluentValidation;
using JwtWithIdentity.API.DTOs.ContactInfoDtos;

namespace JwtWithIdentity.API.Validations.ContactInfoValidators
{
    public class UpdateContactInfoValidator : AbstractValidator<UpdateContactInfoDto>
    {
        public UpdateContactInfoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz iletişim bilgisi ID.");
            RuleFor(x => x.Address).NotEmpty().WithMessage("Adres alanı boş bırakılamaz.");
            RuleFor(x => x.Phone).NotEmpty().WithMessage("Telefon numarası boş bırakılamaz.");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");
        }
    }
}
