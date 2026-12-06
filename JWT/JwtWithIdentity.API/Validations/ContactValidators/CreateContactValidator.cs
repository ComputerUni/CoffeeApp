using FluentValidation;
using JwtWithIdentity.API.DTOs.ContactDtos;

namespace JwtWithIdentity.API.Validations.ContactValidators
{
    public class CreateContactValidator : AbstractValidator<CreateContactDto>
    {
        public CreateContactValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ad Soyad alanı boş bırakılamaz.")
                .MinimumLength(2).WithMessage("Ad Soyad en az 2 karakter olmalıdır.")
                .MaximumLength(100).WithMessage("Ad Soyad en fazla 100 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.Subject)
                .NotEmpty().WithMessage("Konu alanı boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Konu en az 3 karakter olmalıdır.")
                .MaximumLength(150).WithMessage("Konu en fazla 150 karakter olabilir.");

            RuleFor(x => x.Message)
                .NotEmpty().WithMessage("Mesaj alanı boş bırakılamaz.")
                .MinimumLength(10).WithMessage("Mesajınız en az 10 karakter olmalıdır.")
                .MaximumLength(1000).WithMessage("Mesajınız en fazla 1000 karakter olabilir.");
        }
    }
}

