using FluentValidation;
using JwtWithIdentity.API.DTOs.TestimonialDtos;

namespace JwtWithIdentity.API.Validations.TestimonialValidators
{
    public class UpdateTestimonialValidator : AbstractValidator<UpdateTestimonialDto>
    {
        public UpdateTestimonialValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz referans ID.");
            RuleFor(x => x.ClientName).NotEmpty().WithMessage("Müşteri adı boş bırakılamaz.");
            RuleFor(x => x.Profession).NotEmpty().WithMessage("Meslek / Unvan alanı boş bırakılamaz.");
            RuleFor(x => x.Comment)
                .NotEmpty().WithMessage("Yorum alanı boş bırakılamaz.")
                .MaximumLength(500).WithMessage("Yorum en fazla 500 karakter olabilir.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Görsel URL alanı boş bırakılamaz.");
        }
    }
}
