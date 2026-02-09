using QualiTask.Dto.Request;
using QualiTask.Dto.Response;

namespace QualiTask.Services.Interfaces
{
    
        public interface IProductPriceService
        {
            // 1. إضافة منتج جديد مع أول تسعيرة ليه (العملية اللي اتفقنا عليها)
            Task<ProductPriceResponseDto> CreateProductWithPriceAsync(ProductPriceCreateDto dto);

            // 2. عرض كل التسعيرات (بما فيها أسامي المنتجات والمناطق والموردين)
            Task<IEnumerable<ProductPriceResponseDto>> GetAllProductPricesAsync();

            // 3. عرض تسعيرة واحدة محددة بالـ ID
            Task<ProductPriceResponseDto?> GetProductPriceByIdAsync(int id);

            // 4. تحديث تسعيرة موجودة (مثلاً تغيير السعر أو تاريخ الصلاحية)
            Task UpdateProductPriceAsync(int id, ProductPriceCreateDto dto);

            // 5. تعطيل تسعيرة (إيقاف السعر بدل الحذف النهائي)
            Task DeactivatePriceAsync(int id);
            Task DeleteProductPriceAsync(int id);
    }
    }

