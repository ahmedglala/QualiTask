using FluentValidation;
using QualiTask.Dto.Request;

namespace QualiTask.Validation
{
    public class RegionCreateValidator : AbstractValidator<RegionCreateDto>
    {
        public RegionCreateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("اسم المنطقة مفعش يكون فاضي")
                .MinimumLength(3).WithMessage("اسم المنطقة لازم يكون 3 حروف على الأقل")
                .MaximumLength(60).WithMessage("اسم المنطقة ميزيدش عن 60 حرف");
        }
    }
}
