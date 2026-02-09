using QualiTask.Dto.Request;
using QualiTask.Dto.Response;

namespace QualiTask.Services.Interfaces
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierResponseDto>> GetAllSuppliersAsync();

        // عرض مورد واحد بالتفصيل
        Task<SupplierResponseDto?> GetSupplierByIdAsync(int id);

        // إضافة مورد جديد (بتاخد Request DTO وترجع Response DTO)
        Task<SupplierResponseDto> CreateSupplierAsync(SupplierRequestDto dto);

        // تحديث بيانات مورد
        Task UpdateSupplierAsync(int id, SupplierRequestDto dto);

        // حذف مورد
        Task DeleteSupplierAsync(int id);
    }
}
