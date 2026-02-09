using FluentValidation;
using Microsoft.EntityFrameworkCore;
using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Entities;
using QualiTask.Repositery.Interfaces;
using QualiTask.Services.Interfaces;

namespace QualiTask.Services.Implementation
{
    public class CartItemService : ICartItemService
    {
        private readonly ICartItemRepository _cartItemRepo;
        private readonly IProductPriceRepository _productPriceRepo;
        private readonly IValidator<CartItemCreateDto> _createValidator;
        private readonly IValidator<CartItemUpdateDto> _updateValidator;

        public CartItemService(
            ICartItemRepository cartItemRepo,
            IProductPriceRepository productPriceRepo,
            IValidator<CartItemCreateDto> createValidator,
            IValidator<CartItemUpdateDto> updateValidator)
        {
            _cartItemRepo = cartItemRepo;
            _productPriceRepo = productPriceRepo;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<CartItemResponseDto> AddCartItemAsync(CartItemCreateDto dto)
        {
            
            
                // التحقق من صحة البيانات
                var validationResult = await _createValidator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    throw new ValidationException(errors);
                }

                // 1. التحقق من وجود التسعيرة والحصول على تفاصيلها
                var productPriceQuery = _productPriceRepo.FindAllAsync(pp => pp.Id == dto.ProductPriceId);
                
                var productPrice = await productPriceQuery
                    .Include(pp => pp.Product)
                    .Include(pp => pp.Region)
                    .Include(pp => pp.Supplier)
                    .FirstOrDefaultAsync();

                if (productPrice == null)
                    throw new Exception($"التسعيرة رقم {dto.ProductPriceId} غير موجودة");

                // 2. التحقق من أن التسعيرة نشطة
                if (!productPrice.IsActive)
                    throw new Exception("التسعيرة غير نشطة حالياً فى تحديث حصلها ");

                // 3. التحقق من وجود نفس المنتج في السلة لنفس الجلسة
                var existingCartItem = await _cartItemRepo.FindAsync(c =>
                    
                    c.SessionId == dto.SessionId &&
                    c.ProductPriceId == dto.ProductPriceId);

                if (existingCartItem != null)
                {
                    // لو موجود، نزود الكمية بدل ما نضيف سطر جديد
                    existingCartItem.Quantity += dto.Quantity;
                    existingCartItem.FinalPrice = productPrice.Price * existingCartItem.Quantity;
                try
                {
                    _cartItemRepo.Update(existingCartItem);
                    await _cartItemRepo.Saving();
                }
                catch (Exception ex) 
                {
                    throw new Exception($" غلط فى تحديث البيانات فى كارت موجود قبل كدا{ex.Message}");
                }

                    return new CartItemResponseDto
                    {
                        Id = existingCartItem.Id,
                        SessionId = existingCartItem.SessionId,
                        OrderId = existingCartItem.OrderId,
                        ProductPriceId = existingCartItem.ProductPriceId,
                        ProductName = productPrice.Product?.Name ?? "N/A",
                        RegionName = productPrice.Region?.Name ?? "N/A",
                        SupplierName = productPrice.Supplier?.Name ?? "N/A",
                        Quantity = existingCartItem.Quantity,
                        UnitPrice = productPrice.Price,
                        Price = existingCartItem.FinalPrice
                    };
                }

                // 4. إنشاء عنصر جديد في السلة
                var cartItem = new CartItem
                {
                    SessionId = dto.SessionId,
                    OrderId = null, // مش محتاج Order في البداية
                    ProductPriceId = dto.ProductPriceId,
                    Quantity = dto.Quantity,
                    FinalPrice = productPrice.Price * dto.Quantity
                };

                try
                {
                    await _cartItemRepo.AddAsync(cartItem);
                    await _cartItemRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في حفظ عنصر السلة: {ex.InnerException?.Message ?? ex.Message}");
                }

                // 5. بناء الـ Response
                return new CartItemResponseDto
                {
                    Id = cartItem.Id,
                    SessionId = cartItem.SessionId,
                    OrderId = cartItem.OrderId,
                    ProductPriceId = cartItem.ProductPriceId,
                    ProductName = productPrice.Product?.Name ?? "N/A",
                    RegionName = productPrice.Region?.Name ?? "N/A",
                    SupplierName = productPrice.Supplier?.Name ?? "N/A",
                    Quantity = cartItem.Quantity,
                    UnitPrice = productPrice.Price,
                    Price = cartItem.FinalPrice
                };
            }
        //عرض كل الكارت الموجود لكل الناس 
        public async Task<IEnumerable<CartItemResponseDto>> GetAllCartItemsAsync()
        {
            var cartItems = await _cartItemRepo.GetAllWithDetailsAsync();

            return cartItems.Select(c => new CartItemResponseDto
            {
                Id = c.Id,
                SessionId = c.SessionId,
                OrderId = c.OrderId,
                ProductPriceId = c.ProductPriceId,
                ProductName = c.ProductPrice?.Product?.Name ?? "N/A",
                RegionName = c.ProductPrice?.Region?.Name ?? "N/A",
                SupplierName = c.ProductPrice?.Supplier?.Name ?? "N/A",
                Quantity = c.Quantity,
                UnitPrice = c.ProductPrice?.Price ?? 0,
                Price = c.FinalPrice
            }).ToList();
        }
        public async Task<CartItemResponseDto?> GetCartItemByIdAsync(int id)
        {
            var cartItem = await _cartItemRepo.GetByIdWithDetailsAsync(id);

            if (cartItem == null) return null;

            return new CartItemResponseDto
            {
                Id = cartItem.Id,
                SessionId = cartItem.SessionId,
                OrderId = cartItem.OrderId,
                ProductPriceId = cartItem.ProductPriceId,
                ProductName = cartItem.ProductPrice?.Product?.Name ?? "N/A",
                RegionName = cartItem.ProductPrice?.Region?.Name ?? "N/A",
                SupplierName = cartItem.ProductPrice?.Supplier?.Name ?? "N/A",
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.ProductPrice?.Price ?? 0,
                Price = cartItem.FinalPrice
            };
        }
        //هات كل الى مهتم بيها  من غير اوردر والى اطلبت فى اوردر 
        public async Task<IEnumerable<CartItemResponseDto>> GetCartItemsBySessionIdAsync(string sessionId)
        {
            var cartItems = await _cartItemRepo.GetCartItemsBySessionIdAsync(sessionId);

            return cartItems.Select(c => new CartItemResponseDto
            {
                Id = c.Id,
                SessionId = c.SessionId,
                OrderId = c.OrderId, 
                ProductPriceId = c.ProductPriceId,
                ProductName = c.ProductPrice?.Product?.Name ?? "N/A",
                RegionName = c.ProductPrice?.Region?.Name ?? "N/A",
                SupplierName = c.ProductPrice?.Supplier?.Name ?? "N/A",
                Quantity = c.Quantity,
                UnitPrice = c.ProductPrice?.Price ?? 0,
                Price = c.FinalPrice
            }).ToList();
        }
    
