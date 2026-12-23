
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class ReviewService
    {
        private readonly IReview _reviewRepository;

        public ReviewService(IReview reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<List<ReviewDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewRepository.GetAllReviewsAsync();

            return reviews.Select(review => new ReviewDto
            {
                Id = review.Id,
                UserName = review.UserName,
                UserImagePath = review.UserImagePath,
                Comment = review.Comment,
                Rating = review.Rating
            }).ToList();
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(int reviewId)
        {
            var review = await _reviewRepository.GetReviewByIdAsync(reviewId);

            if (review == null) return null;

            return new ReviewDto
            {
                Id = review.Id,
                UserName = review.UserName,
                UserImagePath = review.UserImagePath,
                Comment = review.Comment,
                Rating = review.Rating
            };
        }

        public async Task AddReviewAsync(ReviewDto reviewDto)
        {
            var review = new Review
            {
                UserName = reviewDto.UserName,
                UserImagePath = reviewDto.UserImagePath,
                Comment = reviewDto.Comment,
                Rating = reviewDto.Rating
            };

            await _reviewRepository.AddReviewAsync(review);
        }

        public async Task UpdateReviewAsync(ReviewDto reviewDto)
        {
            var review = new Review
            {
                Id = reviewDto.Id,
                UserName = reviewDto.UserName,
                UserImagePath = reviewDto.UserImagePath,
                Comment = reviewDto.Comment,
                Rating = reviewDto.Rating
            };

            await _reviewRepository.UpdateReviewAsync(review);
        }

        public async Task DeleteReviewAsync(int reviewId)
        {
            await _reviewRepository.DeleteReviewAsync(reviewId);
        }
    }
}
