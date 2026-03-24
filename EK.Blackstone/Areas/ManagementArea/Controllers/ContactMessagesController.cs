using EK.Blackstone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EK.Blackstone.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    [Authorize]
    public class ContactMessagesController : Controller
    {
        private readonly BlackstoneDbContext _context;

        public ContactMessagesController(BlackstoneDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context
                .ContactMessages
                .AsNoTracking()
                .Where(x => x.IsReaded == false)
                .OrderBy(x => x.SendDate)
                .ToListAsync()
                );
        }
        public async Task<IActionResult> Readed()
        {
            return View(await _context.ContactMessages.AsNoTracking()
                .Where(x => x.IsReaded == true)
                .OrderBy(x => x.SendDate)
                .ToListAsync()
                );
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context
                .ContactMessages
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> MarkRead(Guid id)
        {
            var model = await _context
                .ContactMessages
                .FindAsync(id);
            if (model is null)
                return Json(new { message = "Veri bulunamadı!", status = false });

            model.IsReaded = true;
            _context.ContactMessages.Update(model);
            await _context.SaveChangesAsync();

            return Json(new { message = "Veri Okundu.", status = true });
        }


    }
}
