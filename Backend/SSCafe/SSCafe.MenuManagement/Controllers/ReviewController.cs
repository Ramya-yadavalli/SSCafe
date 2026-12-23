using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            return Ok(reviews);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReviewById(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);

            if (review == null)
                return NotFound(new { message = "Review not found." });

            return Ok(review);
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(
            [FromBody] ReviewDto reviewDto)
        {
            await _reviewService.AddReviewAsync(reviewDto);

            return Ok(new { message = "Review added successfully." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReview(
            int id,
            [FromBody] ReviewDto reviewDto)
        {
            if (id != reviewDto.Id)
                return BadRequest(new { message = "Review ID mismatch." });

            try
            {
                await _reviewService.UpdateReviewAsync(reviewDto);

                return Ok(new { message = "Review updated successfully." });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Review not found." });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            try
            {
                await _reviewService.DeleteReviewAsync(id);

                return Ok(new { message = "Review deleted successfully." });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Review not found." });
            }
        }
    }
}