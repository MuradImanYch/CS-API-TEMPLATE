using CS_PROJ_TEST_NEW.Models.DTOs.Teams;

namespace CS_PROJ_TEST_NEW.Services.Teams
{
    public interface ITeamService
    {
        Task<List<TeamResponseDto>> GetAllAsync(CancellationToken ct = default);
        Task<TeamResponseDto> CreateAsync(TeamCreateDto dto, CancellationToken ct = default);
        Task<TeamResponseDto> GetByIdAsync(int ID,  CancellationToken ct = default);
        Task<bool> UpdateAsync(int ID, TeamUpdateDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int ID, CancellationToken ct = default);

    }
}
