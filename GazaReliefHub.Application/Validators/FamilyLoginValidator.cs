using FluentValidation;
using GazaReliefHub.Application.DTOs.Family;

namespace GazaReliefHub.Application.Validators
{
    public class FamilyLoginValidator : AbstractValidator<FamilyLoginDto>
    {
        public FamilyLoginValidator()
        {
            RuleFor(x => x.NationalId)
                .NotEmpty().WithMessage("رقم الهوية مطلوب")
                .Length(9).WithMessage("رقم الهوية يجب أن يكون 9 أرقام بالضبط")
                .Matches("^[0-9]+$").WithMessage("رقم الهوية يجب أن يحتوي على أرقام فقط");

            RuleFor(x => x.PinCode)
                .NotEmpty().WithMessage("كلمة السر مطلوبة")
                .Length(4).WithMessage("كلمة السر يجب أن تكون 4 أرقام بالضبط")
                .Matches("^[0-9]+$").WithMessage("كلمة السر يجب أن تحتوي على أرقام فقط");
        }
    }
}