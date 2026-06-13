using FluentValidation;
using GazaReliefHub.Application.DTOs.Family;

namespace GazaReliefHub.Application.Validators
{
    public class CreateFamilyMemberValidator : AbstractValidator<CreateFamilyMemberDto>
    {
        public CreateFamilyMemberValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("اسم الفرد مطلوب")
                .MinimumLength(3).WithMessage("الاسم يجب أن يكون 3 أحرف على الأقل")
                .MaximumLength(100).WithMessage("الاسم يجب أن لا يتجاوز 100 حرف");

            RuleFor(x => x.NationalId)
                .NotEmpty().WithMessage("رقم الهوية مطلوب")
                .Length(9).WithMessage("رقم الهوية يجب أن يكون 9 أرقام بالضبط")
                .Matches("^[0-9]+$").WithMessage("رقم الهوية يجب أن يحتوي على أرقام فقط");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("تاريخ الميلاد مطلوب")
                .LessThan(DateTime.UtcNow).WithMessage("تاريخ الميلاد غير صحيح")
                .GreaterThan(DateTime.UtcNow.AddYears(-120)).WithMessage("تاريخ الميلاد غير منطقي");

            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("الجنس غير صحيح");

            RuleFor(x => x.SpecialCase)
                .IsInEnum().WithMessage("الحالة الخاصة غير صحيحة");

            RuleFor(x => x.SpecialCaseDetails)
                .MaximumLength(500).WithMessage("تفاصيل الحالة الخاصة يجب أن لا تتجاوز 500 حرف");
        }
    }
}