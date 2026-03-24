using EK.Blackstone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EK.Blackstone.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    [Authorize]
    public class BookMessagesController : Controller
    {
        private readonly BlackstoneDbContext _context;

        public BookMessagesController(BlackstoneDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

            return View(await _context
                .BookMessages
                .ToListAsync());
        }
        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context
                .BookMessages
                .FindAsync(id);
            if (model is null)
                return RedirectToAction(nameof(Index));
            //ViewBag.Name = _context
            //        .BookMessages
            //        .Find(model.Name)?.Name;

            //ViewBag.Mail = _context
            //     .BookMessages
            //     .Find(model.EmailAddress)?.EmailAddress;

            return View(model);
        }
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.BookMessages.FindAsync(id);
            if (model == null)
                return Json(new { message = "Veri bulunamadı!", status = false });

            model.IsActive = false;
            _context.BookMessages.Update(model);
            await _context.SaveChangesAsync();

            return Json(new { message = "Veri silindi!", status = true });

        }
    }
}
