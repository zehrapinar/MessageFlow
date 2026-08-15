using MessageFlow.Data;
using MessageFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MessageFlow.ViewComponents
{
    public class NotificationsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public NotificationsViewComponent(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var notifications = await _context.MessageLogs
                .Include(x => x.Message)
                .ThenInclude(x => x.Contact)
                .Where(x =>
                    x.Status == MessageStatus.Sent ||
                    x.Status == MessageStatus.Delivered ||
                    x.Status == MessageStatus.Read ||
                    x.Status == MessageStatus.Failed)
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToListAsync();

            return View(notifications);
        }
    }
}