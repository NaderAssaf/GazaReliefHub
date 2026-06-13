using FluentValidation;
using GazaReliefHub.Application.DTOs.Family;

namespace GazaReliefHub.Application.Validators
{
    public class CreateFamilyValidator : AbstractValidator<CreateFamilyDto>
    {
        public CreateFamilyValidator()
        {
            RuleFor(x => x.FamilyHeadName)
                .NotEmpty().WithMessage("اسم رب العائلة مطلوب")
                .MinimumLength(3).WithMessage("الاسم يجب أن يكون 3 أحرف على الأقل")
                .MaximumLength(100).WithMessage("الاسم يجب أن لا يتجاوز 100 حرف");

            RuleFor(x => x.NationalId)
                .NotEmpty().WithMessage("رقم الهوية مطلوب")
                .Length(9).WithMessage("رقم الهوية يجب أن يكون 9 أرقام بالضبط")
                .Matches("^[0-9]+$").WithMessage("رقم الهوية يجب أن يحتوي على أرقام فقط");

            RuleFor(x => x.PinCode)
                .NotEmpty().WithMessage("كلمة السر مطلوبة")
                .Length(4).WithMessage("كلمة السر يجب أن تكون 4 أرقام بالضبط")
                .Matches("^[0-9]+$").WithMessage("كلمة السر يجب أن تحتوي على أرقام فقط");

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

            // التحقق من الأفراد
            RuleFor(x => x.Members)
                .NotEmpty().WithMessage("يجب إضافة فرد واحد على الأقل")
                .Must(members => members.Count <= 20)
                .WithMessage("عدد أفراد العائلة لا يمكن أن يتجاوز 20 فرداً");

            // التحقق من كل فرد باستخدام الـ Validator الخاص به
            RuleForEach(x => x.Members)
                .SetValidator(new CreateFamilyMemberValidator());

            // التحقق من وجود رب عائلة واحد فقط
            RuleFor(x => x.Members)
                .Must(members => members.Count(m => m.IsHeadOfFamily) == 1)
                .WithMessage("يجب تحديد رب عائلة واحد فقط");

            // التحقق من عدم تكرار أرقام الهوية داخل نفس الطلب
            RuleFor(x => x.Members)
                .Must(members =>
                {
                    var ids = members.Select(m => m.NationalId).ToList();
                    return ids.Count == ids.Distinct().Count();
                })
                .WithMessage("يوجد تكرار في أرقام الهوية داخل نفس الطلب");
        }
    }
}