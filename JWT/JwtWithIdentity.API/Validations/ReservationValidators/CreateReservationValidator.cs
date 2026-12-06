using FluentValidation;
using JwtWithIdentity.API.DTOs.ReservationDtos;

namespace JwtWithIdentity.API.Validations.ReservationValidators
{
    public class CreateReservationValidator : AbstractValidator<CreateReservationDto>
    {
        public CreateReservationValidator()
        {
            RuleFor(x => x.Name)
                 .NotEmpty().WithMessage("Ad Soyad alanı boş bırakılamaz.")
                 .MinimumLength(2).WithMessage("Ad Soyad en az 2 karakter olmalıdır.")
                 .MaximumLength(100).WithMessage("Ad Soyad en fazla 100 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
                .EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.ReservationDate)
                .NotEmpty().WithMessage("Rezervasyon tarihi seçilmelidir.")
                .Must(date => date.Date >= DateTime.Today)
                .WithMessage("Geçmiş bir tarihe rezervasyon oluşturulamaz.");

            RuleFor(x => x.ReservationTime)
                .NotEmpty().WithMessage("Rezervasyon saati seçilmelidir.");

            RuleFor(x => x.PersonCount)
                .InclusiveBetween(1, 20).WithMessage("Kişi sayısı 1 ile 20 arasında olmalıdır.");

            RuleFor(x => x.Message)
                .MaximumLength(500).WithMessage("Notunuz en fazla 500 karakter olabilir.")
                .When(x => !string.IsNullOrWhiteSpace(x.Message));
        }
    }
}
