using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Services.Interfaces;

namespace QualiTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;

        public CartItemController(ICartItemService cartItemService)
        {
            _cartItemService = cartItemService;
        }

        // POST: api/CartItem
        // إضافة عنصر للسلة
        [HttpPost]
        public async Task<ActionResult<CartItemResponseDto>> AddCartItem([FromBody] CartItemCreateDto dto)
        {
            try
            {
                var result = await _cartItemService.AddCartItemAsync(dto);
                return CreatedAtAction(nameof(GetCartItemById), new { id = result.Id }, result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = "خطأ في البيانات المدخلة", errors = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/CartItem
        // جلب كل عناصر السلة (للإدارة)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CartItemResponseDto>>> GetAllCartItems()
        {
            try
            {
                var items = await _cartItemService.GetAllCartItemsAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/CartItem/5
        // جلب عنصر واحد من السلة
        [HttpGet("{id}")]
        public async Task<ActionResult<CartItemResponseDto>> GetCartItemById(int id)
        {
            try
            {
                var item = await _cartItemService.GetCartItemByIdAsync(id);

                if (item == null)
                    return NotFound(new { message = $"عنصر السلة رقم {id} غير موجود" });

                return Ok(item);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/CartItem/session/abc123xyz
        //  الجديد - جلب كل عناصر السلة لجلسة معينة
        [HttpGet("session/{sessionId}")]
        public async Task<ActionResult<IEnumerable<CartItemResponseDto>>> GetCartItemsBySessionId(string sessionId)
        {
            try
            {
                var items = await _cartItemService.GetCartItemsBySessionIdAsync(sessionId);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/CartItem/session/abc123xyz/total
        // 🔥 جديد - حساب الإجمالي الكلي للسلة
        [HttpGet("session/{sessionId}/total")]
        public async Task<ActionResult<decimal>> GetCartTotalBySessionId(string sessionId)
        {
            try
            {
                var total = await _cartItemService.GetCartTotalBySessionIdAsync(sessionId);
                return Ok(new { sessionId, total });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/CartItem/5
        // تحديث كمية عنصر في السلة
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCartItemQuantity(int id, [FromBody] CartItemUpdateDto dto)
        {
            try
            {
                await _cartItemService.UpdateCartItemQuantityAsync(id, dto);
                return Ok(new { message = "تم تحديث الكمية بنجاح" });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = "خطأ في البيانات المدخلة", errors = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/CartItem/5
        // حذف عنصر من السلة
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCartItem(int id)
        {
            try
            {
                await _cartItemService.DeleteCartItemAsync(id);
                return Ok(new { message = "تم حذف العنصر من السلة بنجاح" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/CartItem/session/abc123xyz/clear
        // 🔥 جديد - مسح السلة بالكامل
        [HttpDelete("session/{sessionId}/clear")]
        public async Task<IActionResult> ClearCartBySessionId(string sessionId)
        {
            try
            {
                await _cartItemService.ClearCartBySessionIdAsync(sessionId);
                return Ok(new { message = "تم مسح السلة بالكامل بنجاح" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
