using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Gym.Services.Interfaces;
using MVC_Gym.ViewModels.Sessions;

namespace MVC_Gym.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateTrainersDropDownAsync(ct);
            return View(new CreateSessionViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.CreateSessionAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session Created Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to create session. Check dates, trainer availability, and capacity.");
            }

            await PopulateTrainersDropDownAsync(ct);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found or can't be edited";
                return RedirectToAction(nameof(Index));
            }

            await PopulateTrainersDropDownAsync(ct);
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.UpdateSessionAsync(id, model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session Updated Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to update session. Check dates and trainer availability.");
            }

            await PopulateTrainersDropDownAsync(ct);
            return View(model);
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }

            if (session.Status == "Ongoing")
            {
                TempData["ErrorMessage"] = "Can't delete an ongoing session";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Can't Delete this Session";

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTrainersDropDownAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");
        }
    }
}
