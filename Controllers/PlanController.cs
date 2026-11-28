

using MVC_Gym.ViewModel;

namespace MVC_Gym.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepo ;
        private readonly IMemberShipRepository _memberShipRepo;

        public PlanController(IPlanRepository planRepo , IMemberShipRepository memberShipRepo)
        {
          _planRepo = planRepo;
          _memberShipRepo = memberShipRepo;
        }

        public IActionResult IndexTest()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct); 
            var plANViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return View(plANViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive.";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembership = await _memberShipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if(hasCurrentMembership)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive.";

                return RedirectToAction(nameof(Index));
            }

            var planViewModel = new UpdatedViewModel
            {
                
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                
            };
            return View(planViewModel);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(
                            [FromRoute] int id,
                                     UpdatedViewModel updatedPlan,
                                           CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive.";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembership = await _memberShipRepo.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasCurrentMembership)
            {
                TempData["ErrorMessage"] = "Cannot update this plan because it has active memberships.";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepo.UpateAsync(ct);

            if (result > 0)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                "An error occurred while updating the plan. Please try again.");

            return View(updatedPlan);
        }

    }
}
