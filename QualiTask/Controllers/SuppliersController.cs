using Microsoft.AspNetCore.Mvc;
using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Services.Interfaces;

namespace QualiTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        // 1. عرض كل الموردين
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplierResponseDto>>> GetAll()
        {
            var suppliers = await _supplierService.GetAllSuppliersAsync();
            return Ok(suppliers);
        }

        // 2. عرض مورد واحد
        [HttpGet("{id}")]
        public async Task<ActionResult<SupplierResponseDto>> GetById(int id)
        {
            var supplier = await _supplierService.GetSupplierByIdAsync(id);
            if (supplier == null) return NotFound("المورد غير موجود.");

            return Ok(supplier);
        }

        // 3. إضافة مورد جديد
        [HttpPost]
        public async Task<ActionResult<SupplierResponseDto>> Create(SupplierRequestDto dto)
        {
            try
            {
                // بننادي الـ Service اللي فيها الـ Validation والـ Mapping
                var result = await _supplierService.CreateSupplierAsync(dto);

                // 201 Created مع رابط الوصول للسجل الجديد
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                // هنا هيرجع رسائل الـ FluentValidation اللي رميناها في الـ Exception
                return BadRequest(new { message = ex.Message });
            }
        }

        // 4. تحديث بيانات مورد
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SupplierRequestDto dto)
        {
            try
            {
                await _supplierService.UpdateSupplierAsync(id, dto);
                return NoContent(); // 204
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 5. حذف مورد
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _supplierService.DeleteSupplierAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
