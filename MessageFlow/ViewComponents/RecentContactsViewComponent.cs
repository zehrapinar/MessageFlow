using MessageFlow.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MessageFlow.ViewComponents
{
    public class RecentContactsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public RecentContactsViewComponent(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var recentContacts = await _context.Messages
                .Include(m => m.Contact)
                .Where(m => m.Contact != null)
                .OrderByDescending(m =>
                    m.SentAt ??
                    m.UpdatedAt ??
                    m.CreatedAt)
                .Select(m => m.Contact!)
                .Distinct()
                .Take(5)
                .ToListAsync();

            return View(recentContacts);
        }
    }
}