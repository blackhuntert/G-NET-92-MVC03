using GymManagementSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class PlanController : Controller
{
    private readonly IPlanRepository _planRepository;

    public PlanController(IPlanRepository planRepository) => _planRepository = planRepository;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var plans = await _planRepository.GetAllAsync(ct);
        return View(plans);
    }
}
