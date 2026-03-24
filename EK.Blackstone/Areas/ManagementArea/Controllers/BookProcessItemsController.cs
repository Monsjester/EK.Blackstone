//using EK.Blackstone.Models;
//using EK.Blackstone.Models.Entities;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace EK.Blackstone.Areas.ManagementArea.Controllers
//{
//    [Area("ManagementArea")]
//    public class BookProcessItemsController : Controller
//    {
//        private readonly BlackstoneDbContext _context;
//        public BookProcessItemsController(BlackstoneDbContext context)
//        {
//            _context = context;
//        }
//        public async Task<IActionResult> Index()
//        {
//            return View(await _context
//                .BookProcessItems
//                .ToListAsync());
//        }
//        public IActionResult Create()
//        {
//            return View();
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(BookProcessItem model)
//        {
//            if (ModelState.IsValid)
//            {
//                model.Id = Guid.NewGuid();

//                if (!_context.BookPages.Any())
//                    return RedirectToAction("Index", "BookPages");

//                model.PageId = _context.BookPages.FirstOrDefault().Id;
//                await _context.BookProcessItems.AddAsync(model);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));

//            }
//            return View(model);
//        }

//        public async Task<IActionResult> Edit(Guid id)
//        {
//            var model = await _context
//                .BookProcessItems
//                .FindAsync(id);

//            //if(model == null)
//            if (model is null)
//                return RedirectToAction(nameof(Index));
//            return View(model);

//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(Guid id, BookProcessItem model)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.BookProcessItems.Update(model);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            return View(model);
//        }

//        public async Task<IActionResult> Delete(Guid id)
//        {
//            var model = await _context
//                .BookMessages
//                .FindAsync(id);

//            if (model == null)
//                return Json(new
//                {
//                    message = "Veri bulunamadı!",
//                    status = false
//                });
//            model.IsActive = false;
//            _context.BookMessages.Update(model);
//            await _context.SaveChangesAsync();
//            return Json(new { message = "Veri silindi.", status = true });

//        }

//    }
//}
