
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scotty_Care.Data;
using Scotty_Care.Models;
using Scotty_Care.Models.ViewModels;
using System.Security.Claims;

namespace Scotty_Care.Controllers
{
    [Authorize(Roles = "Owner")]
    public class OwnerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public OwnerController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Owner Dashboard
        public async Task<IActionResult> Index()
        {
            var ownerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
                return Challenge();

            var ownerScooties = _context.Scooties
                .Where(s => s.OwnerId == ownerId);

            var dashboard = new OwnerDashboardViewModel
            {
                ScootyCount = await ownerScooties.CountAsync(),

                CurrentMileage = await ownerScooties
                    .OrderByDescending(s => s.Id)
                    .Select(s => s.CurrentMileage)
                    .FirstOrDefaultAsync(),

                ServiceCount = await _context.ServiceRecords
                    .CountAsync(r =>
                        r.Scooty != null &&
                        r.Scooty.OwnerId == ownerId),

                DocumentCount = await _context.ScootyDocuments
                    .CountAsync(d =>
                        d.Scooty != null &&
                        d.Scooty.OwnerId == ownerId)
            };

            ViewBag.PendingPurchaseRequests =
                await _context.PurchaseRequests
                    .CountAsync(r =>
                        r.OwnerId == ownerId &&
                        r.Status == "Pending");

            return View(dashboard);
        }

        // Display Owner's Registered Scooties
        public async Task<IActionResult> MyScooties()
        {
            var ownerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
                return Challenge();

            var scooties = await _context.Scooties
                .Where(s => s.OwnerId == ownerId)
                .OrderByDescending(s => s.Id)
                .ToListAsync();

            return View(scooties);
        }

        // Show Registration Form
        [HttpGet]
        public IActionResult RegisterScooty()
        {
            return View(new RegisterScootyViewModel());
        }

        // Save New Scooty
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterScooty(
            RegisterScootyViewModel input)
        {
            if (!ModelState.IsValid)
                return View(input);

            var ownerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
                return Challenge();

            var scooty = new Scooty
            {
                RegistrationNumber = input.RegistrationNumber,
                Company = input.Company,
                Model = input.Model,
                Year = input.Year,
                Color = input.Color,
                CurrentMileage = input.CurrentMileage,
                SaleStatus = input.SaleStatus,
                OwnerId = ownerId
            };

            try
            {
                _context.Scooties.Add(scooty);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Your scooty has been registered successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                ModelState.AddModelError(
                    "",
                    "Sorry! Your scooty could not be saved. Please try again.");

                return View(input);
            }
        }

        // Show Edit Form
        [HttpGet]
        public async Task<IActionResult> EditScooty(int id)
        {
            var ownerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var scooty = await _context.Scooties
                .FirstOrDefaultAsync(s =>
                    s.Id == id && s.OwnerId == ownerId);

            if (scooty == null)
                return NotFound();

            var input = new RegisterScootyViewModel
            {
                RegistrationNumber = scooty.RegistrationNumber,
                Company = scooty.Company,
                Model = scooty.Model,
                Year = scooty.Year,
                Color = scooty.Color,
                CurrentMileage = scooty.CurrentMileage,
                SaleStatus = scooty.SaleStatus
            };

            return View(input);
        }

        // Update Scooty
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditScooty(
            int id, RegisterScootyViewModel input)
        {
            if (!ModelState.IsValid)
                return View(input);

            var ownerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var scooty = await _context.Scooties
                .FirstOrDefaultAsync(s =>
                    s.Id == id && s.OwnerId == ownerId);

            if (scooty == null)
                return NotFound();

            scooty.RegistrationNumber = input.RegistrationNumber;
            scooty.Company = input.Company;
            scooty.Model = input.Model;
            scooty.Year = input.Year;
            scooty.Color = input.Color;
            scooty.CurrentMileage = input.CurrentMileage;
            scooty.SaleStatus = input.SaleStatus;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Scooty details updated successfully!";

            return RedirectToAction(nameof(MyScooties));
        }

        // Delete Scooty
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteScooty(int id)
        {
            var ownerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var scooty = await _context.Scooties
                .FirstOrDefaultAsync(s =>
                    s.Id == id && s.OwnerId == ownerId);

            if (scooty == null)
                return NotFound();

            var requests = await _context.PurchaseRequests
                .Where(r => r.ScootyId == id && r.OwnerId == ownerId)
                .ToListAsync();

            _context.PurchaseRequests.RemoveRange(requests);
            _context.Scooties.Remove(scooty);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Scooty deleted successfully!";

            return RedirectToAction(nameof(MyScooties));
        }

        // View Purchase Requests
        public async Task<IActionResult> PurchaseRequests()
        {
            var ownerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
                return Challenge();

            var requests = await _context.PurchaseRequests
                .Include(r => r.Scooty)
                .Where(r => r.OwnerId == ownerId)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            var viewModels = new List<OwnerPurchaseRequestViewModel>();

            foreach (var request in requests)
            {
                var buyer = await _userManager.FindByIdAsync(
                    request.BuyerId);

                viewModels.Add(new OwnerPurchaseRequestViewModel
                {
                    Request = request,
                    BuyerEmail = buyer?.Email ?? "Account unavailable"
                });
            }

            return View(viewModels);
        }

        // Approve or Reject Purchase Request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePurchaseRequest(
            int id, string status)
        {
            var ownerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
                return Challenge();

            if (status != "Approved" && status != "Rejected")
                return BadRequest();

            var request = await _context.PurchaseRequests
                .FirstOrDefaultAsync(r =>
                    r.Id == id && r.OwnerId == ownerId);

            if (request == null)
                return NotFound();

            if (request.Status != "Pending")
            {
                TempData["ErrorMessage"] =
                    "This request has already been processed.";

                return RedirectToAction(nameof(PurchaseRequests));
            }

            if (status == "Approved")
            {
                var scooty = await _context.Scooties
                    .FirstOrDefaultAsync(s =>
                        s.Id == request.ScootyId &&
                        s.OwnerId == ownerId);

                if (scooty == null)
                    return NotFound();

                if (scooty.SaleStatus != "Sale" &&
                    scooty.SaleStatus != "For Sale")
                {
                    TempData["ErrorMessage"] =
                        "This scooty is no longer available for sale.";

                    return RedirectToAction(nameof(PurchaseRequests));
                }

                scooty.SaleStatus = "Not For Sale";

                // Reject other pending requests for the same scooty.
                var otherRequests = await _context.PurchaseRequests
                    .Where(r =>
                        r.ScootyId == request.ScootyId &&
                        r.Id != request.Id &&
                        r.Status == "Pending")
                    .ToListAsync();

                foreach (var otherRequest in otherRequests)
                {
                    otherRequest.Status = "Rejected";
                }
            }

            request.Status = status;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                status == "Approved"
                    ? "Purchase request approved successfully!"
                    : "Purchase request rejected successfully.";

            return RedirectToAction(nameof(PurchaseRequests));
        }
    }
}
