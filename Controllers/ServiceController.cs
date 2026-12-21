
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scotty_Care.Data;
using Scotty_Care.Models;
using Scotty_Care.Models.ViewModels;
using System.Security.Claims;

namespace Scotty_Care.Controllers
{
    [Authorize(Roles = "Owner")]
    public class ServiceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServiceController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string? OwnerId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Add Service Form
        [HttpGet]
        public async Task<IActionResult> AddService(int scootyId)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == scootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return NotFound();

            return View(new ServiceRecordViewModel
            {
                ScootyId = scootyId,
                ServiceDate = DateTime.Today,
                Mileage = scooty.CurrentMileage
            });
        }

        // Save Service
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddService(
            ServiceRecordViewModel input)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == input.ScootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(input);

            var record = new ServiceRecord
            {
                ScootyId = input.ScootyId,
                ServiceDate = input.ServiceDate,
                ServiceType = input.ServiceType,
                Cost = input.Cost,
                Mileage = input.Mileage,
                Description = input.Description
            };

            _context.ServiceRecords.Add(record);

            // Keep the scooty's current mileage updated
            if (input.Mileage > scooty.CurrentMileage)
                scooty.CurrentMileage = input.Mileage;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Service record added successfully!";

            return RedirectToAction(
                nameof(ServiceHistory),
                new { scootyId = input.ScootyId });
        }

        // View Service History
        public async Task<IActionResult> ServiceHistory(int scootyId)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == scootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return NotFound();

            ViewBag.Scooty = scooty;

            var records = await _context.ServiceRecords
                .Where(r => r.ScootyId == scootyId)
                .OrderByDescending(r => r.ServiceDate)
                .ToListAsync();

            return View(records);
        }

        // Edit Service Form
        [HttpGet]
        public async Task<IActionResult> EditService(int id)
        {
            var record = await _context.ServiceRecords
                .Include(r => r.Scooty)
                .FirstOrDefaultAsync(r =>
                    r.Id == id && r.Scooty!.OwnerId == OwnerId);

            if (record == null)
                return NotFound();

            return View(new ServiceRecordViewModel
            {
                ScootyId = record.ScootyId,
                ServiceDate = record.ServiceDate,
                ServiceType = record.ServiceType,
                Cost = record.Cost,
                Mileage = record.Mileage,
                Description = record.Description
            });
        }

        // Update Service
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditService(
            int id, ServiceRecordViewModel input)
        {
            var record = await _context.ServiceRecords
                .Include(r => r.Scooty)
                .FirstOrDefaultAsync(r =>
                    r.Id == id && r.Scooty!.OwnerId == OwnerId);

            if (record == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(input);

            record.ServiceDate = input.ServiceDate;
            record.ServiceType = input.ServiceType;
            record.Cost = input.Cost;
            record.Mileage = input.Mileage;
            record.Description = input.Description;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Service record updated successfully!";

            return RedirectToAction(
                nameof(ServiceHistory),
                new { scootyId = record.ScootyId });
        }

        // Delete Service
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(int id)
        {
            var record = await _context.ServiceRecords
                .Include(r => r.Scooty)
                .FirstOrDefaultAsync(r =>
                    r.Id == id && r.Scooty!.OwnerId == OwnerId);

            if (record == null)
                return NotFound();

            int scootyId = record.ScootyId;

            _context.ServiceRecords.Remove(record);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Service record deleted successfully!";

            return RedirectToAction(
                nameof(ServiceHistory),
                new { scootyId });
        }
    }
}
