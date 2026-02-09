using FluentValidation;
using QualiTask.Dto.Request;

namespace QualiTask.Validation
{
    public class CartItemCreateDtoValidator : AbstractValidator<CartItemCreateDto>
    {
        public CartItemCreateDtoValidator()
        {
            RuleFor(x => x.SessionId)
                .NotEmpty().WithMessage("الـ SessionId مطلوب لتعريف سلة التسوق.");

            RuleFor(x => x.ProductPriceId)
                .GreaterThan(0).WithMessage("يجب اختيار منتج صحيح.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("الكمية يجب أن تكون 1 على الأقل.");
        }
    }
}
