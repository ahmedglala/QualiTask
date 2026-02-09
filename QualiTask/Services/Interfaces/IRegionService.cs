using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Entities;

namespace QualiTask.Services.Interfaces
{
    public interface IRegionService
    {
        Task<IEnumerable<RegionResponseDto>> GetAllRegionsAsync();
        Task<RegionResponseDto?> GetRegionByIdAsync(int id);
        Task<RegionResponseDto> CreateRegionAsync(RegionCreateDto region);
        Task UpdateRegionAsync(int id,RegionUpdateDto region);
        Task DeleteRegionAsync(int id);
    }
}
