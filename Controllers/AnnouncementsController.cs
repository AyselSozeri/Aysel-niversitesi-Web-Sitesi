using AyselUniversitesi.Data;
using AyselUniversitesi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyselUniversitesi.Controllers
{
    public class AnnouncementsController : Controller
    {
        private readonly UniversityContext _context;

        public AnnouncementsController(UniversityContext context)
        {
            _context = context;
        }

        // 🟢 Listeleme
        public async Task<IActionResult> Index()
        {
            var list = await _context.Announcements
                .OrderByDescending(a => a.Date)
                .ToListAsync();
            return View(list);
        }

        // 🟡 Yeni Duyuru Sayfası (GET)
        public IActionResult Create()
        {
            return View();
        }

        // 🟢 Yeni Duyuru Kaydetme (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Announcement model)
        {
            if (ModelState.IsValid)
            {
                _context.Announcements.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // 🔵 Duyuru Silme
        public async Task<IActionResult> Delete(int id)
        {
            var ann = await _context.Announcements.FindAsync(id);
            if (ann != null)
            {
                _context.Announcements.Remove(ann);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
