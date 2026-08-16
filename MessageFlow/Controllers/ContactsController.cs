using MessageFlow.Data;
using MessageFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MessageFlow.Controllers
{
    public class ContactsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var contacts = await _context.Contacts
                .OrderBy(c => c.FullName)
                .ToListAsync();

            return View(contacts);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contact contact)
        {
            bool phoneExists = await _context.Contacts
                .AnyAsync(c => c.PhoneNumber == contact.PhoneNumber);

            if (phoneExists)
            {
                ModelState.AddModelError(
                    "PhoneNumber",
                    "Bu telefon numarası zaten kayıtlı."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(contact);
            }

            contact.CreatedAt = DateTime.Now;

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);

            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contact contact)
        {
            if (id != contact.Id)
            {
                return NotFound();
            }

            bool phoneExists = await _context.Contacts
                .AnyAsync(c => c.PhoneNumber == contact.PhoneNumber && c.Id != contact.Id);

            if (phoneExists)
            {
                ModelState.AddModelError(
                    "PhoneNumber",
                    "Bu telefon numarası başka bir kişide kayıtlı."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(contact);
            }

            var existingContact = await _context.Contacts.FindAsync(id);

            if (existingContact == null)
            {
                return NotFound();
            }

            existingContact.FullName = contact.FullName;
            existingContact.PhoneNumber = contact.PhoneNumber;
            existingContact.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            var relatedMessages = await _context.Messages
                .Where(m => m.ContactId == id)
                .ToListAsync();

            foreach (var message in relatedMessages)
            {
                message.ContactId = null;
            }

            _context.Contacts.Remove(contact);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Kişi başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}