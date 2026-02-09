using QualiTask.Dto.Request;
using QualiTask.Dto.Response;

namespace QualiTask.Services.Interfaces
{
    public interface IProductService
    {
        // عرض كل المنتجات
        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();

        // عرض منتج واحد بالـ ID
        Task<ProductResponseDto?> GetProductByIdAsync(int id);

        // إضافة منتج جديد
        Task<ProductResponseDto> CreateProductAsync(ProductRequestDto dto);

        // تحديث بيانات منتج
        Task UpdateProductAsync(int id, ProductRequestDto dto);

        // حذف منتج
        Task DeleteProductAsync(int id);
    }
}
