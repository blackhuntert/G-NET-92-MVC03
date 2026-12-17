using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;

namespace GymManagementSystem.Repositories.Classes;

// Test data without a database: shows how an implementation can be swapped
public class FakePlanRepository : IPlanRepository
{
    public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IEnumerable<Plan>>(new List<Plan>
        {
            new() { Id = 1, Name = "Basic Monthly", Description = "Full gym floor access.", DurationDays = 30, Price = 700, IsActive = true },
            new() { Id = 2, Name = "Student Monthly", Description = "Off-peak access for students.", DurationDays = 30, Price = 450 }
        });
}
