using Microsoft.AspNetCore.Mvc;

namespace G_NET_9_ASP_.NET_MVC_Final_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly iPLANServers _plansServers;
        public PlanController(iPLANServers pLANServers)
        {
            _plansServers = pLANServers;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _plansServers.GetAllplansAsync(ct));
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _plansServers.getplandetailsbyidaync(id, ct);
            if (plan == null)
            {
                return RedirectToAction((nameof(Index)));
            }
            return View(plan);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _plansServers.GetplanToUpdateAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan cannot be edited (not found, inactive, or has active memberships).";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Updateplanviewmember model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _plansServers.updatplandetailsaynce(id, model, ct);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));

            }
            else
                TempData["ErrorMessage"] = "Plan FILAD successfully."; ;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var result = await _plansServers.toactividplan(id, ct);


            return RedirectToAction(nameof(Index));
        }
    }
}

