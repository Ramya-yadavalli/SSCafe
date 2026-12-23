
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HeroBannerController : ControllerBase
    {
        private readonly HeroBannerService _heroBannerService;
        private readonly IFileStorageService _fileStorageService;

        public HeroBannerController(
            HeroBannerService heroBannerService,
            IFileStorageService fileStorageService)
        {
            _heroBannerService = heroBannerService;
            _fileStorageService = fileStorageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHeroBanners()
        {
            var banners =
                await _heroBannerService.GetAllHeroBannersAsync();

            return Ok(banners);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHeroBannerById(int id)
        {
            var banner =
                await _heroBannerService.GetHeroBannerByIdAsync(id);

            if (banner == null)
                return NotFound(new { message = "Hero Banner not found." });

            return Ok(banner);
        }

        [HttpPost]
        public async Task<IActionResult> AddHeroBanner(
            [FromForm] HeroBannerDto heroBannerDto)
        {
            var uploadedPaths = new List<string>();

            try
            {
                if (heroBannerDto.BgImage != null)
                {
                    heroBannerDto.BgImagePath =
                        await _fileStorageService.UploadFileAsync(
                            heroBannerDto.BgImage, "hero-banners");

                    uploadedPaths.Add(heroBannerDto.BgImagePath);
                }

                if (heroBannerDto.Image1 != null)
                {
                    heroBannerDto.ImagePath1 =
                        await _fileStorageService.UploadFileAsync(
                            heroBannerDto.Image1, "hero-banners");

                    uploadedPaths.Add(heroBannerDto.ImagePath1);
                }

                if (heroBannerDto.Image2 != null)
                {
                    heroBannerDto.ImagePath2 =
                        await _fileStorageService.UploadFileAsync(
                            heroBannerDto.Image2, "hero-banners");

                    uploadedPaths.Add(heroBannerDto.ImagePath2);
                }

                if (heroBannerDto.Image3 != null)
                {
                    heroBannerDto.ImagePath3 =
                        await _fileStorageService.UploadFileAsync(
                            heroBannerDto.Image3, "hero-banners");

                    uploadedPaths.Add(heroBannerDto.ImagePath3);
                }

                await _heroBannerService.AddHeroBannerAsync(heroBannerDto);

                return Ok(new
                {
                    message = "Hero Banner added successfully.",
                    heroBanner = heroBannerDto
                });
            }
            catch
            {
                foreach (var path in uploadedPaths)
                {
                    await _fileStorageService.DeleteFileAsync(path);
                }

                throw;
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHeroBanner(
            int id,
            [FromForm] HeroBannerDto heroBannerDto)
        {
            if (id != heroBannerDto.Id)
                return BadRequest(new
                {
                    message = "Hero Banner ID mismatch."
                });

            var existingBanner =
                await _heroBannerService.GetHeroBannerByIdAsync(id);

            if (existingBanner == null)
                return NotFound(new { message = "Hero Banner not found." });

            var uploadedPaths = new List<string>();

            var oldImagePaths = new List<string>();

            try
            {
                if (heroBannerDto.BgImage != null)
                {
                    var path = await _fileStorageService.UploadFileAsync(
                        heroBannerDto.BgImage, "hero-banners");

                    uploadedPaths.Add(path);
                    heroBannerDto.BgImagePath = path;

                    if (!string.IsNullOrEmpty(existingBanner.BgImagePath))
                        oldImagePaths.Add(existingBanner.BgImagePath);
                }
                else
                {
                    heroBannerDto.BgImagePath = existingBanner.BgImagePath;
                }

                if (heroBannerDto.Image1 != null)
                {
                    var path = await _fileStorageService.UploadFileAsync(
                        heroBannerDto.Image1, "hero-banners");

                    uploadedPaths.Add(path);
                    heroBannerDto.ImagePath1 = path;

                    if (!string.IsNullOrEmpty(existingBanner.ImagePath1))
                        oldImagePaths.Add(existingBanner.ImagePath1);
                }
                else
                {
                    heroBannerDto.ImagePath1 = existingBanner.ImagePath1;
                }

                if (heroBannerDto.Image2 != null)
                {
                    var path = await _fileStorageService.UploadFileAsync(
                        heroBannerDto.Image2, "hero-banners");

                    uploadedPaths.Add(path);
                    heroBannerDto.ImagePath2 = path;

                    if (!string.IsNullOrEmpty(existingBanner.ImagePath2))
                        oldImagePaths.Add(existingBanner.ImagePath2);
                }
                else
                {
                    heroBannerDto.ImagePath2 = existingBanner.ImagePath2;
                }

                if (heroBannerDto.Image3 != null)
                {
                    var path = await _fileStorageService.UploadFileAsync(
                        heroBannerDto.Image3, "hero-banners");

                    uploadedPaths.Add(path);
                    heroBannerDto.ImagePath3 = path;

                    if (!string.IsNullOrEmpty(existingBanner.ImagePath3))
                        oldImagePaths.Add(existingBanner.ImagePath3);
                }
                else
                {
                    heroBannerDto.ImagePath3 = existingBanner.ImagePath3;
                }

                await _heroBannerService.UpdateHeroBannerAsync(heroBannerDto);

                foreach (var oldPath in oldImagePaths)
                {
                    await _fileStorageService.DeleteFileAsync(oldPath);
                }

                return Ok(new
                {
                    message = "Hero Banner updated successfully.",
                    heroBanner = heroBannerDto
                });
            }
            catch
            {
                foreach (var path in uploadedPaths)
                {
                    await _fileStorageService.DeleteFileAsync(path);
                }

                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHeroBanner(int id)
        {
            var existingBanner =
                await _heroBannerService.GetHeroBannerByIdAsync(id);

            if (existingBanner == null)
                return NotFound(new { message = "Hero Banner not found." });

            await _heroBannerService.DeleteHeroBannerAsync(id);

            var imagePaths = new[]
            {
                existingBanner.BgImagePath,
                existingBanner.ImagePath1,
                existingBanner.ImagePath2,
                existingBanner.ImagePath3
            };

            foreach (var path in imagePaths)
            {
                if (!string.IsNullOrEmpty(path))
                {
                    await _fileStorageService.DeleteFileAsync(path);
                }
            }

            return Ok(new
            {
                message = "Hero Banner deleted successfully."
            });
        }
    }
}
