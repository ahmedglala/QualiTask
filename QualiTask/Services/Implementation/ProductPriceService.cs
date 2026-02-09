using FluentValidation;
using Microsoft.EntityFrameworkCore;
using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Entities;
using QualiTask.Repositery.interfaces;
using QualiTask.Repositery.Interfaces;
using QualiTask.Services.Interfaces;
//using System.ComponentModel.DataAnnotations;

namespace QualiTask.Services.Implementation
{
    public class ProductPriceService : IProductPriceService
    {
        private readonly IProductPriceRepository _productPriceRepo;
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<Region> _regionRepo;
        private readonly IGenericRepository<Supplier> _supplierRepo;
        private readonly IValidator<ProductPriceCreateDto> _validator;

        public ProductPriceService(
            IProductPriceRepository productPriceRepo,
            IGenericRepository<Product> productRepo,
            IGenericRepository<Region> regionRepo,
            IGenericRepository<Supplier> supplierRepo,
            IValidator<ProductPriceCreateDto> validator)
        {
            _productPriceRepo = productPriceRepo;
            _productRepo = productRepo;
            _regionRepo = regionRepo;
            _supplierRepo = supplierRepo;
            _validator = validator;
        }

        public async Task<ProductPriceResponseDto> CreateProductWithPriceAsync(ProductPriceCreateDto dto)
        {
            try
            {
                // التحقق من صحة البيانات
                var validationResult = await _validator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    throw new ValidationException(errors);
                }

                // 1. البحث عن المنطقة بالاسم
                var regionName = dto.RegionName.Trim().ToLower();
                var region = await _regionRepo.FindAsync(r => r.Name.ToLower() == regionName);

                if (region == null)
                    throw new Exception($"خطأ: المنطقة '{dto.RegionName}' غير موجودة.");

                // 2. البحث عن المورد بالاسم
                var supplierName = dto.SupplierName.Trim().ToLower();
                var supplier = await _supplierRepo.FindAsync(s => s.Name.ToLower() == supplierName);

                if (supplier == null)
                    throw new Exception($"خطأ: المورد '{dto.SupplierName}' غير موجود.");

                // 3. البحث عن المنتج بالاسم
                var productName = dto.ProductName.Trim().ToLower();
                var productToUse = await _productRepo.FindAsync(p => p.Name.ToLower() == productName);

                if (productToUse == null)
                {
                    // مش موجود؟ نكريت واحد جديد
                    productToUse = new Product
                    {
                        Name = dto.ProductName.Trim()
                    };

                    try
                    {
                        await _productRepo.AddAsync(productToUse);
                        await _productRepo.Saving();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في حفظ المنتج: {ex.InnerException?.Message ?? ex.Message}");
                    }
                }

                //  تعطيل التسعيرات القديمة النشطة
                var existingActivePrice = await _productPriceRepo
                    .FindAsync(p =>
                    p.ProductId == productToUse.Id &&
                    p.RegionId == region.Id &&
                    p.SupplierId == supplier.Id &&
                    p.IsActive == true);

                // لو موجودة، نعطلها
                if (existingActivePrice != null)
                {
                    existingActivePrice.IsActive = false;
                    existingActivePrice.UnactiveAt = DateTime.Now;
                    _productPriceRepo.Update(existingActivePrice);
                    try
                    {
                        await _productPriceRepo.Saving();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في تعطيل التسعيرات القديمة: {ex.InnerException?.Message ?? ex.Message}");
                    }
                }

                // 4. إنشاء سجل السعر الجديد (ProductPrice)
                var priceRecord = new ProductPrice
                {
                    ProductId = productToUse.Id,
                    RegionId = region.Id,
                    SupplierId = supplier.Id,
                    Price = dto.Price,
                    IsActive = true
                };

                try
                {
                    await _productPriceRepo.AddAsync(priceRecord);
                    await _productPriceRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في حفظ التسعيرة: {ex.InnerException?.Message ?? ex.Message}");
                }

                // 5. بناء الـ Response بالأسماء
                return new ProductPriceResponseDto
                {
                    ProductPriceId = priceRecord.Id,
                    ProductName = productToUse.Name,
                    RegionName = region.Name,
                    SupplierName = supplier.Name,
                    Price = priceRecord.Price,
                    IsActive = priceRecord.IsActive,
                    ActiveAt = priceRecord.ActiveAt
                };
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ عام: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<ProductPriceResponseDto>> GetAllProductPricesAsync()
        {
            var prices = await _productPriceRepo.GetAllWithDetailsAsync();

            return prices.Select(p => new ProductPriceResponseDto
            {
                ProductPriceId = p.Id,
                ProductName = p.Product?.Name ?? "N/A",
                RegionName = p.Region?.Name ?? "N/A",
                SupplierName = p.Supplier?.Name ?? "N/A",
                Price = p.Price,
                IsActive = p.IsActive,
                ActiveAt = p.ActiveAt,
                UnactiveAt = p.IsActive ? null : p.UnactiveAt
            }).ToList();
        }

        public async Task<ProductPriceResponseDto?> GetProductPriceByIdAsync(int id)
        {
            var priceQuery = _productPriceRepo.FindAllAsync(x => x.Id == id);

            var p = await priceQuery
                .Include(x => x.Product)
                .Include(x => x.Region)
                .Include(x => x.Supplier)
                .FirstOrDefaultAsync();

            if (p == null) return null;

            return new ProductPriceResponseDto
            {
                ProductPriceId = p.Id,
                ProductName = p.Product?.Name ?? "N/A",
                RegionName = p.Region?.Name ?? "N/A",
                SupplierName = p.Supplier?.Name ?? "N/A",
                Price = p.Price,
                IsActive = p.IsActive,
                ActiveAt = p.ActiveAt,
                UnactiveAt = p.IsActive ? null : p.UnactiveAt
            };
        }

        public async Task DeactivatePriceAsync(int id)
        {
            var priceRecord = await _productPriceRepo.GetByIdAsync(id);

            if (priceRecord == null)
                throw new Exception("سجل السعر غير موجود.");

            priceRecord.IsActive = false;
            priceRecord.UnactiveAt = DateTime.Now;

            _productPriceRepo.Update(priceRecord);
            await _productPriceRepo.Saving();
        }

        public async Task UpdateProductPriceAsync(int id, ProductPriceCreateDto dto)
        {
            // التحقق من صحة البيانات
            var validationResult = await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new ValidationException(errors);
            }

            // 1. التأكد أن سجل السعر موجود أصلاً
            var existingPrice = await _productPriceRepo.GetByIdAsync(id);

            if (existingPrice == null)
                throw new Exception("سجل السعر المطلوب تحديثه غير موجود.");

            // 2. تحويل اسم المنطقة الجديد إلى ID
            var regionName = dto.RegionName.Trim().ToLower();
            var region = await _regionRepo.FindAsync(r => r.Name.ToLower() == regionName);

            if (region == null)
                throw new Exception($"المنطقة '{dto.RegionName}' غير موجودة.");

            // 3. تحويل اسم المورد الجديد إلى ID
            var supplierName = dto.SupplierName.Trim().ToLower();
            var supplier = await _supplierRepo.FindAsync(s => s.Name.ToLower() == supplierName);

            if (supplier == null)
                throw new Exception($"المورد '{dto.SupplierName}' غير موجود.");

            // 4. التعامل مع المنتج (لو الاسم اتغير)
            var productName = dto.ProductName.Trim().ToLower();
            var product = await _productRepo.FindAsync(p => p.Name.ToLower() == productName);

            if (product == null)
            {
                product = new Product
                {
                    Name = dto.ProductName.Trim()
                };
                await _productRepo.AddAsync(product);
                await _productRepo.Saving();
            }

            // 5. تحديث البيانات في السجل الموجود
            existingPrice.ProductId = product.Id;
            existingPrice.RegionId = region.Id;
            existingPrice.SupplierId = supplier.Id;
            existingPrice.Price = dto.Price;

            // 6. تنفيذ الحفظ
            _productPriceRepo.Update(existingPrice);
            await _productPriceRepo.Saving();
        }
        public async Task DeleteProductPriceAsync(int id)
        {
            
            
                // 1. التأكد من وجود التسعيرة
                var priceRecord = await _productPriceRepo.GetByIdAsync(id);

                if (priceRecord == null)
                    throw new Exception($"التسعيرة رقم {id} غير موجودة.");

                // 2. حذف التسعيرة نهائياً
                _productPriceRepo.Remove(priceRecord);

                try
                {
                    await _productPriceRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في حذف التسعيرة: {ex.InnerException?.Message ?? ex.Message}");
                }
            
            
        }
    }
}


