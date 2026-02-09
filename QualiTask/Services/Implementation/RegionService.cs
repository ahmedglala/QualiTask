using FluentValidation;
using Microsoft.EntityFrameworkCore.Internal;
using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Entities;
using QualiTask.Repositery.interfaces;
using QualiTask.Services.Interfaces;

namespace QualiTask.Services.Implementation
{
    public class RegionService : IRegionService
    {
        private readonly IGenericRepository<Region> _regionRepo;


        private readonly IValidator<RegionCreateDto> _validator; 
        public RegionService(IGenericRepository<Region> regionRepo , IValidator<RegionCreateDto> validator)
        {
            _regionRepo = regionRepo;
            _validator= validator;
        }

        public async Task<IEnumerable<RegionResponseDto>> GetAllRegionsAsync()
        {
            var regions = await _regionRepo.GetAllAsync();

            // بنحول كل Region لـ RegionResponseDto
            return regions.Select(r => new RegionResponseDto
            {
                Id = r.Id,
                Name = r.Name
            });
        }

        public async Task<RegionResponseDto?> GetRegionByIdAsync(int id)
        {
            var region= await _regionRepo.GetByIdAsync(id);
            if (region == null) return null;

            // بنعمل Mapping يدوي هنا
            return new RegionResponseDto
            {
                Id = region.Id,
                Name = region.Name
            };
        }

        public async Task<RegionResponseDto> CreateRegionAsync(RegionCreateDto dto)
        {
            // 1.شغل الـ Validation
            var validationResult = await _validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                // بنجمع كل رسائل الخطأ ونرميها في Exception
                var errorMessages = string.Join(" - ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new Exception(errorMessages);
            }
            var region = new Region
            {
                Name = dto.Name
            };

            await _regionRepo.AddAsync(region);
            await _regionRepo.Saving();

            
            return new RegionResponseDto
            {
                Id = region.Id,
                Name = region.Name
            };
        }

        public async Task UpdateRegionAsync(int id ,RegionUpdateDto dto)
        {
            var existingRegion = await _regionRepo.GetByIdAsync(id);

            if (existingRegion == null)
                throw new Exception("المنطقة غير موجودة لتحديثها");

            existingRegion.Name = dto.Name;

            _regionRepo.Update(existingRegion);

            await _regionRepo.Saving();
        }

        public async Task DeleteRegionAsync(int id)
        {
            var region = await _regionRepo.GetByIdAsync(id);
            if (region != null)
            {
                _regionRepo.Remove(region);
                await _regionRepo.Saving();
            }
        }

    }
}
