using FluentValidation;
using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Entities;
using QualiTask.Repositery.interfaces;
using QualiTask.Services.Interfaces;

namespace QualiTask.Services.Implementation
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IValidator<ProductRequestDto> _validator;

        public ProductService(IGenericRepository<Product> productRepo, IValidator<ProductRequestDto> validator)
        {
            _productRepo = productRepo;
            _validator = validator;
        }

        // 1. جلب كل المنتجات
        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        {
            var products = await _productRepo.GetAllAsync();
            return products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                
            });
        }

        // 2. جلب منتج واحد بالـ ID
        public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return null;

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                
            };
        }

        // 3. إضافة منتج جديد
        public async Task<ProductResponseDto> CreateProductAsync(ProductRequestDto dto)
        {
            // Validation
            var valResult = await _validator.ValidateAsync(dto);
            if (!valResult.IsValid)
                throw new Exception(string.Join(" - ", valResult.Errors.Select(e => e.ErrorMessage)));

            // Mapping
            var product = new Product
            {
                Name = dto.Name,
                
            };

            await _productRepo.AddAsync(product);
            await _productRepo.Saving();

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
               
            };
        }

        // 4. تحديث منتج
        public async Task UpdateProductAsync(int id, ProductRequestDto dto)
        {
            // Validation
            var valResult = await _validator.ValidateAsync(dto);
            if (!valResult.IsValid)
                throw new Exception(string.Join(" - ", valResult.Errors.Select(e => e.ErrorMessage)));

            var existingProduct = await _productRepo.GetByIdAsync(id);
            if (existingProduct == null)
                throw new Exception("المنتج المطلوب تحديثه غير موجود.");

            // Update values
            existingProduct.Name = dto.Name;
            

            _productRepo.Update(existingProduct);
            await _productRepo.Saving();
        }

        // 5. حذف منتج
        public async Task DeleteProductAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                throw new Exception("المنتج غير موجود بالفعل.");

            _productRepo.Remove(product);
            await _productRepo.Saving();
        }
    }
}
