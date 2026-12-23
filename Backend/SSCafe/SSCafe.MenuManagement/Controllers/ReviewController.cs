
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _reviewService;
        private readonly IFileStorageService _fileStorageService;

        public ReviewController(
            ReviewService reviewService,
            IFileStorageService fileStorageService)
        {
            _reviewService = reviewService;
            _fileStorageService = fileStorageService;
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
            [FromForm] ReviewDto reviewDto)
        {
            if (reviewDto.Image != null && reviewDto.Image.Length > 0)
            {
                reviewDto.UserImagePath =
                    await _fileStorageService.UploadFileAsync(
                        reviewDto.Image,
                        "reviews");
            }

            try
            {
                await _reviewService.AddReviewAsync(reviewDto);

                return Ok(new
                {
                    message = "Review added successfully.",
                    imagePath = reviewDto.UserImagePath
                });
            }
            catch
            {
                if (reviewDto.Image != null &&
                    !string.IsNullOrEmpty(reviewDto.UserImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(
                        reviewDto.UserImagePath);
                }

                throw;
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReview(
            int id,
            [FromForm] ReviewDto reviewDto)
        {
            if (id != reviewDto.Id)
                return BadRequest(new { message = "Review ID mismatch." });

            var existingReview =
                await _reviewService.GetReviewByIdAsync(id);

            if (existingReview == null)
                return NotFound(new { message = "Review not found." });

            string? newImagePath = null;

            if (reviewDto.Image != null && reviewDto.Image.Length > 0)
            {
                newImagePath =
                    await _fileStorageService.UploadFileAsync(
                        reviewDto.Image,
                        "reviews");

                reviewDto.UserImagePath = newImagePath;
            }
            else
            {
                reviewDto.UserImagePath = existingReview.UserImagePath;
            }

            try
            {
                await _reviewService.UpdateReviewAsync(reviewDto);

                if (!string.IsNullOrEmpty(newImagePath) &&
                    !string.IsNullOrEmpty(existingReview.UserImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(
                        existingReview.UserImagePath);
                }

                return Ok(new
                {
                    message = "Review updated successfully.",
                    imagePath = reviewDto.UserImagePath
                });
            }
            catch
            {
                if (!string.IsNullOrEmpty(newImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(newImagePath);
                }

                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var existingReview =
                await _reviewService.GetReviewByIdAsync(id);

            if (existingReview == null)
                return NotFound(new { message = "Review not found." });

            await _reviewService.DeleteReviewAsync(id);

            if (!string.IsNullOrEmpty(existingReview.UserImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    existingReview.UserImagePath);
            }

            return Ok(new
            {
                message = "Review deleted successfully."
            });
        }
    }
}
