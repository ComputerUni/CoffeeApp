using FluentValidation;
using JwtWithIdentity.API.DTOs.WorkingHourDtos;

namespace JwtWithIdentity.API.Validations.WorkingHourValidators
{
    public class CreateWorkingHourValidator : AbstractValidator<CreateWorkingHourDto>
    {
        public CreateWorkingHourValidator()
        {
            RuleFor(x => x.Days).NotEmpty().WithMessage("Gün bilgisi boş bırakılamaz.");
            RuleFor(x => x.Hours).NotEmpty().WithMessage("Saat bilgisi boş bırakılamaz.");
        }
    }
}
