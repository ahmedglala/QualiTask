using FluentValidation;
using QualiTask.Dto.Request;

namespace QualiTask.Validation
{
    public class ProductPriceCreateDtoValidator : AbstractValidator<ProductPriceCreateDto>
    {
        public ProductPriceCreateDtoValidator()
        {
            // التحقق من اسم المنتج
            RuleFor(x => x.ProductName)
                .NotEmpty().WithMessage("اسم المنتج مطلوب")
                .NotNull().WithMessage("اسم المنتج لا يمكن أن يكون فارغاً")
                .MinimumLength(2).WithMessage("اسم المنتج يجب أن يكون على الأقل حرفين")
                .MaximumLength(100).WithMessage("اسم المنتج يجب ألا يتجاوز 100 حرف");
                
                

            // التحقق من اسم المنطقة
            RuleFor(x => x.RegionName)
                .NotEmpty().WithMessage("اسم المنطقة مطلوب")
                .NotNull().WithMessage("اسم المنطقة لا يمكن أن يكون فارغاً")
                .MinimumLength(2).WithMessage("اسم المنطقة يجب أن يكون على الأقل حرفين")
                .MaximumLength(50).WithMessage("اسم المنطقة يجب ألا يتجاوز 50 حرف");

            // التحقق من اسم المورد
            RuleFor(x => x.SupplierName)
                .NotEmpty().WithMessage("اسم المورد مطلوب")
                .NotNull().WithMessage("اسم المورد لا يمكن أن يكون فارغاً")
                .MinimumLength(2).WithMessage("اسم المورد يجب أن يكون على الأقل حرفين")
                .MaximumLength(100).WithMessage("اسم المورد يجب ألا يتجاوز 100 حرف");

            // التحقق من السعر
            RuleFor(x => x.Price)
                .NotEmpty().WithMessage("السعر مطلوب")
                .GreaterThan(0).WithMessage("السعر يجب أن يكون أكبر من صفر")
                
                .ScalePrecision(2, 10).WithMessage("السعر يجب أن يحتوي على رقمين عشريين كحد أقصى");
        }
    }
}
