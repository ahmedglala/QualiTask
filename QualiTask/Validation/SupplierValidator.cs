using FluentValidation;
using QualiTask.Dto.Request;

namespace QualiTask.Validation
{
    public class SupplierValidator : AbstractValidator<SupplierRequestDto>
    {
        public SupplierValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("اسم المورد إلزامي")
                .Length(3, 100).WithMessage("الاسم لازم يكون بين 3 لـ 100 حرف");

            RuleFor(x => x.ContactInfo)
                .EmailAddress().WithMessage("صيغة البريد الإلكتروني غير صحيحة")
                .When(x => !string.IsNullOrEmpty(x.ContactInfo)); // يشتغل بس لو مبعوت

            
        }
    }
}
