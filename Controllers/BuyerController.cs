
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scotty_Care.Data;
using Scotty_Care.Models;

namespace Scotty_Care.Controllers
{
    [Authorize(Roles = "Buyer")]
    public class BuyerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public BuyerController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private static bool IsAvailableForSale(string? status)
        {
            return string.Equals(status, "Sale",
                       StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "For Sale",
                       StringComparison.OrdinalIgnoreCase);
        }

        public async Task<IActionResult> Index()
        {
            var buyerId = _userManager.GetUserId(User);

            ViewBag.AvailableScooties = await _context.Scooties
                .CountAsync(s => s.SaleStatus == "Sale"
                              || s.SaleStatus == "For Sale");

            ViewBag.MyRequests = await _context.PurchaseRequests
                .CountAsync(r => r.BuyerId == buyerId);

            ViewBag.PendingRequests = await _context.PurchaseRequests
                .CountAsync(r => r.BuyerId == buyerId
                              && r.Status == "Pending");

            return View();
        }

        public async Task<IActionResult> Browse(string? search)
        {
            var scooties = _context.Scooties
                .Include(s => s.Owner)
                .Where(s => s.SaleStatus == "Sale"
                         || s.SaleStatus == "For Sale");

            if (!string.IsNullOrWhiteSpace(search))
            {
                scooties = scooties.Where(s =>
                    s.Company.Contains(search) ||
                    s.Model.Contains(search) ||
                    s.RegistrationNumber.Contains(search));
            }

            ViewBag.Search = search;

            return View(await scooties
                .OrderByDescending(s => s.Id)
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var scooty = await _context.Scooties
                .Include(s => s.Owner)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (scooty == null || !IsAvailableForSale(scooty.SaleStatus))
                return NotFound();

            return View(scooty);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendRequest(int id, string? message)
        {
            var buyerId = _userManager.GetUserId(User);

            var scooty = await _context.Scooties
                .FirstOrDefaultAsync(s => s.Id == id);

            if (scooty == null || !IsAvailableForSale(scooty.SaleStatus))
            {
                TempData["ErrorMessage"] = "This scooty is no longer available.";
                return RedirectToAction(nameof(Browse));
            }

            if (scooty.OwnerId == buyerId)
            {
                TempData["ErrorMessage"] = "You cannot request your own scooty.";
                return RedirectToAction(nameof(Browse));
            }

            var existingRequest = await _context.PurchaseRequests
                .AnyAsync(r => r.ScootyId == id
                            && r.BuyerId == buyerId
                            && r.Status == "Pending");

            if (existingRequest)
            {
                TempData["ErrorMessage"] =
                    "You already have a pending request for this scooty.";

                return RedirectToAction(nameof(MyRequests));
            }

            var request = new PurchaseRequest
            {
                ScootyId = scooty.Id,
                BuyerId = buyerId!,
                OwnerId = scooty.OwnerId,
                Message = message,
                Status = "Pending",
                RequestDate = DateTime.Now
            };

            _context.PurchaseRequests.Add(request);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Your purchase request has been sent successfully!";

            return RedirectToAction(nameof(MyRequests));
        }

        public async Task<IActionResult> MyRequests()
        {
            var buyerId = _userManager.GetUserId(User);

            var requests = await _context.PurchaseRequests
                .Include(r => r.Scooty)
                .Where(r => r.BuyerId == buyerId)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }
    }
}

