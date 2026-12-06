using FluentValidation;
using JwtWithIdentity.API.DTOs.WorkingHourDtos;

namespace JwtWithIdentity.API.Validations.WorkingHourValidators
{
    public class UpdateWorkingHourValidator : AbstractValidator<UpdateWorkingHourDto>
    {
        public UpdateWorkingHourValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz çalışma saati ID.");
            RuleFor(x => x.Days).NotEmpty().WithMessage("Gün bilgisi boş bırakılamaz.");
            RuleFor(x => x.Hours).NotEmpty().WithMessage("Saat bilgisi boş bırakılamaz.");
        }
    }
}
