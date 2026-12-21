
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scotty_Care.Data;
using Scotty_Care.Models;
using Scotty_Care.Models.ViewModels;

namespace Scotty_Care.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public AdminController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        // ADMIN DASHBOARD
        public async Task<IActionResult> Index()
        {
            var owners = await _userManager.GetUsersInRoleAsync("Owner");
            var buyers = await _userManager.GetUsersInRoleAsync("Buyer");

            ViewBag.TotalUsers = await _userManager.Users.CountAsync();
            ViewBag.OwnerCount = owners.Count;
            ViewBag.BuyerCount = buyers.Count;
            ViewBag.TotalScooties = await _context.Scooties.CountAsync();
            ViewBag.TotalServices = await _context.ServiceRecords.CountAsync();

            ViewBag.RecentScooties = await _context.Scooties
                .Include(s => s.Owner)
                .OrderByDescending(s => s.Id)
                .Take(5)
                .ToListAsync();

            return View();
        }

        // VIEW AND SEARCH USERS
        public async Task<IActionResult> Users(string? search)
        {
            var users = await _userManager.Users.ToListAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(u =>
                    (u.Email ?? "").Contains(
                        search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var list = new List<AdminUserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                list.Add(new AdminUserViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? "No Email",
                    Role = string.Join(", ", roles)
                });
            }

            ViewBag.Search = search;

            return View(list);
        }

        // EDIT USER ROLES - GET
        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            return View(new AdminUserEditViewModel
            {
                Id = user.Id,
                Email = user.Email ?? "",
                IsAdmin = roles.Contains("Admin"),
                IsOwner = roles.Contains("Owner"),
                IsBuyer = roles.Contains("Buyer")
            });
        }

        // EDIT USER ROLES - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(
            AdminUserEditViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
                return NotFound();

            if (!model.IsAdmin && !model.IsOwner && !model.IsBuyer)
            {
                ModelState.AddModelError("", "Select at least one role.");
                return View(model);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (user.Id == _userManager.GetUserId(User)
                && currentRoles.Contains("Admin")
                && !model.IsAdmin)
            {
                ModelState.AddModelError("",
                    "You cannot remove your own Admin role.");

                return View(model);
            }

            if (currentRoles.Contains("Admin") && !model.IsAdmin)
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");

                if (admins.Count <= 1)
                {
                    ModelState.AddModelError("",
                        "At least one Admin must remain.");

                    return View(model);
                }
            }

            var newRoles = new List<string>();

            if (model.IsAdmin) newRoles.Add("Admin");
            if (model.IsOwner) newRoles.Add("Owner");
            if (model.IsBuyer) newRoles.Add("Buyer");

            var removeResult = await _userManager.RemoveFromRolesAsync(
                user, currentRoles);

            if (!removeResult.Succeeded)
            {
                ModelState.AddModelError("", "Could not update roles.");
                return View(model);
            }

            var addResult = await _userManager.AddToRolesAsync(
                user, newRoles);

            if (!addResult.Succeeded)
            {
                ModelState.AddModelError("", "Could not assign new roles.");
                return View(model);
            }

            TempData["SuccessMessage"] = "User roles updated successfully!";

            return RedirectToAction(nameof(Users));
        }

        // DELETE USER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] =
                    "You cannot delete your own account.";

                return RedirectToAction(nameof(Users));
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");

                if (admins.Count <= 1)
                {
                    TempData["ErrorMessage"] =
                        "The last Admin cannot be deleted.";

                    return RedirectToAction(nameof(Users));
                }
            }

            var scooties = await _context.Scooties
                .Where(s => s.OwnerId == id)
                .ToListAsync();

            var scootyIds = scooties.Select(s => s.Id).ToList();

            var documents = await _context.ScootyDocuments
                .Where(d => scootyIds.Contains(d.ScootyId))
                .ToListAsync();

            var filePaths = documents.Select(d =>
                Path.Combine(
                    _environment.ContentRootPath,
                    "PrivateDocuments",
                    d.StoredFileName)).ToList();

            var services = await _context.ServiceRecords
                .Where(s => scootyIds.Contains(s.ScootyId))
                .ToListAsync();

            var mileage = await _context.MileageRecords
                .Where(m => scootyIds.Contains(m.ScootyId))
                .ToListAsync();

            _context.ScootyDocuments.RemoveRange(documents);
            _context.ServiceRecords.RemoveRange(services);
            _context.MileageRecords.RemoveRange(mileage);
            _context.Scooties.RemoveRange(scooties);

            await _context.SaveChangesAsync();

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] =
                    "User could not be deleted.";

                return RedirectToAction(nameof(Users));
            }

            foreach (var path in filePaths)
            {
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            TempData["SuccessMessage"] =
                "User and associated records deleted.";

            return RedirectToAction(nameof(Users));
        }

        // VIEW AND SEARCH SCOOTIES
        public async Task<IActionResult> Scooties(string? search)
        {
            var query = _context.Scooties
                .Include(s => s.Owner)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s =>
                    s.RegistrationNumber.Contains(search) ||
                    s.Company.Contains(search) ||
                    s.Model.Contains(search));
            }

            ViewBag.Search = search;

            return View(await query
                .OrderByDescending(s => s.Id)
                .ToListAsync());
        }

        // EDIT SCOOTY - GET
        [HttpGet]
        public async Task<IActionResult> EditScooty(int id)
        {
            var scooty = await _context.Scooties.FindAsync(id);

            if (scooty == null)
                return NotFound();

            return View(new AdminScootyEditViewModel
            {
                Id = scooty.Id,
                RegistrationNumber = scooty.RegistrationNumber,
                Company = scooty.Company,
                Model = scooty.Model,
                Year = scooty.Year,
                Color = scooty.Color,
                CurrentMileage = scooty.CurrentMileage,
                SaleStatus = scooty.SaleStatus
            });
        }

        // EDIT SCOOTY - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditScooty(
            AdminScootyEditViewModel input)
        {
            if (!ModelState.IsValid)
                return View(input);

            var scooty = await _context.Scooties.FindAsync(input.Id);

            if (scooty == null)
                return NotFound();

            scooty.RegistrationNumber = input.RegistrationNumber.Trim();
            scooty.Company = input.Company.Trim();
            scooty.Model = input.Model.Trim();
            scooty.Year = input.Year;
            scooty.Color = input.Color;
            scooty.CurrentMileage = input.CurrentMileage;
            scooty.SaleStatus = input.SaleStatus;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Scooty updated successfully!";

            return RedirectToAction(nameof(Scooties));
        }

        // DELETE SCOOTY
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteScooty(int id)
        {
            var scooty = await _context.Scooties.FindAsync(id);

            if (scooty == null)
                return NotFound();

            var documents = await _context.ScootyDocuments
                .Where(d => d.ScootyId == id)
                .ToListAsync();

            var paths = documents.Select(d =>
                Path.Combine(
                    _environment.ContentRootPath,
                    "PrivateDocuments",
                    d.StoredFileName)).ToList();

            var services = await _context.ServiceRecords
                .Where(s => s.ScootyId == id)
                .ToListAsync();

            var mileage = await _context.MileageRecords
                .Where(m => m.ScootyId == id)
                .ToListAsync();

            _context.ScootyDocuments.RemoveRange(documents);
            _context.ServiceRecords.RemoveRange(services);
            _context.MileageRecords.RemoveRange(mileage);
            _context.Scooties.Remove(scooty);

            await _context.SaveChangesAsync();

            foreach (var path in paths)
            {
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            TempData["SuccessMessage"] =
                "Scooty and related records deleted!";

            return RedirectToAction(nameof(Scooties));
        }

        // VIEW AND SEARCH SERVICES
        public async Task<IActionResult> Services(string? search)
        {
            var query = _context.ServiceRecords
                .Include(s => s.Scooty)
                .ThenInclude(s => s!.Owner)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s =>
                    s.ServiceType.Contains(search) ||
                    s.Scooty!.RegistrationNumber.Contains(search));
            }

            ViewBag.Search = search;

            return View(await query
                .OrderByDescending(s => s.ServiceDate)
                .ToListAsync());
        }

        // EDIT SERVICE - GET
        [HttpGet]
        public async Task<IActionResult> EditService(int id)
        {
            var service = await _context.ServiceRecords.FindAsync(id);

            if (service == null)
                return NotFound();

            return View(new AdminServiceEditViewModel
            {
                Id = service.Id,
                ServiceDate = service.ServiceDate,
                ServiceType = service.ServiceType,
                Cost = service.Cost,
                Mileage = service.Mileage,
                Description = service.Description
            });
        }

        // EDIT SERVICE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditService(
            AdminServiceEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var service = await _context.ServiceRecords.FindAsync(model.Id);

            if (service == null)
                return NotFound();

            service.ServiceDate = model.ServiceDate;
            service.ServiceType = model.ServiceType.Trim();
            service.Cost = model.Cost;
            service.Mileage = model.Mileage;
            service.Description = model.Description;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Service updated successfully!";

            return RedirectToAction(nameof(Services));
        }

        // DELETE SERVICE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _context.ServiceRecords.FindAsync(id);

            if (service == null)
                return NotFound();

            _context.ServiceRecords.Remove(service);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Service deleted successfully!";

            return RedirectToAction(nameof(Services));
        }

        // REPORTS
        public async Task<IActionResult> Reports()
        {
            var owners = await _userManager.GetUsersInRoleAsync("Owner");
            var buyers = await _userManager.GetUsersInRoleAsync("Buyer");

            ViewBag.TotalUsers = await _userManager.Users.CountAsync();
            ViewBag.TotalOwners = owners.Count;
            ViewBag.TotalBuyers = buyers.Count;
            ViewBag.TotalScooties = await _context.Scooties.CountAsync();
            ViewBag.TotalServices = await _context.ServiceRecords.CountAsync();
            ViewBag.TotalMileageRecords = await _context.MileageRecords.CountAsync();
            ViewBag.TotalDocuments = await _context.ScootyDocuments.CountAsync();

            return View();
        }
    }
}
