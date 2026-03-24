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
    public class HomePagesController : Controller
    {
        private readonly BlackstoneDbContext _context;
        private readonly IWebHostEnvironment _env;

        public HomePagesController(BlackstoneDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var model = await _context.HomePages.FirstOrDefaultAsync();
            if (model == null)
            {
                await _context.HomePages.AddAsync(new HomePage

                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();
                model = await _context.HomePages.FirstOrDefaultAsync();
            }
            return View(model);
        }

        public async Task<IActionResult> Edit()
        {
            return View(await _context.HomePages.FirstOrDefaultAsync());
        }
        [HttpPost]
        public async Task<IActionResult> Edit(HomePage model, IFormFile? bannerImg, IFormFile? LeftImg, IFormFile? RightImg, IFormFile? SeaImg, IFormFile? FoodLeftImg, IFormFile? FoodRightImg, IFormFile? Room1Img, IFormFile? Room2Img, IFormFile? Room3Img, IFormFile? Room4Img)
        {
            if (ModelState.IsValid)
            {
                if (bannerImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.BannerImgUrl))
                        await FileUploader.DeleteAsync(_env, model.BannerImgUrl);

                    model.BannerImgUrl = await FileUploader.UploadAsync(_env, bannerImg);
                }

                if (LeftImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.AboutLefImgUrl))
                        await FileUploader.DeleteAsync(_env, model.AboutLefImgUrl);

                    model.AboutLefImgUrl = await FileUploader.UploadAsync(_env, LeftImg);
                }

                if (RightImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.AboutRighImgUrl))
                        await FileUploader.DeleteAsync(_env, model.AboutRighImgUrl);

                    model.AboutRighImgUrl = await FileUploader.UploadAsync(_env, RightImg);
                }


                if (SeaImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.UAImg))
                        await FileUploader.DeleteAsync(_env, model.UAImg);

                    model.UAImg = await FileUploader.UploadAsync(_env, SeaImg);
                }


                if (FoodLeftImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.FoodLefImgUrl))
                        await FileUploader.DeleteAsync(_env, model.FoodLefImgUrl);

                    model.FoodLefImgUrl = await FileUploader.UploadAsync(_env, FoodLeftImg);
                }


                if (Room1Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.R1ImgUrl))
                        await FileUploader.DeleteAsync(_env, model.R1ImgUrl);

                    model.R1ImgUrl = await FileUploader.UploadAsync(_env, Room1Img);
                }



                if (Room2Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.R2ImgUrl))
                        await FileUploader.DeleteAsync(_env, model.R2ImgUrl);

                    model.R2ImgUrl = await FileUploader.UploadAsync(_env, Room2Img);
                }


                if (FoodLeftImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.FoodLefImgUrl))
                        await FileUploader.DeleteAsync(_env, model.FoodLefImgUrl);

                    model.FoodLefImgUrl = await FileUploader.UploadAsync(_env, FoodLeftImg);
                }


                if (Room3Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.R3ImgUrl))
                        await FileUploader.DeleteAsync(_env, model.R3ImgUrl);

                    model.R3ImgUrl = await FileUploader.UploadAsync(_env, Room3Img);
                }


                if (Room4Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.R4ImgUrl))
                        await FileUploader.DeleteAsync(_env, model.R4ImgUrl);

                    model.R4ImgUrl = await FileUploader.UploadAsync(_env, Room4Img);
                }



                _context.HomePages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }





































    }
}
