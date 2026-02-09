using QualiTask.Dto.Request;
using QualiTask.Dto.Response;

namespace QualiTask.Services.Interfaces
{
    public interface IOrderService
    {
        // إنشاء طلب من السلة
        Task<OrderResponseDto> CreateOrderFromCartAsync(OrderCreateDto dto);

        // جلب كل الطلبات
        Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync();

        // جلب طلب واحد
        Task<OrderResponseDto?> GetOrderByIdAsync(int id);

        // تحديث حالة الطلب
        Task UpdateOrderStatusAsync(int id, string status);

        // حذف طلب
        Task DeleteOrderAsync(int id);
    }
}

