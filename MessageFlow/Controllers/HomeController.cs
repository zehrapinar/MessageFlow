using MessageFlow.Data;
using MessageFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MessageFlow.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            // GENEL SAYILAR
            ViewBag.ScheduledCount = await _context.Messages
                .CountAsync(m => m.Status == MessageStatus.Scheduled);

            ViewBag.SentCount = await _context.Messages
                .CountAsync(m =>
                    m.Status == MessageStatus.Sent ||
                    m.Status == MessageStatus.Delivered ||
                    m.Status == MessageStatus.Read);

            ViewBag.FailedCount = await _context.Messages
                .CountAsync(m => m.Status == MessageStatus.Failed);


            // BUGÜN GÖNDERÝLEN
            ViewBag.TodaySentCount = await _context.Messages
                .CountAsync(m =>
                    m.SentAt != null &&
                    m.SentAt >= today &&
                    m.SentAt < tomorrow &&
                    (
                        m.Status == MessageStatus.Sent ||
                        m.Status == MessageStatus.Delivered ||
                        m.Status == MessageStatus.Read
                    ));


            // BUGÜN ÝÇÝN BEKLEYEN / PLANLANAN
            ViewBag.TodayScheduledCount = await _context.Messages
                .CountAsync(m =>
                    m.ScheduledAt != null &&
                    m.ScheduledAt >= today &&
                    m.ScheduledAt < tomorrow &&
                    m.Status == MessageStatus.Scheduled);


            // BUGÜN BAÞARISIZ OLAN
            ViewBag.TodayFailedCount = await _context.Messages
                .CountAsync(m =>
                    m.Status == MessageStatus.Failed &&
                    m.UpdatedAt != null &&
                    m.UpdatedAt >= today &&
                    m.UpdatedAt < tomorrow);


            // BUGÜN TOPLAM
            ViewBag.TodayCount =
                (int)ViewBag.TodaySentCount +
                (int)ViewBag.TodayScheduledCount +
                (int)ViewBag.TodayFailedCount;


            // YAKLAÞAN MESAJLAR
            ViewBag.UpcomingMessages = await _context.Messages
                .Include(m => m.Contact)
                .Where(m =>
                    m.Status == MessageStatus.Scheduled &&
                    m.ScheduledAt != null &&
                    m.ScheduledAt >= DateTime.Now)
                .OrderBy(m => m.ScheduledAt)
                .Take(5)
                .ToListAsync();


            // SON GÖNDERÝLEN MESAJLAR
            ViewBag.RecentSentMessages = await _context.Messages
                .Include(m => m.Contact)
                .Where(m =>
                    m.Status == MessageStatus.Sent ||
                    m.Status == MessageStatus.Delivered ||
                    m.Status == MessageStatus.Read)
                .OrderByDescending(m => m.SentAt)
                .Take(5)
                .ToListAsync();


            return View();
        }
    }
}