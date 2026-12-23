
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AboutFeatureController : ControllerBase
    {
        private readonly AboutFeatureService _aboutFeatureService;
        private readonly IFileStorageService _fileStorageService;

        public AboutFeatureController(
            AboutFeatureService aboutFeatureService,
            IFileStorageService fileStorageService)
        {
            _aboutFeatureService = aboutFeatureService;
            _fileStorageService = fileStorageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAboutFeatures()
        {
            var features =
                await _aboutFeatureService.GetAllAboutFeaturesAsync();

            return Ok(features);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutFeatureById(int id)
        {
            var feature =
                await _aboutFeatureService.GetAboutFeatureByIdAsync(id);

            if (feature == null)
                return NotFound(new { message = "About Feature not found." });

            return Ok(feature);
        }

        [HttpPost]
        public async Task<IActionResult> AddAboutFeature(
            [FromForm] AboutFeatureDto aboutFeatureDto)
        {
            if (aboutFeatureDto.Image == null ||
                aboutFeatureDto.Image.Length == 0)
            {
                return BadRequest(new
                {
                    message = "About Feature image is required."
                });
            }

            aboutFeatureDto.ImagePath =
                await _fileStorageService.UploadFileAsync(
                    aboutFeatureDto.Image,
                    "about-features");

            try
            {
                await _aboutFeatureService.AddAboutFeatureAsync(
                    aboutFeatureDto);

                return Ok(new
                {
                    message = "About Feature added successfully.",
                    imagePath = aboutFeatureDto.ImagePath
                });
            }
            catch
            {
                await _fileStorageService.DeleteFileAsync(
                    aboutFeatureDto.ImagePath);

                throw;
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAboutFeature(
            int id,
            [FromForm] AboutFeatureDto aboutFeatureDto)
        {
            if (id != aboutFeatureDto.Id)
                return BadRequest(new
                {
                    message = "About Feature ID mismatch."
                });

            var existingFeature =
                await _aboutFeatureService.GetAboutFeatureByIdAsync(id);

            if (existingFeature == null)
                return NotFound(new
                {
                    message = "About Feature not found."
                });

            string? newImagePath = null;

            if (aboutFeatureDto.Image != null &&
                aboutFeatureDto.Image.Length > 0)
            {
                newImagePath =
                    await _fileStorageService.UploadFileAsync(
                        aboutFeatureDto.Image,
                        "about-features");

                aboutFeatureDto.ImagePath = newImagePath;
            }
            else
            {
                aboutFeatureDto.ImagePath = existingFeature.ImagePath;
            }

            try
            {
                await _aboutFeatureService.UpdateAboutFeatureAsync(
                    aboutFeatureDto);

                if (!string.IsNullOrEmpty(newImagePath) &&
                    !string.IsNullOrEmpty(existingFeature.ImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(
                        existingFeature.ImagePath);
                }

                return Ok(new
                {
                    message = "About Feature updated successfully.",
                    imagePath = aboutFeatureDto.ImagePath
                });
            }
            catch
            {
                if (!string.IsNullOrEmpty(newImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(
                        newImagePath);
                }

                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAboutFeature(int id)
        {
            var existingFeature =
                await _aboutFeatureService.GetAboutFeatureByIdAsync(id);

            if (existingFeature == null)
                return NotFound(new
                {
                    message = "About Feature not found."
                });

            await _aboutFeatureService.DeleteAboutFeatureAsync(id);

            if (!string.IsNullOrEmpty(existingFeature.ImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    existingFeature.ImagePath);
            }

            return Ok(new
            {
                message = "About Feature deleted successfully."
            });
        }
    }
}
