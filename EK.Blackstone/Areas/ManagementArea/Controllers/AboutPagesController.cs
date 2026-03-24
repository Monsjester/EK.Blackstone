using EK.Blackstone.Models;
using EK.Blackstone.Models.Entities;
using KB.ABZ.WebUi.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EK.Blackstone.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    [Authorize]
    public class AboutPagesController : Controller
    {
        private readonly BlackstoneDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AboutPagesController(BlackstoneDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var model = await _context.AboutPages.FirstOrDefaultAsync();

            if (model == null)
            {
                await _context.AboutPages.AddAsync(new AboutPage
                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();
                model = await _context.AboutPages.AsNoTracking().FirstOrDefaultAsync();
            }

            return View(model);
        }
        public async Task<IActionResult> Edit()
        {
            return View(await _context.AboutPages.FirstOrDefaultAsync());
        }
        [HttpPost]
        public async Task<IActionResult> Edit(AboutPage model, IFormFile? mainImg, IFormFile? LeftImg, IFormFile? RightImg)
        {
            if (ModelState.IsValid)
            {

                if (mainImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.BannerImageUrl))
                        await FileUploader.DeleteAsync(_env, model.BannerImageUrl);
                    model.BannerImageUrl = await FileUploader.UploadAsync(_env, mainImg);
                }
                if (LeftImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.AboutLeftImgUrl))
                        await FileUploader.DeleteAsync(_env, model.AboutLeftImgUrl);
                    model.AboutLeftImgUrl = await FileUploader.UploadAsync(_env, LeftImg);
                }
                if (RightImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.AboutRightImgUrl))
                        await FileUploader.DeleteAsync(_env, model.AboutRightImgUrl);
                    model.AboutRightImgUrl = await FileUploader.UploadAsync(_env, RightImg);
                }


                _context.AboutPages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            return View(model);
        }
    }
}
