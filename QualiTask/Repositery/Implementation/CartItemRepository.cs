using Microsoft.EntityFrameworkCore;
using QualiTask.DataBase;
using QualiTask.Entities;
using QualiTask.Repositery.implementation;
using QualiTask.Repositery.Interfaces;

namespace QualiTask.Repositery.Implementation
{
    public class CartItemRepository : GenericRepository<CartItem>, ICartItemRepository
    {
        public CartItemRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<CartItem>> GetAllWithDetailsAsync()
        {
            return await base._dbSet
                .Include(c => c.Order)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Product)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Region)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Supplier)
                .ToListAsync();
        }

        public async Task<CartItem?> GetByIdWithDetailsAsync(int id)
        {
            return await base._dbSet
                .Include(c => c.Order)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Product)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Region)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Supplier)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        //هات كل الى مهتم بيها  من غير اوردر والى اطلبت فى اوردر 
        public async Task<IEnumerable<CartItem>> GetCartItemsBySessionIdAsync(string sessionId)
        {
            return await base._dbSet
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Product)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Region)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Supplier)
                .Where(c => c.SessionId == sessionId)
                .ToListAsync();
        }

        // الحاجات الى ملهاش اوردر بس اليوزر مهتم بيها 
        public async Task<IEnumerable<CartItem>> GetActiveCartItemsBySessionIdAsync(string sessionId)
        {
            return await base._dbSet
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Product)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Region)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Supplier)
                .Where(c => c.SessionId == sessionId && c.OrderId == null) // 🔥 المهم
                .ToListAsync();
        }

        // اجيبو من الاوردر
        public async Task<IEnumerable<CartItem>> GetCartItemsByOrderIdAsync(int orderId)
        {
            return await base._dbSet
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Product)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Region)
                .Include(c => c.ProductPrice)
                    .ThenInclude(pp => pp.Supplier)
                .Where(c => c.OrderId == orderId)
                .ToListAsync();
        }
    }
}
