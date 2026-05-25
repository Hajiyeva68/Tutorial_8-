using Tutorial7Solution.Dtos;

namespace Tutorial7Solution.Services;

public interface IPcService
{
    Task<List<PcResponseDto>> GetAllAsync();
    Task<PcComponentsResponseDto?> GetComponentsAsync(int id);
    Task<PcResponseDto> CreateAsync(PcRequestDto request);
    Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto request);
    Task<bool> DeleteAsync(int id);
}
