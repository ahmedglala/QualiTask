using QualiTask.Entities;
using QualiTask.Repositery.interfaces;

namespace QualiTask.Repositery.Interfaces
{
    public interface ICartItemRepository : IGenericRepository<CartItem>
    {
        Task<IEnumerable<CartItem>> GetAllWithDetailsAsync();
        Task<CartItem?> GetByIdWithDetailsAsync(int id);
        //دي بجيب فيه كل حاجة تاريخ الى داخل بنفس السيشن سواء باوردر او م غير
        Task<IEnumerable<CartItem>> GetCartItemsBySessionIdAsync(string sessionId);

        //دي الحاجات الى من غير اوردر دي الحاجت الى انت ممكن تكون حطيتها فى الكارت ومهتم بيها
        Task<IEnumerable<CartItem>> GetActiveCartItemsBySessionIdAsync(string sessionId);

        //دي الى من اوردرك
        Task<IEnumerable<CartItem>> GetCartItemsByOrderIdAsync(int orderId);

    }
}
