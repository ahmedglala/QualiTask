using Microsoft.AspNetCore.Mvc;
using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace QualiTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductPriceController : ControllerBase
    {
        private readonly IProductPriceService _productPriceService;

        public ProductPriceController(IProductPriceService productPriceService)
        {
            _productPriceService = productPriceService;
        }

        [HttpPost]
        public async Task<ActionResult<ProductPriceResponseDto>> CreateProductWithPrice([FromBody] ProductPriceCreateDto dto)
        {
            try
            {
                var result = await _productPriceService.CreateProductWithPriceAsync(dto);
                return CreatedAtAction(nameof(GetProductPriceById), new { id = result.ProductPriceId }, result);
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductPriceResponseDto>>> GetAllProductPrices()
        {
            try
            {
                var prices = await _productPriceService.GetAllProductPricesAsync();
                return Ok(prices);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductPriceResponseDto>> GetProductPriceById(int id)
        {
            try
            {
                var price = await _productPriceService.GetProductPriceByIdAsync(id);

                if (price == null)
                    return NotFound(new { message = $"التسعيرة رقم {id} غير موجودة" });

                return Ok(price);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProductPrice(int id, [FromBody] ProductPriceCreateDto dto)
        {
            try
            {
                await _productPriceService.UpdateProductPriceAsync(id, dto);
                return Ok(new { message = "تم تحديث التسعيرة بنجاح" });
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

        [HttpPatch("{id}/deactivate")]
        public async Task<IActionResult> DeactivatePrice(int id)
        {
            try
            {
                await _productPriceService.DeactivatePriceAsync(id);
                return Ok(new { message = "تم تعطيل التسعيرة بنجاح" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductPrice(int id)
        {
            try
            {
                await _productPriceService.DeleteProductPriceAsync(id);
                return Ok(new { message = "تم حذف التسعيرة نهائياً بنجاح" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