        public async Task<decimal> GetCartTotalBySessionIdAsync(string sessionId)
        {
            var cartItems = await _cartItemRepo.GetActiveCartItemsBySessionIdAsync(sessionId);
            return cartItems.Sum(c => c.FinalPrice);
        }
        public async Task UpdateCartItemQuantityAsync(int id, CartItemUpdateDto dto)
        {
            try
            {
                // التحقق من صحة البيانات
                var validationResult = await _updateValidator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    throw new ValidationException(errors);
                }

                // البحث عن العنصر مع التفاصيل
                var cartItem = await _cartItemRepo.GetByIdWithDetailsAsync(id);

                if (cartItem == null)
                    throw new Exception($"عنصر السلة رقم {id} غير موجود");

                // تحديث الكمية والسعر النهائي
                cartItem.Quantity = dto.Quantity;
                cartItem.FinalPrice = (cartItem.ProductPrice?.Price ?? 0) * dto.Quantity;

                try
                {
                    _cartItemRepo.Update(cartItem);
                    await _cartItemRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في تحديث الكمية: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            
            catch (Exception ex)
            {
                throw new Exception($"خطأ في التحديث: {ex.Message}", ex);
            }
        }

        public async Task DeleteCartItemAsync(int id)
        {
            try
            {
                var cartItem = await _cartItemRepo.GetByIdAsync(id);

                if (cartItem == null)
                    throw new Exception($"عنصر السلة رقم {id} غير موجود");

                _cartItemRepo.Remove(cartItem);

                try
                {
                    await _cartItemRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في حذف عنصر السلة: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في الحذف: {ex.Message}", ex);
            }
        }

        //  جديد - مسح السلة بالكامل
        public async Task ClearCartBySessionIdAsync(string sessionId)
        {
            try
            {
                // مسح السلة النشطة فقط (اللي مش مربوطة بـ اوردر)
                var cartItems = await _cartItemRepo
                    .FindAllAsync(c => c.SessionId == sessionId && c.OrderId == null)
                    .ToListAsync();

                if (!cartItems.Any())
                    throw new Exception("السلة فارغة بالفعل");

                foreach (var item in cartItems)
                {
                    _cartItemRepo.Remove(item);
                }

                try
                {
                    await _cartItemRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في مسح السلة: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في المسح: {ex.Message}", ex);
            }
        }
    }
 }

       

       

        
        

       
     



