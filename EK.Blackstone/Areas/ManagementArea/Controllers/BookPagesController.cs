using EK.Blackstone.Models;
using EK.Blackstone.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EK.Blackstone.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    [Authorize]
    public class BookPagesController : Controller
    {
        private readonly BlackstoneDbContext _context;
        public BookPagesController(BlackstoneDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var model = await _context
                .BookPages
                .AsNoTracking() //Sonradan ekledim.
                .FirstOrDefaultAsync();

            if (model is null)
            {
                await _context.
                    BookPages
                    .AddAsync(new BookPage
                    {
                        Id = Guid.NewGuid(),
                    });
                await _context.SaveChangesAsync();
                model = await _context
                    .BookPages
                    .AsNoTracking()//sonradan ekleme
                    .FirstOrDefaultAsync();
            }

            return View(model);
        }

        public async Task<IActionResult> Edit()
        {
            var model = await _context
                .BookPages
                .FirstOrDefaultAsync();

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BookPage model)
        {
            if (ModelState.IsValid)
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            return View(model);
        }





    }
}
