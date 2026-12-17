using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _dbContext;

    public PlanRepository(GymDbContext dbContext) => _dbContext = dbContext;

    public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default) =>
        await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
}
    