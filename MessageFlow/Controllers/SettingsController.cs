using MessageFlow.Data;
using MessageFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MessageFlow.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var settings = await _context.AppSettings
                .FirstOrDefaultAsync();

            if (settings == null)
            {
                settings = new AppSetting
                {
                    FullName = "Zehra Pınar",
                    PhoneNumber = "",
                    TimeZone = "Europe/Istanbul",
                    WhatsAppConnected = true,
                    WhatsAppPhoneNumber = "",
                    UpdatedAt = DateTime.Now
                };

                _context.AppSettings.Add(settings);
                await _context.SaveChangesAsync();
            }

            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(
            int Id,
            string FullName,
            string PhoneNumber)
        {
            var settings = await _context.AppSettings
                .FindAsync(Id);

            if (settings == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(FullName))
            {
                TempData["SettingsError"] =
                    "Ad soyad alanı boş bırakılamaz.";

                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrWhiteSpace(PhoneNumber))
            {
                var isValidPhone =
                    System.Text.RegularExpressions.Regex.IsMatch(
                        PhoneNumber,
                        @"^0[0-9]{10}$"
                    );

                if (!isValidPhone)
                {
                    TempData["SettingsError"] =
                        "Telefon numarası 0 ile başlayan 11 haneli bir numara olmalıdır.";

                    return RedirectToAction(nameof(Index));
                }
            }

            settings.FullName = FullName.Trim();
            settings.PhoneNumber = PhoneNumber?.Trim() ?? "";
            settings.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SettingsSuccess"] =
                "Profil bilgileri güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTimeZone(
            int Id,
            string TimeZone)
        {
            var settings = await _context.AppSettings
                .FindAsync(Id);

            if (settings == null)
            {
                return NotFound();
            }

            settings.TimeZone = TimeZone;
            settings.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SettingsSuccess"] =
                "Zaman dilimi güncellendi.";

            return RedirectToAction(nameof(Index));
        }
    }
}