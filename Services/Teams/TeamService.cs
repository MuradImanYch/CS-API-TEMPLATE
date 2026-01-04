using CS_PROJ_TEST_NEW.Data;
using CS_PROJ_TEST_NEW.Models.DTOs.Teams;
using CS_PROJ_TEST_NEW.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CS_PROJ_TEST_NEW.Services.Teams;

public class TeamService : ITeamService
{
    private readonly AppDbContext _db;
    public TeamService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TeamResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Teams
            .AsNoTracking()
            .OrderBy(e => e.ID)
            .Select(e => new TeamResponseDto
            {
                ID = e.ID,
                NAME = e.NAME,
                COUNTRY_ID = e.COUNTRY_ID,
                LEAGUE_ID = e.LEAGUE_ID,
                ASSOCIATION_ID = e.ASSOCIATION_ID
            })
            .ToListAsync(ct);
    }

    public async Task<TeamResponseDto> CreateAsync(TeamCreateDto dto, CancellationToken ct = default)
    {
        var entity = new Team
        {
            NAME = dto.NAME,
            COUNTRY_ID = dto.COUNTRY_ID,
            LEAGUE_ID = dto.LEAGUE_ID,
            ASSOCIATION_ID= dto.ASSOCIATION_ID
            
        };

        _db.Teams.Add(entity);
        await _db.SaveChangesAsync(ct);

        return new TeamResponseDto
        {
            ID = entity.ID,
            NAME = entity.NAME,
            COUNTRY_ID = entity.COUNTRY_ID,
            LEAGUE_ID = entity.LEAGUE_ID,
            ASSOCIATION_ID = entity.ASSOCIATION_ID
        };
    }

    public async Task<TeamResponseDto?> GetByIdAsync(int ID, CancellationToken ct = default)
    {
        return await _db.Teams
            .AsNoTracking()
            .Where(e => e.ID == ID)
            .Select(e => new TeamResponseDto
            {
                ID = e.ID,
                NAME = e.NAME,
                COUNTRY_ID = e.COUNTRY_ID,
                LEAGUE_ID = e.LEAGUE_ID,
                ASSOCIATION_ID = e.ASSOCIATION_ID
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<bool> UpdateAsync(int ID, TeamUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _db.Teams.FirstOrDefaultAsync(x => x.ID == ID, ct);
        if (entity is null) return false;

        entity.NAME = dto.NAME;
        entity.COUNTRY_ID = dto.COUNTRY_ID;
        entity.LEAGUE_ID = dto.LEAGUE_ID;
        entity.ASSOCIATION_ID = dto.ASSOCIATION_ID;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int ID, CancellationToken ct = default)
    {
        var entity = await _db.Teams.FirstOrDefaultAsync(x => x.ID == ID, ct);
        if (entity is null) return false;

        _db.Teams.Remove(entity);
        await _db.SaveChangesAsync(ct);

        return true;
    }

}
