using EK.Blackstone.Models;
using EK.Blackstone.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace EK.Blackstone.Controllers
{
    public class HomeController : Controller
    {
        private readonly BlackstoneDbContext _context;
        private readonly IWebHostEnvironment _env;

        public HomeController(BlackstoneDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [DisplayName("Anasayfa")]
        public async Task<IActionResult> Index()
        {


            var model = await _context
                .HomePages
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (model is null)
            {
                await _context.HomePages.AddAsync(new HomePage
                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();

                model = await _context
                    .HomePages
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }

            return View(model);
        }
        [DisplayName("Hakkımızda")]
        public async Task<IActionResult> About()
        {
            var model = await _context
              .AboutPages
              .AsNoTracking()
              .FirstOrDefaultAsync();

            if (model is null)
            {
                await _context.AboutPages.AddAsync(new AboutPage
                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();

                model = await _context
                    .AboutPages
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }

            return View(model);
        }
        [DisplayName("İletişim")]

        public async Task<IActionResult> Contact()
        {
            var model = await _context
              .ContactPages
              .AsNoTracking()
              .FirstOrDefaultAsync();

            if (model is null)
            {
                await _context.ContactPages.AddAsync(new ContactPage
                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();

                model = await _context
                    .ContactPages
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }

            return View(model);

            //return View(await _context
            //    .ContactPages
            //    .AsNoTracking()
            //    .FirstOrDefaultAsync());
        }
        [DisplayName("Odalar")]
        public async Task<IActionResult> Room()
        {
            var model = await _context
                .RoomPages
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (model is null)
            {
                await _context.RoomPages.AddAsync(new RoomPage
                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();

                model = await _context
                    .RoomPages
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }

            return View(model);
        }

        [DisplayName("Rezervasyon")]
        public async Task<IActionResult> Book()
        {
            var model = await _context
           .BookPages
           .AsNoTracking()
           .FirstOrDefaultAsync();

            if (model is null)
            {
                await _context.BookPages.AddAsync(new BookPage
                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();

                model = await _context
                    .BookPages
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }

            return View(model);

            //return View(await _context
            //    .BookPages
            //    .AsNoTracking()
            //    .FirstOrDefaultAsync());
        }
        [HttpPost]
        public async Task<IActionResult> SendMessage(string name, string email, string subject, string message)
        {
            await _context
                .ContactMessages
                .AddAsync(new ContactMessages
                {
                    Id = Guid.NewGuid(),
                    EmailAddress = email,
                    FullName = name,
                    IsReaded = false,
                    Message = message,
                    Subject = subject,
                    SendDate = DateTime.Now,
                });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Contact));
        }

        [HttpPost]
        public async Task<IActionResult> SendBook(string name, string email, string message, DateTime date)
        {
            await _context
                .BookMessages
                .AddAsync(new BookMessage
                {
                    Id = Guid.NewGuid(),
                    BookingDate = date,
                    CreatedAt = DateTime.Now,
                    EmailAddress = email,
                    FullName = name,
                    IsActive = true,
                    Message = message,

                });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Book));
        }
    }
}
