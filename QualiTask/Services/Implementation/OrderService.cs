using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Entities;
using QualiTask.Repositery.interfaces;
using QualiTask.Repositery.Interfaces;
using QualiTask.Services.Interfaces;

namespace QualiTask.Services.Implementation
{
    public class OrderService : IOrderService
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly ICartItemRepository _cartItemRepo;

        public OrderService(
            IGenericRepository<Order> orderRepo,
            ICartItemRepository cartItemRepo)
        {
            _orderRepo = orderRepo;
            _cartItemRepo = cartItemRepo;
        }

        public async Task<OrderResponseDto> CreateOrderFromCartAsync(OrderCreateDto dto)
        {
            try
            {
                // 1. جلب CartItems النشطة فقط (اللي مش مربوطة بـ Order)
                var cartItems = await _cartItemRepo.GetActiveCartItemsBySessionIdAsync(dto.SessionId);

                if (!cartItems.Any())
                    throw new Exception("السلة فارغة! لا يمكن إنشاء طلب.");

                // 2. حساب الإجمالي
                var totalAmount = cartItems.Sum(c => c.FinalPrice);

                // 3. إنشاء Order
                var order = new Order
                {
                    SessionId = dto.SessionId,
                    OrderDate = DateTime.Now,
                    TotalAmount = totalAmount,
                    Status = "Pending"
                };

                try
                {
                    await _orderRepo.AddAsync(order);
                    await _orderRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في حفظ الطلب: {ex.InnerException?.Message ?? ex.Message}");
                }

                // ربط CartItems بالـ Order (تحديث OrderId)
                foreach (var item in cartItems)
                {
                    item.OrderId = order.Id;
                    _cartItemRepo.Update(item);
                }

                try
                {
                    await _cartItemRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في ربط العناصر بالطلب: {ex.InnerException?.Message ?? ex.Message}");
                }

                // 5. بناء الـ Response
                var cartItemsResponse = cartItems.Select(c => new CartItemResponseDto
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

                return new OrderResponseDto
                {
                    Id = order.Id,
                    SessionId = order.SessionId,
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    ItemsCount = cartItemsResponse.Count,
                    Items = cartItemsResponse
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في إنشاء الطلب: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepo.GetAllAsync();

            var result = new List<OrderResponseDto>();

            foreach (var order in orders)
            {
                var cartItems = await _cartItemRepo.GetCartItemsByOrderIdAsync(order.Id);

                result.Add(new OrderResponseDto
                {
                    Id = order.Id,
                    SessionId = order.SessionId,
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    ItemsCount = cartItems.Count(),
                    Items = cartItems.Select(c => new CartItemResponseDto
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
                    }).ToList()
                });
            }

            return result;
        }

        public async Task<OrderResponseDto?> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);

            if (order == null) return null;

            // جلب CartItems المرتبطة بهذا الـ Order فقط
            var cartItems = await _cartItemRepo.GetCartItemsByOrderIdAsync(id);

            return new OrderResponseDto
            {
                Id = order.Id,
                SessionId = order.SessionId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ItemsCount = cartItems.Count(),
                Items = cartItems.Select(c => new CartItemResponseDto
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
                }).ToList()
            };
        }

        public async Task UpdateOrderStatusAsync(int id, string status)
        {
            try
            {
                var order = await _orderRepo.GetByIdAsync(id);

                if (order == null)
                    throw new Exception($"الطلب رقم {id} غير موجود");

                // التحقق من صحة الحالة
                var validStatuses = new[] { "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled" };
                if (!validStatuses.Contains(status))
                    throw new Exception($"الحالة '{status}' غير صالحة");

                order.Status = status;

                try
                {
                    _orderRepo.Update(order);
                    await _orderRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في تحديث حالة الطلب: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في التحديث: {ex.Message}", ex);
            }
        }

        public async Task DeleteOrderAsync(int id)
        {
            try
            {
                var order = await _orderRepo.GetByIdAsync(id);

                if (order == null)
                    throw new Exception($"الطلب رقم {id} غير موجود");

                _orderRepo.Remove(order);

                try
                {
                    await _orderRepo.Saving();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في حذف الطلب: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في الحذف: {ex.Message}", ex);
            }
        }
    }
}
