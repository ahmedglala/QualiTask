namespace QualiTask.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using QualiTask.Dto.Request;
    using QualiTask.Dto.Response;
    using QualiTask.Entities;
    using QualiTask.Services.Interfaces;

    

    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly IRegionService _regionService;

        public RegionsController(IRegionService regionService)
        {
            _regionService = regionService;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegionResponseDto>>> GetAll()
        {
            var regions = await _regionService.GetAllRegionsAsync();
            return Ok(regions);
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<RegionResponseDto>> GetById(int id)
        {
            var region = await _regionService.GetRegionByIdAsync(id);
            if (region == null) return NotFound("المنطقة غير موجودة.");

            return Ok(region);
        }

       
        [HttpPost]
        public async Task<ActionResult<RegionResponseDto>> Create(RegionCreateDto region)
        {
            try
            {
               var result = await _regionService.CreateRegionAsync(region);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RegionUpdateDto region)
        {
            //if (id != region.Id) return BadRequest("ID mismatch");

            await _regionService.UpdateRegionAsync(id,region);
            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _regionService.DeleteRegionAsync(id);
            return NoContent();
        }
    }
}
