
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
    public class MileageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MileageController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string? OwnerId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpGet]
        public async Task<IActionResult> AddMileage(int scootyId)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == scootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return NotFound();

            return View(new MileageRecordViewModel
            {
                ScootyId = scootyId,
                ReadingDate = DateTime.Today,
                Mileage = scooty.CurrentMileage
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMileage(
            MileageRecordViewModel input)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == input.ScootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return NotFound();

            if (input.Mileage < scooty.CurrentMileage)
            {
                ModelState.AddModelError(
                    nameof(input.Mileage),
                    "New mileage cannot be lower than current mileage.");
            }

            if (!ModelState.IsValid)
                return View(input);

            var record = new MileageRecord
            {
                ScootyId = input.ScootyId,
                ReadingDate = input.ReadingDate,
                Mileage = input.Mileage,
                Notes = input.Notes
            };

            _context.MileageRecords.Add(record);

            if (input.Mileage > scooty.CurrentMileage)
                scooty.CurrentMileage = input.Mileage;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Mileage reading added successfully!";

            return RedirectToAction(
                nameof(MileageHistory),
                new { scootyId = input.ScootyId });
        }

        public async Task<IActionResult> MileageHistory(int scootyId)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == scootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return NotFound();

            ViewBag.Scooty = scooty;

            var records = await _context.MileageRecords
                .Where(r => r.ScootyId == scootyId)
                .OrderByDescending(r => r.ReadingDate)
                .ThenByDescending(r => r.Id)
                .ToListAsync();

            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditMileage(int id)
        {
            var record = await _context.MileageRecords
                .Include(r => r.Scooty)
                .FirstOrDefaultAsync(r =>
                    r.Id == id && r.Scooty!.OwnerId == OwnerId);

            if (record == null)
                return NotFound();

            return View(new MileageRecordViewModel
            {
                Id = record.Id,
                ScootyId = record.ScootyId,
                ReadingDate = record.ReadingDate,
                Mileage = record.Mileage,
                Notes = record.Notes
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMileage(
            MileageRecordViewModel input)
        {
            var record = await _context.MileageRecords
                .Include(r => r.Scooty)
                .FirstOrDefaultAsync(r =>
                    r.Id == input.Id &&
                    r.Scooty!.OwnerId == OwnerId);

            if (record == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(input);

            record.ReadingDate = input.ReadingDate;
            record.Mileage = input.Mileage;
            record.Notes = input.Notes;

            await UpdateCurrentMileage(record.ScootyId);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Mileage reading updated successfully!";

            return RedirectToAction(
                nameof(MileageHistory),
                new { scootyId = record.ScootyId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMileage(int id)
        {
            var record = await _context.MileageRecords
                .Include(r => r.Scooty)
                .FirstOrDefaultAsync(r =>
                    r.Id == id && r.Scooty!.OwnerId == OwnerId);

            if (record == null)
                return NotFound();

            int scootyId = record.ScootyId;

            _context.MileageRecords.Remove(record);

            await UpdateCurrentMileage(scootyId);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Mileage record deleted successfully!";

            return RedirectToAction(
                nameof(MileageHistory),
                new { scootyId });
        }

        private async Task UpdateCurrentMileage(int scootyId)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == scootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return;

            var latestMileage = await _context.MileageRecords
                .Where(r => r.ScootyId == scootyId)
                .OrderByDescending(r => r.ReadingDate)
                .ThenByDescending(r => r.Id)
                .Select(r => (decimal?)r.Mileage)
                .FirstOrDefaultAsync();

            scooty.CurrentMileage = latestMileage ?? 0;
        }
    }
}
