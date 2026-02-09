using FluentValidation;
using QualiTask.Dto.Request;

namespace QualiTask.Validation
{
    public class ProductValidator : AbstractValidator<ProductRequestDto>
    {
        public ProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("اسم المنتج مطلوب")
                .MaximumLength(100).WithMessage("الاسم ميزيدش عن 100 حرف");


        }
    }


}

