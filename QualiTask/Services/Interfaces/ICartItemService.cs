using QualiTask.Dto.Request;
using QualiTask.Dto.Response;

namespace QualiTask.Services.Interfaces
{
    public interface ICartItemService
    {
        Task<CartItemResponseDto> AddCartItemAsync(CartItemCreateDto dto);
        Task<IEnumerable<CartItemResponseDto>> GetAllCartItemsAsync();
        Task<CartItemResponseDto?> GetCartItemByIdAsync(int id);

        //اجيب الى فى السله 
        Task<IEnumerable<CartItemResponseDto>> GetCartItemsBySessionIdAsync(string sessionId);

        //اجيب السعر الكلي 
        Task<decimal> GetCartTotalBySessionIdAsync(string sessionId);

        Task UpdateCartItemQuantityAsync(int id, CartItemUpdateDto dto);
        Task DeleteCartItemAsync(int id);

        //امسح كل الى عملو اليوزر دا الى بالسيشن دي 
        Task ClearCartBySessionIdAsync(string sessionId);
    }
}
