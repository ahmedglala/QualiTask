using Microsoft.EntityFrameworkCore;
using QualiTask.DataBase;
using QualiTask.Entities;
using QualiTask.Repositery.implementation;
using QualiTask.Repositery.Interfaces;

namespace QualiTask.Repositery.Implementation
{
    public class ProductPriceRepository : GenericRepository<ProductPrice>, IProductPriceRepository
    {
        public ProductPriceRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ProductPrice>> GetAllWithDetailsAsync()
        {
            return await base._dbSet
                .Include(p => p.Product)
                .Include(p => p.Region)
                .Include(p => p.Supplier)
                .ToListAsync();
        }
    }
}
