using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IPlanRepository
{
    Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
}
