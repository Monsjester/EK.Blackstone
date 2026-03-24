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
    public class RoomPagesController : Controller
    {
        private readonly BlackstoneDbContext _context;
        private readonly IWebHostEnvironment _env;

        public RoomPagesController(BlackstoneDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            //return View(await _context.RoomPages.ToListAsync());
            var model = await _context
                .RoomPages
                .AsNoTracking() //Sonradan ekledim
                .FirstOrDefaultAsync();

            if (model is null)
            {
                await _context.
                    RoomPages
                    .AddAsync(new RoomPage
                    {
                        Id = Guid.NewGuid(),
                    });
                await _context.SaveChangesAsync();
                model = await _context
                    .RoomPages
                    .AsNoTracking()//sonradan ekleme
                    .FirstOrDefaultAsync();
            }

            return View(model);
        }

        //public IActionResult Create()
        //{
        //    var id = _context.RoomPages.FirstOrDefault()?.Id;
        //    if (id == null || id == Guid.Empty)
        //        return RedirectToAction("Room", "Home");

        //    ViewBag.PageId = id;
        //    return View();
        //}


        //[HttpPost, ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(RoomPage model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        model.Id = Guid.NewGuid();
        //        await _context.RoomPages.AddAsync(model);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(model);
        //}
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context
                .RoomPages
                .FindAsync(id);

            if (model == null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(RoomPage model, IFormFile? mainImg, IFormFile? O1Img, IFormFile? O2Img, IFormFile? O3Img, IFormFile? Room1Img, IFormFile? Room2Img, IFormFile? Room3Img, IFormFile? Room4Img, IFormFile? Ig1Img, IFormFile? Ig2Img, IFormFile? Ig3Img, IFormFile? Ig4Img, IFormFile? Ig5Img)
        {

            if (ModelState.IsValid)
            {
                if (mainImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.BannerImgUrl))
                        await FileUploader.DeleteAsync(_env, model.BannerImgUrl);
                    model.BannerImgUrl = await FileUploader.UploadAsync(_env, mainImg);
                }
                if (O1Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.Offers1ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.Offers1ImageUrl);
                    model.Offers1ImageUrl = await FileUploader.UploadAsync(_env, O1Img);
                }
                if (O2Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.Offers2ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.Offers2ImageUrl);
                    model.Offers2ImageUrl = await FileUploader.UploadAsync(_env, O2Img);
                }
                if (O3Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.Offers3ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.Offers3ImageUrl);
                    model.Offers3ImageUrl = await FileUploader.UploadAsync(_env, O3Img);
                }
                if (Room1Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.FRoom1ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.FRoom1ImageUrl);
                    model.FRoom1ImageUrl = await FileUploader.UploadAsync(_env, Room1Img);
                }
                if (Room2Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.FRoom2ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.FRoom2ImageUrl);
                    model.FRoom2ImageUrl = await FileUploader.UploadAsync(_env, Room2Img);
                }
                if (Room3Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.FRoom3ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.FRoom3ImageUrl);
                    model.FRoom3ImageUrl = await FileUploader.UploadAsync(_env, Room3Img);
                }
                if (Room4Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.FRoom4ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.FRoom4ImageUrl);
                    model.FRoom4ImageUrl = await FileUploader.UploadAsync(_env, Room4Img);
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
                if (Ig2Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.Ig5ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.Ig5ImageUrl);
                    model.Ig5ImageUrl = await FileUploader.UploadAsync(_env, Ig2Img);
                }
                _context.RoomPages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context
                .RoomPages
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model is null)
                return Json(new { message = "Veri bulunamadı!", status = false });

            _context.RoomPages.Remove(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri silindi!", status = true });
        }


    }
}

//2025/12/31 
//   2026/12/31