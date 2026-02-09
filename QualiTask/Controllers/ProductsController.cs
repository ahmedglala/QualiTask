using Microsoft.AspNetCore.Mvc;
using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Services.Interfaces;

namespace QualiTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // 1. جلب كل المنتجات
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAll()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        // 2. جلب منتج واحد بواسطة الـ ID
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDto>> GetById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound("المنتج غير موجود.");

            return Ok(product);
        }

        // 3. إضافة منتج جديد
        [HttpPost]
        public async Task<ActionResult<ProductResponseDto>> Create(ProductRequestDto dto)
        {
            try
            {
                var result = await _productService.CreateProductAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 4. تحديث منتج موجود
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductRequestDto dto)
        {
            try
            {
                await _productService.UpdateProductAsync(id, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 5. حذف منتج
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _productService.DeleteProductAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
