using FluentValidation;
using JwtWithIdentity.API.DTOs.SubscriberDtos;

namespace JwtWithIdentity.API.Validations.SubscriberValidators
{
    public class CreateSubscriberValidator : AbstractValidator<CreateSubscriberDto>
    {
        public CreateSubscriberValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
                .EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi giriniz.");
        }
    }
}
