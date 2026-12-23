using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HeroBannerController : ControllerBase
    {
        private readonly HeroBannerService _heroBannerService;

        public HeroBannerController(
            HeroBannerService heroBannerService)
        {
            _heroBannerService = heroBannerService;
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
            [FromBody] HeroBannerDto heroBannerDto)
        {
            await _heroBannerService.AddHeroBannerAsync(heroBannerDto);

            return Ok(new
            {
                message = "Hero Banner added successfully."
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHeroBanner(
            int id,
            [FromBody] HeroBannerDto heroBannerDto)
        {
            if (id != heroBannerDto.Id)
                return BadRequest(new { message = "Hero Banner ID mismatch." });

            try
            {
                await _heroBannerService.UpdateHeroBannerAsync(heroBannerDto);

                return Ok(new
                {
                    message = "Hero Banner updated successfully."
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Hero Banner not found." });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHeroBanner(int id)
        {
            try
            {
                await _heroBannerService.DeleteHeroBannerAsync(id);

                return Ok(new
                {
                    message = "Hero Banner deleted successfully."
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Hero Banner not found." });
            }
        }
    }
}