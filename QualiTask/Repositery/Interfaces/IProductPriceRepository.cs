using QualiTask.Entities;
using QualiTask.Repositery.interfaces;

namespace QualiTask.Repositery.Interfaces
{
    
        public interface IProductPriceRepository : IGenericRepository<ProductPrice>
        {
            // ميثود لجلب كل الأسعار شاملة الجداول التانية (المنتج، المنطقة، المورد)
            Task<IEnumerable<ProductPrice>> GetAllWithDetailsAsync();
        }
    }

