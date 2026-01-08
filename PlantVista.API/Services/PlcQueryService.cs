using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;
public class PlcQueryService
{
    private readonly PlantVistaDbContext _db;

    public PlcQueryService(PlantVistaDbContext db)
    {
        _db = db;
    }

    public async Task<List<PlcLiveValueDto>> GetLiveValuesAsync(int plcId)
    {
        return await _db.PlcTagLogs
            .Where(l => l.PlcTag.PlcId == plcId)
            .GroupBy(l => l.TagId)
            .Select(g => g
                .OrderByDescending(x => x.LoggedAt)
                .Select(x => new PlcLiveValueDto
                {
                    TagId = x.TagId,
                    TagName = x.PlcTag.TagName,
                    Value = x.TagValue,
                    Quality = x.Quality,
                    Timestamp = x.LoggedAt
                })
                .First())
            .ToListAsync();
    }
}

