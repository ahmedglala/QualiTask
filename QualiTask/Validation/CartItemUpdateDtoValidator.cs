using FluentValidation;
using QualiTask.Dto.Request;

namespace QualiTask.Validation
{
    public class CartItemUpdateDtoValidator : AbstractValidator<CartItemUpdateDto>
    {
        public CartItemUpdateDtoValidator()
        {
            RuleFor(x => x.Quantity)
                .NotEmpty().WithMessage("يجب تحديد الكمية المطلوبة.")
                .GreaterThan(0).WithMessage("الكمية يجب أن تكون 1 على الأقل.");
        }
    }
}
