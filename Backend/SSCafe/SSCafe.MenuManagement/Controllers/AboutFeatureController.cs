using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AboutFeatureController : ControllerBase
    {
        private readonly AboutFeatureService _aboutFeatureService;

        public AboutFeatureController(
            AboutFeatureService aboutFeatureService)
        {
            _aboutFeatureService = aboutFeatureService;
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
            [FromBody] AboutFeatureDto aboutFeatureDto)
        {
            await _aboutFeatureService.AddAboutFeatureAsync(aboutFeatureDto);

            return Ok(new
            {
                message = "About Feature added successfully."
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAboutFeature(
            int id,
            [FromBody] AboutFeatureDto aboutFeatureDto)
        {
            if (id != aboutFeatureDto.Id)
                return BadRequest(new { message = "About Feature ID mismatch." });

            try
            {
                await _aboutFeatureService.UpdateAboutFeatureAsync(
                    aboutFeatureDto);

                return Ok(new
                {
                    message = "About Feature updated successfully."
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "About Feature not found." });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAboutFeature(int id)
        {
            try
            {
                await _aboutFeatureService.DeleteAboutFeatureAsync(id);

                return Ok(new
                {
                    message = "About Feature deleted successfully."
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "About Feature not found." });
            }
        }
    }
}