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
    public class ContactPagesController : Controller
    {
        private readonly BlackstoneDbContext _context;
        private readonly IWebHostEnvironment _env;
        public ContactPagesController(BlackstoneDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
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
        }

        public async Task<IActionResult> Edit()
        {
            var model = await _context
                .ContactPages
                .FirstOrDefaultAsync();

            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);
        }
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Edit(ContactPage model, IFormFile? mainImg, IFormFile? Ig1Img, IFormFile? Ig2Img, IFormFile? Ig3Img, IFormFile? Ig4Img, IFormFile? Ig5Img)
        {
            if (ModelState.IsValid)
            {

                if (mainImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.BannerImgUrl))
                        await FileUploader.DeleteAsync(_env, model.BannerImgUrl);
                    model.BannerImgUrl = await FileUploader.UploadAsync(_env, mainImg);
                }
                if (Ig1Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.Ig1ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.Ig1ImageUrl);
                    model.Ig1ImageUrl = await FileUploader.UploadAsync(_env, Ig1Img);
                }
                if (Ig2Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.Ig2ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.Ig2ImageUrl);
                    model.Ig2ImageUrl = await FileUploader.UploadAsync(_env, Ig2Img);
                }
                if (Ig3Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.Ig3ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.Ig3ImageUrl);
                    model.Ig3ImageUrl = await FileUploader.UploadAsync(_env, Ig3Img);
                }
                if (Ig4Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.Ig4ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.Ig4ImageUrl);
                    model.Ig4ImageUrl = await FileUploader.UploadAsync(_env, Ig4Img);
                }
                if (Ig5Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.Ig5ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.Ig5ImageUrl);
                    model.Ig5ImageUrl = await FileUploader.UploadAsync(_env, Ig5Img);
                }


                _context.ContactPages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            return View(model);
        }
    }
}
