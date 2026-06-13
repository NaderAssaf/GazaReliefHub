using FluentValidation;
using GazaReliefHub.Application.DTOs.Family;

namespace GazaReliefHub.Application.Validators
{
    public class UpdateFamilyValidator : AbstractValidator<UpdateFamilyDto>
    {
        public UpdateFamilyValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("رقم الهاتف مطلوب")
                .Matches("^[0-9+]+$").WithMessage("رقم الهاتف غير صحيح")
                .MinimumLength(10).WithMessage("رقم الهاتف يجب أن يكون 10 أرقام على الأقل")
                .MaximumLength(15).WithMessage("رقم الهاتف يجب أن لا يتجاوز 15 رقم");

            RuleFor(x => x.Governorate)
                .NotEmpty().WithMessage("المحافظة مطلوبة")
                .MaximumLength(50).WithMessage("اسم المحافظة طويل جداً");

            RuleFor(x => x.Area)
                .NotEmpty().WithMessage("المنطقة مطلوبة")
                .MaximumLength(100).WithMessage("اسم المنطقة طويل جداً");

            RuleFor(x => x.Camp)
                .MaximumLength(100).WithMessage("اسم المخيم طويل جداً");

            RuleFor(x => x.SpecialCase)
                .IsInEnum().WithMessage("الحالة الخاصة غير صحيحة");

            RuleFor(x => x.SpecialCaseDetails)
                .MaximumLength(500).WithMessage("تفاصيل الحالة الخاصة يجب أن لا تتجاوز 500 حرف");
        }
    }
}